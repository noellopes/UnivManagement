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
    public async Task<IActionResult> Details(int? id, string? successMessage = null)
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
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Create([Bind("AllocationId,AccommodationApplicationId,ResidenceRoomId,ConfirmedById,ProposalDate,ConfirmationDate,CheckInDate,CheckOutDate,AllocationStateId")] Allocation allocation)
    {
        if (await _context.Allocation.AnyAsync(a => a.AccommodationApplicationId == allocation.AccommodationApplicationId))
        {
            ModelState.AddModelError(nameof(Allocation.AccommodationApplicationId), "This application already has an allocation.");
        }

        if (ModelState.IsValid)
        {
            try
            {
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

        await PopulateDropdownsAsync(allocation);

        return View(allocation);
    }

    // POST: ALLOCATIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Edit(int? id, [Bind("AllocationId,AccommodationApplicationId,ResidenceRoomId,ConfirmedById,ProposalDate,ConfirmationDate,CheckInDate,CheckOutDate,AllocationStateId")] Allocation allocation)
    {
        if (id != allocation.AllocationId)
        {
            return NotFound();
        }

        if (await _context.Allocation.AnyAsync(a => a.AccommodationApplicationId == allocation.AccommodationApplicationId
                && a.AllocationId != allocation.AllocationId))
        {
            ModelState.AddModelError(nameof(Allocation.AccommodationApplicationId), "This application already has another allocation.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(allocation);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AllocationExists(allocation.AllocationId))
                {
                    return View("NotFound");
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Details), new { id = allocation.AllocationId, successMessage = "Allocation successfully updated." });
        }

        await PopulateDropdownsAsync(allocation);
        return View(allocation);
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
            try
            {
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

    private bool AllocationExists(int id)
    {
        return _context.Allocation.Any(e => e.AllocationId == id);
    }
}
