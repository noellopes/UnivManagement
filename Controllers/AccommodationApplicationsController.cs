using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AcademicManagement;
using UnivManagement.Models.AccommodationManagement;
using UnivManagement.ViewModels;

public class AccommodationApplicationsController : Controller
{
    private readonly UniversityDbContext _context;

    public AccommodationApplicationsController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: ACCOMMODATIONAPPLICATIONS
    // Staff see every application; a student only sees his/her own.
    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null, string? searchStudent = null, int? searchApplicationStateId = null, int? searchAcademicYearId = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        await PopulateFilterDropdownsAsync(searchApplicationStateId, searchAcademicYearId);

        var applications = _context.AccommodationApplication
            .Include(a => a.Student)
            .Include(a => a.AcademicYear)
            .Include(a => a.ApplicationState)
            .AsQueryable();

        if (!User.IsStaff())
        {
            var email = User.Identity?.Name;
            applications = applications.Where(a => a.Student!.Email == email);
        }

        if (!string.IsNullOrEmpty(searchStudent))
        {
            applications = applications.Where(a => a.Student!.Name.Contains(searchStudent) || a.Student!.NumStudent.Contains(searchStudent));
        }

        if (searchApplicationStateId != null)
        {
            applications = applications.Where(a => a.ApplicationStateId == searchApplicationStateId);
        }

        if (searchAcademicYearId != null)
        {
            applications = applications.Where(a => a.AcademicYearId == searchAcademicYearId);
        }

        var queryOptions = await QueryOptions<AccommodationApplication>.CreateAsync(
            applications.OrderByDescending(a => a.SubmissionDate).ThenBy(a => a.AccommodationApplicationId), page);

        ViewBag.SearchStudent = searchStudent;
        ViewBag.SearchApplicationStateId = searchApplicationStateId;
        ViewBag.SearchAcademicYearId = searchAcademicYearId;

        return View(queryOptions);
    }

    // GET: ACCOMMODATIONAPPLICATIONS/Details/5
    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Details(int? id, string? successMessage = null, string? errorMessage = null)
    {
        if (id == null)
        {
            return NotFound();
        }

        var application = await _context.AccommodationApplication
            .Include(a => a.Student)
            .Include(a => a.AcademicYear)
            .Include(a => a.ApplicationState)
            .FirstOrDefaultAsync(m => m.AccommodationApplicationId == id);

        if (application == null || !CanAccess(application))
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        ViewBag.ErrorMessage = errorMessage;

        return View(application);
    }

    // GET: ACCOMMODATIONAPPLICATIONS/Create
    // Students apply for themselves (only the academic year is asked); staff fill in everything.
    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();

        return View(new AccommodationApplication
        {
            SubmissionDate = DateTime.Today,
            ApplicationStateId = ApplicationStateIds.Submitted
        });
    }

    // POST: ACCOMMODATIONAPPLICATIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Create([Bind("AccommodationApplicationId,StudentId,AcademicYearId,SubmissionDate,DistanceToCampus,HasScholarship,ApplicationStateId")] AccommodationApplication application)
    {
        if (!User.IsStaff())
        {
            // A student can only apply for himself/herself.
            var email = User.Identity?.Name;
            var student = await _context.Student.FirstOrDefaultAsync(s => s.Email == email);

            if (student == null)
            {
                ModelState.AddModelError("", "Your user account is not linked to a student record, so you cannot apply for accommodation. Please contact the administrator.");
                await PopulateDropdownsAsync(application.StudentId, application.AcademicYearId, application.ApplicationStateId);
                return View(application);
            }

            application.StudentId = student.StudentId;
            application.DistanceToCampus = null;
            application.HasScholarship = false;

            ModelState.Remove(nameof(AccommodationApplication.StudentId));
            ModelState.Remove(nameof(AccommodationApplication.DistanceToCampus));
            ModelState.Remove(nameof(AccommodationApplication.HasScholarship));
        }

        // The submission date and the state are set by the system, also when staff create the application.
        application.SubmissionDate = DateTime.Today;
        ModelState.Remove(nameof(AccommodationApplication.SubmissionDate));
        application.ApplicationStateId = ApplicationStateIds.Submitted;
        ModelState.Remove(nameof(AccommodationApplication.ApplicationStateId));

        if (await _context.AccommodationApplication.AnyAsync(a => a.StudentId == application.StudentId
                && a.AcademicYearId == application.AcademicYearId
                && a.ApplicationStateId != ApplicationStateIds.Cancelled))
        {
            ModelState.AddModelError("", "This student already has an open application for the selected academic year.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(application);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "The application could not be created. Please try again later. If the problem persists, contact the administrator.");
                await PopulateDropdownsAsync(application.StudentId, application.AcademicYearId, application.ApplicationStateId);
                return View(application);
            }

            return RedirectToAction(nameof(Details), new { id = application.AccommodationApplicationId, successMessage = "Application successfully submitted." });
        }

        await PopulateDropdownsAsync(application.StudentId, application.AcademicYearId, application.ApplicationStateId);
        return View(application);
    }

    // GET: ACCOMMODATIONAPPLICATIONS/Edit/5
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var application = await _context.AccommodationApplication.FindAsync(id);
        if (application == null)
        {
            return View("NotFound");
        }

        if (application.ApplicationStateId == ApplicationStateIds.Cancelled)
        {
            return Failed(application.AccommodationApplicationId, "Cancelled applications cannot be edited.");
        }

        await PopulateDropdownsAsync(application.StudentId, application.AcademicYearId);

        return View(application);
    }

    // POST: ACCOMMODATIONAPPLICATIONS/Edit/5
    // The state and the submission date are never edited. Student and academic year are fixed once there is an allocation.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Edit(int? id, [Bind("AccommodationApplicationId,StudentId,AcademicYearId,DistanceToCampus,HasScholarship")] AccommodationApplication form)
    {
        if (id != form.AccommodationApplicationId)
        {
            return NotFound();
        }

        var application = await _context.AccommodationApplication.FindAsync(id);
        if (application == null)
        {
            return View("NotFound");
        }

        if (application.ApplicationStateId == ApplicationStateIds.Cancelled)
        {
            return Failed(application.AccommodationApplicationId, "Cancelled applications cannot be edited.");
        }

        ModelState.Remove(nameof(AccommodationApplication.ApplicationStateId));
        ModelState.Remove(nameof(AccommodationApplication.SubmissionDate));

        var changesOwner = form.StudentId != application.StudentId || form.AcademicYearId != application.AcademicYearId;

        if (changesOwner && await _context.Allocation.AnyAsync(a => a.AccommodationApplicationId == application.AccommodationApplicationId))
        {
            ModelState.AddModelError("", "The student and the academic year cannot change after a room was allocated.");
        }

        if (await _context.AccommodationApplication.AnyAsync(a => a.StudentId == form.StudentId
                && a.AcademicYearId == form.AcademicYearId
                && a.ApplicationStateId != ApplicationStateIds.Cancelled
                && a.AccommodationApplicationId != form.AccommodationApplicationId))
        {
            ModelState.AddModelError("", "This student already has another open application for the selected academic year.");
        }

        if (ModelState.IsValid)
        {
            application.StudentId = form.StudentId;
            application.AcademicYearId = form.AcademicYearId;
            application.DistanceToCampus = form.DistanceToCampus;
            application.HasScholarship = form.HasScholarship;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Failed(application.AccommodationApplicationId, "The application could not be updated. Please try again.");
            }

            return RedirectToAction(nameof(Details), new { id = application.AccommodationApplicationId, successMessage = "Application successfully updated." });
        }

        await PopulateDropdownsAsync(form.StudentId, form.AcademicYearId);
        return View(form);
    }

    // GET: ACCOMMODATIONAPPLICATIONS/Delete/5
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var application = await _context.AccommodationApplication
            .Include(a => a.Student)
            .Include(a => a.AcademicYear)
            .Include(a => a.ApplicationState)
            .FirstOrDefaultAsync(m => m.AccommodationApplicationId == id);

        if (application == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Success: The application was already deleted by another user." });
        }

        return View(application);
    }

    // POST: ACCOMMODATIONAPPLICATIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var application = await _context.AccommodationApplication
            .Include(a => a.Student)
            .Include(a => a.AcademicYear)
            .Include(a => a.ApplicationState)
            .FirstOrDefaultAsync(m => m.AccommodationApplicationId == id);

        if (application != null)
        {
            try
            {
                _context.AccommodationApplication.Remove(application);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "This application has an allocation. If you wish to delete this application, please remove its allocation first.");
                return View(application);
            }
        }

        return RedirectToAction(nameof(Index), new { successMessage = "Application deleted successfully." });
    }

    // POST: ACCOMMODATIONAPPLICATIONS/Cancel/5
    // Students can cancel their own application; staff can cancel any. Not possible after the contract is signed.
    // The allocation and the pending contract are cancelled too, which frees the spot.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Cancel(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var application = await _context.AccommodationApplication
            .Include(a => a.Student)
            .FirstOrDefaultAsync(a => a.AccommodationApplicationId == id);

        if (application == null || !CanAccess(application))
        {
            return View("NotFound");
        }

        var allocation = await _context.Allocation
            .FirstOrDefaultAsync(a => a.AccommodationApplicationId == application.AccommodationApplicationId);

        if (allocation != null)
        {
            var contract = await _context.Contract.FirstOrDefaultAsync(c => c.AllocationId == allocation.AllocationId);

            if (allocation.AllocationStateId == AllocationStateIds.Active
                || allocation.AllocationStateId == AllocationStateIds.Ended
                || (contract != null && contract.SignedDate != null))
            {
                return Failed(application.AccommodationApplicationId, "The contract is already signed, so the application cannot be cancelled. A check-out is needed.");
            }

            allocation.AllocationStateId = AllocationStateIds.Cancelled;

            if (contract != null)
            {
                contract.ContractStateId = ContractStateIds.Cancelled;
            }
        }

        application.ApplicationStateId = ApplicationStateIds.Cancelled;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Failed(application.AccommodationApplicationId, "The application could not be cancelled. Please try again.");
        }

        return RedirectToAction(nameof(Details), new { id = application.AccommodationApplicationId, successMessage = "Application cancelled." });
    }

    private IActionResult Failed(int applicationId, string message)
    {
        return RedirectToAction(nameof(Details), new { id = applicationId, errorMessage = message });
    }

    // Staff can access every application; a student only his/her own (the Student must be loaded).
    private bool CanAccess(AccommodationApplication application)
    {
        return User.IsStaff() || application.Student?.Email == User.Identity?.Name;
    }

    private async Task PopulateDropdownsAsync(int? studentId = null, int? academicYearId = null, int? stateId = null)
    {
        if (User.IsStaff())
        {
            var students = await _context.Student.OrderBy(s => s.Name).ToListAsync();
            ViewBag.StudentId = new SelectList(
                students.Select(s => new { s.StudentId, Label = s.NumStudent + " - " + s.Name }),
                "StudentId", "Label", studentId);
        }

        var years = await _context.AcademicYear.OrderByDescending(y => y.StartYear).ToListAsync();
        ViewBag.AcademicYearId = new SelectList(
            years.Select(y => new { y.AcademicYearId, Label = y.StartYear + "/" + y.EndYear }),
            "AcademicYearId", "Label", academicYearId);

        var states = await _context.ApplicationState.OrderBy(s => s.ApplicationStateId).ToListAsync();
        ViewBag.ApplicationStateId = new SelectList(states, "ApplicationStateId", "Name", stateId);
    }

    private async Task PopulateFilterDropdownsAsync(int? stateId, int? academicYearId)
    {
        var years = await _context.AcademicYear.OrderByDescending(y => y.StartYear).ToListAsync();
        ViewBag.AcademicYearId = new SelectList(
            years.Select(y => new { y.AcademicYearId, Label = y.StartYear + "/" + y.EndYear }),
            "AcademicYearId", "Label", academicYearId);

        var states = await _context.ApplicationState.OrderBy(s => s.ApplicationStateId).ToListAsync();
        ViewBag.ApplicationStateId = new SelectList(states, "ApplicationStateId", "Name", stateId);
    }

    private bool ApplicationExists(int id)
    {
        return _context.AccommodationApplication.Any(e => e.AccommodationApplicationId == id);
    }
}
