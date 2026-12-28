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
    public async Task<IActionResult> Details(int? id, string? successMessage = null)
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
            // A student can only apply for himself/herself, always as "Submitted".
            var email = User.Identity?.Name;
            var student = await _context.Student.FirstOrDefaultAsync(s => s.Email == email);

            if (student == null)
            {
                ModelState.AddModelError("", "Your user account is not linked to a student record, so you cannot apply for accommodation. Please contact the administrator.");
                await PopulateDropdownsAsync(application.StudentId, application.AcademicYearId, application.ApplicationStateId);
                return View(application);
            }

            application.StudentId = student.StudentId;
            application.SubmissionDate = DateTime.Today;
            application.DistanceToCampus = null;
            application.HasScholarship = false;
            application.ApplicationStateId = ApplicationStateIds.Submitted;

            ModelState.Remove(nameof(AccommodationApplication.StudentId));
            ModelState.Remove(nameof(AccommodationApplication.SubmissionDate));
            ModelState.Remove(nameof(AccommodationApplication.DistanceToCampus));
            ModelState.Remove(nameof(AccommodationApplication.HasScholarship));
            ModelState.Remove(nameof(AccommodationApplication.ApplicationStateId));
        }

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

        await PopulateDropdownsAsync(application.StudentId, application.AcademicYearId, application.ApplicationStateId);

        return View(application);
    }

    // POST: ACCOMMODATIONAPPLICATIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Edit(int? id, [Bind("AccommodationApplicationId,StudentId,AcademicYearId,SubmissionDate,DistanceToCampus,HasScholarship,ApplicationStateId")] AccommodationApplication application)
    {
        if (id != application.AccommodationApplicationId)
        {
            return NotFound();
        }

        if (await _context.AccommodationApplication.AnyAsync(a => a.StudentId == application.StudentId
                && a.AcademicYearId == application.AcademicYearId
                && a.ApplicationStateId != ApplicationStateIds.Cancelled
                && a.AccommodationApplicationId != application.AccommodationApplicationId)
            && application.ApplicationStateId != ApplicationStateIds.Cancelled)
        {
            ModelState.AddModelError("", "This student already has another open application for the selected academic year.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(application);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ApplicationExists(application.AccommodationApplicationId))
                {
                    return View("NotFound");
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Details), new { id = application.AccommodationApplicationId, successMessage = "Application successfully updated." });
        }

        await PopulateDropdownsAsync(application.StudentId, application.AcademicYearId, application.ApplicationStateId);
        return View(application);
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
    // Students can cancel their own application; staff can cancel any.
    // For now it only changes the state. Cancelling the allocation/contract and freeing the spot comes later.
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

        if (application.ApplicationStateId != ApplicationStateIds.Cancelled)
        {
            application.ApplicationStateId = ApplicationStateIds.Cancelled;
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Details), new { id = application.AccommodationApplicationId, successMessage = "Application cancelled." });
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
