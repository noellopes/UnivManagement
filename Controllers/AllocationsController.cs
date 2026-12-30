using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AccommodationManagement;
using UnivManagement.ViewModels;

public class AllocationsController : Controller
{
    private readonly UniversityDbContext _context;

    public AllocationsController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: ALLOCATIONS
    // Staff see every allocation; a student only sees his/her own.
    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null, string? searchStudent = null, int? searchAllocationStateId = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        ViewBag.AllocationStateId = new SelectList(_context.AllocationState.OrderBy(s => s.AllocationStateId), "AllocationStateId", "Name", searchAllocationStateId);

        var allocations = AllocationsWithRelatedData();

        if (!User.IsStaff())
        {
            var email = User.Identity?.Name;
            allocations = allocations.Where(a => a.AccommodationApplication!.Student!.Email == email);
        }

        if (!string.IsNullOrEmpty(searchStudent))
        {
            allocations = allocations.Where(a => a.AccommodationApplication!.Student!.Name.Contains(searchStudent)
                || a.AccommodationApplication!.Student!.NumStudent.Contains(searchStudent));
        }

        if (searchAllocationStateId != null)
        {
            allocations = allocations.Where(a => a.AllocationStateId == searchAllocationStateId);
        }

        var queryOptions = await QueryOptions<Allocation>.CreateAsync(
            allocations.OrderByDescending(a => a.ProposalDate).ThenBy(a => a.AllocationId), page);

        ViewBag.SearchStudent = searchStudent;
        ViewBag.SearchAllocationStateId = searchAllocationStateId;

        return View(queryOptions);
    }

    // GET: ALLOCATIONS/Details/5
    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Details(int? id, string? successMessage = null, string? errorMessage = null)
    {
        if (id == null)
        {
            return NotFound();
        }

        var allocation = await AllocationsWithRelatedData()
            .FirstOrDefaultAsync(m => m.AllocationId == id);

        if (allocation == null || !CanAccess(allocation))
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        ViewBag.ErrorMessage = errorMessage;

        return View(allocation);
    }

    // GET: ALLOCATIONS/Create
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();

        return View(new Allocation
        {
            ProposalDate = DateTime.Today,
            AllocationStateId = AllocationStateIds.Proposed
        });
    }

    // POST: ALLOCATIONS/Create
    // Only the application and the room come from the form. Everything else is set by the system.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Create([Bind("AccommodationApplicationId,ResidenceRoomId")] Allocation allocation)
    {
        allocation.ProposalDate = DateTime.Today;
        allocation.AllocationStateId = AllocationStateIds.Proposed;
        ModelState.Remove(nameof(Allocation.ProposalDate));
        ModelState.Remove(nameof(Allocation.AllocationStateId));

        if (await _context.Allocation.AnyAsync(a => a.AccommodationApplicationId == allocation.AccommodationApplicationId))
        {
            ModelState.AddModelError(nameof(Allocation.AccommodationApplicationId), "This application already has an allocation.");
        }

        var application = await _context.AccommodationApplication
            .FirstOrDefaultAsync(a => a.AccommodationApplicationId == allocation.AccommodationApplicationId);

        if (application == null || (application.ApplicationStateId != ApplicationStateIds.Submitted
                && application.ApplicationStateId != ApplicationStateIds.WaitingList))
        {
            ModelState.AddModelError(nameof(Allocation.AccommodationApplicationId), "Only submitted or waiting list applications can be allocated.");
        }

        await ValidateRoomAsync(allocation.ResidenceRoomId, 0);

        if (ModelState.IsValid)
        {
            try
            {
                application!.ApplicationStateId = ApplicationStateIds.Proposed;
                _context.Add(allocation);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "The allocation could not be created. Please try again later. If the problem persists, contact the administrator.");
                await PopulateDropdownsAsync(allocation);
                return View(allocation);
            }

            return RedirectToAction(nameof(Details), new { id = allocation.AllocationId, successMessage = "Allocation successfully created." });
        }

        await PopulateDropdownsAsync(allocation);
        return View(allocation);
    }

    // POST: ALLOCATIONS/Confirm/5
    // Confirms a proposal and creates the contract for the academic year (pending signature).
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Confirm(int? id)
    {
        var allocation = await _context.Allocation
            .Include(a => a.AccommodationApplication)
            .FirstOrDefaultAsync(a => a.AllocationId == id);

        if (allocation == null)
        {
            return View("NotFound");
        }

        var application = allocation.AccommodationApplication!;

        if (allocation.AllocationStateId != AllocationStateIds.Proposed
            || application.ApplicationStateId == ApplicationStateIds.Cancelled)
        {
            return Failed(allocation.AllocationId, "Only proposed allocations of open applications can be confirmed.");
        }

        await ValidateRoomAsync(allocation.ResidenceRoomId, allocation.AllocationId);
        if (!ModelState.IsValid)
        {
            return Failed(allocation.AllocationId, ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage);
        }

        var email = User.Identity?.Name;
        var funcionario = await _context.Funcionario.FirstOrDefaultAsync(f => f.Email == email);

        if (funcionario == null && !User.IsInRole(AccommodationRoles.Admin))
        {
            return Failed(allocation.AllocationId, "Your user account is not linked to a staff record (Funcionario).");
        }

        if (!await _context.Contract.AnyAsync(c => c.AllocationId == allocation.AllocationId))
        {
            var calendar = await _context.SchoolCalendar
                .FirstOrDefaultAsync(s => s.AcademicYearId == application.AcademicYearId);

            if (calendar == null)
            {
                return Failed(allocation.AllocationId, "There is no school calendar for the academic year of this application.");
            }

            // The contract runs until 30 June (at most 10 monthly payments).
            var start = calendar.StartYear.Date > DateTime.Today ? calendar.StartYear.Date : DateTime.Today;
            var end = new DateTime(calendar.StartYear.Year + 1, 6, 30);

            if (start > end)
            {
                return Failed(allocation.AllocationId, "The academic year of this application has already ended.");
            }

            var settings = await _context.AccommodationSettings.FirstOrDefaultAsync();
            if (settings == null)
            {
                return Failed(allocation.AllocationId, "The accommodation settings (monthly fee) are missing.");
            }

            _context.Contract.Add(new Contract
            {
                AllocationId = allocation.AllocationId,
                SchoolCalendarId = calendar.SchoolCalendarId,
                StartDate = start,
                EndDate = end,
                MonthlyFee = settings.MonthlyFee,
                DepositAmount = settings.MonthlyFee,
                ContractStateId = ContractStateIds.PendingSignature
            });
        }

        allocation.AllocationStateId = AllocationStateIds.Confirmed;
        allocation.ConfirmedById = funcionario?.FuncionarioId;
        allocation.ConfirmationDate = DateTime.Today;
        application.ApplicationStateId = ApplicationStateIds.Confirmed;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Failed(allocation.AllocationId, "The allocation could not be confirmed. Please try again.");
        }

        return RedirectToAction(nameof(Details), new { id = allocation.AllocationId, successMessage = "Allocation confirmed and contract created." });
    }

    // GET: ALLOCATIONS/Edit/5
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var allocation = await _context.Allocation.FindAsync(id);
        if (allocation == null)
        {
            return View("NotFound");
        }

        if (allocation.AllocationStateId != AllocationStateIds.Proposed)
        {
            return Failed(allocation.AllocationId, "Only proposed allocations can be edited.");
        }

        await PopulateDropdownsAsync(allocation);

        return View(allocation);
    }

    // POST: ALLOCATIONS/Edit/5
    // While proposed, only the room can change.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Edit(int? id, [Bind("AllocationId,ResidenceRoomId")] Allocation form)
    {
        if (id != form.AllocationId)
        {
            return NotFound();
        }

        var allocation = await _context.Allocation.FindAsync(id);
        if (allocation == null)
        {
            return View("NotFound");
        }

        if (allocation.AllocationStateId != AllocationStateIds.Proposed)
        {
            return Failed(allocation.AllocationId, "Only proposed allocations can be edited.");
        }

        ModelState.Remove(nameof(Allocation.AccommodationApplicationId));
        ModelState.Remove(nameof(Allocation.ProposalDate));
        ModelState.Remove(nameof(Allocation.AllocationStateId));

        await ValidateRoomAsync(form.ResidenceRoomId, allocation.AllocationId);

        if (ModelState.IsValid)
        {
            allocation.ResidenceRoomId = form.ResidenceRoomId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Failed(allocation.AllocationId, "The allocation could not be updated. Please try again.");
            }

            return RedirectToAction(nameof(Details), new { id = allocation.AllocationId, successMessage = "Allocation successfully updated." });
        }

        form.AccommodationApplicationId = allocation.AccommodationApplicationId;
        await PopulateDropdownsAsync(form);
        return View(form);
    }

    // GET: ALLOCATIONS/Delete/5
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var allocation = await AllocationsWithRelatedData()
            .FirstOrDefaultAsync(m => m.AllocationId == id);

        if (allocation == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Success: The allocation was already deleted by another user." });
        }

        return View(allocation);
    }

    // POST: ALLOCATIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var allocation = await AllocationsWithRelatedData()
            .FirstOrDefaultAsync(m => m.AllocationId == id);

        if (allocation != null)
        {
            if (allocation.AllocationStateId != AllocationStateIds.Proposed
                && allocation.AllocationStateId != AllocationStateIds.Cancelled)
            {
                return Failed(allocation.AllocationId, "Confirmed, active or ended allocations cannot be deleted.");
            }

            try
            {
                // Deleting a proposal puts the application back to "Submitted".
                if (allocation.AccommodationApplication?.ApplicationStateId == ApplicationStateIds.Proposed)
                {
                    allocation.AccommodationApplication.ApplicationStateId = ApplicationStateIds.Submitted;
                }

                _context.Allocation.Remove(allocation);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "This allocation has a contract. If you wish to delete this allocation, please remove its contract first.");
                return View(allocation);
            }
        }

        return RedirectToAction(nameof(Index), new { successMessage = "Allocation deleted successfully." });
    }

    private IQueryable<Allocation> AllocationsWithRelatedData()
    {
        return _context.Allocation
            .Include(a => a.AccommodationApplication)
                .ThenInclude(app => app!.Student)
            .Include(a => a.ResidenceRoom)
                .ThenInclude(r => r!.Residence)
            .Include(a => a.ConfirmedBy)
            .Include(a => a.AllocationState);
    }

    // Staff can access every allocation; a student only his/her own.
    private bool CanAccess(Allocation allocation)
    {
        return User.IsStaff() || allocation.AccommodationApplication?.Student?.Email == User.Identity?.Name;
    }

    private async Task PopulateDropdownsAsync(Allocation? current = null)
    {
        var applications = await _context.AccommodationApplication
            .Include(a => a.Student)
            .OrderBy(a => a.AccommodationApplicationId)
            .ToListAsync();
        ViewBag.AccommodationApplicationId = new SelectList(
            applications.Select(a => new
            {
                a.AccommodationApplicationId,
                Label = "#" + a.AccommodationApplicationId + " - " + a.Student?.NumStudent + " " + a.Student?.Name
            }),
            "AccommodationApplicationId", "Label", current?.AccommodationApplicationId);

        // Rooms of inactive residences are not offered (except the room already chosen).
        var currentRoomId = current?.ResidenceRoomId;
        var rooms = await _context.ResidenceRoom
            .Include(r => r.Residence)
            .Where(r => r.Residence!.ResidenceStateId == ResidenceStateIds.Active || r.ResidenceRoomId == currentRoomId)
            .OrderBy(r => r.Residence!.Name).ThenBy(r => r.Number)
            .ToListAsync();
        ViewBag.ResidenceRoomId = new SelectList(
            rooms.Select(r => new
            {
                r.ResidenceRoomId,
                Label = r.Residence?.Name + " - Room " + r.Number + " (capacity " + r.Capacity + ")"
            }),
            "ResidenceRoomId", "Label", currentRoomId);

        var currentConfirmedById = current?.ConfirmedById;
        var funcionarios = await _context.Funcionario
            .Where(f => f.Ativo || f.FuncionarioId == currentConfirmedById)
            .OrderBy(f => f.Nome)
            .ToListAsync();
        ViewBag.ConfirmedById = new SelectList(funcionarios, "FuncionarioId", "Nome", current?.ConfirmedById);

        var states = await _context.AllocationState.OrderBy(s => s.AllocationStateId).ToListAsync();
        ViewBag.AllocationStateId = new SelectList(states, "AllocationStateId", "Name", current?.AllocationStateId);
    }

    // The room must belong to an active residence and still have a free spot.
    private async Task ValidateRoomAsync(int roomId, int allocationId)
    {
        var room = await _context.ResidenceRoom
            .Include(r => r.Residence)
            .FirstOrDefaultAsync(r => r.ResidenceRoomId == roomId);

        if (room == null || room.Residence!.ResidenceStateId != ResidenceStateIds.Active)
        {
            ModelState.AddModelError(nameof(Allocation.ResidenceRoomId), "Choose a room of an active residence.");
            return;
        }

        var occupied = await _context.Allocation.CountAsync(a => a.ResidenceRoomId == roomId
            && a.AllocationId != allocationId
            && (a.AllocationStateId == AllocationStateIds.Proposed
                || a.AllocationStateId == AllocationStateIds.Confirmed
                || a.AllocationStateId == AllocationStateIds.Active));

        if (occupied >= room.Capacity)
        {
            ModelState.AddModelError(nameof(Allocation.ResidenceRoomId), "This room has no free spots.");
        }
    }

    private IActionResult Failed(int allocationId, string message)
    {
        return RedirectToAction(nameof(Details), new { id = allocationId, errorMessage = message });
    }
}
