
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AcademicManagement;
using UnivManagement.ViewModels;

public class SemesterController : Controller
{
    private readonly UniversityDbContext _context;

    public SemesterController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: Semester
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        var semesters = _context.Semester
            .Include(s => s.SchoolCalendar)
                .ThenInclude(sc => sc!.AcademicYear)
            .OrderByDescending(s => s.SchoolCalendar!.AcademicYear!.StartYear)
            .ThenBy(s => s.SchoolCalendar!.Code)
            .ThenBy(s => s.OrderNum);

        var queryOptions = await QueryOptions<Semester>.CreateAsync(semesters, page);

        return View(queryOptions);
    }

    // GET: Semester/Details/5
    public async Task<IActionResult> Details(int? id, string? successMessage = null)
    {
        if (id == null)
        {
            return NotFound();
        }

        var semester = await _context.Semester
            .Include(s => s.SchoolCalendar)
                .ThenInclude(sc => sc!.AcademicYear)
            .FirstOrDefaultAsync(m => m.SemesterId == id);

        if (semester == null)
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        return View(semester);
    }

    // GET: Semester/Create
    public IActionResult Create()
    {
        PopulateSchoolCalendarsDropDownList();
        return View();
    }

    // POST: Semester/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("SemesterId,OrderNum,StartSemester,EndSemester,StartFreqExam,EndFreqExam,StartResitExam,EndResitExam,SchoolCalendarId")]
        Semester semester)
    {
        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(semester);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Details),
                    new { id = semester.SemesterId, successMessage = "Semestre criado com sucesso." });
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Não foi possível guardar o semestre. Verifique se já existe um semestre com este número no calendário escolar selecionado.");
            }
        }

        PopulateSchoolCalendarsDropDownList(semester.SchoolCalendarId);
        return View(semester);
    }

    // GET: Semester/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var semester = await _context.Semester.FindAsync(id);
        if (semester == null)
        {
            return NotFound();
        }

        PopulateSchoolCalendarsDropDownList(semester.SchoolCalendarId);
        return View(semester);
    }

    // POST: Semester/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("SemesterId,OrderNum,StartSemester,EndSemester,StartFreqExam,EndFreqExam,StartResitExam,EndResitExam,SchoolCalendarId")]
        Semester semester)
    {
        if (id != semester.SemesterId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(semester);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Details),
                    new { id = semester.SemesterId, successMessage = "Semestre atualizado com sucesso." });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SemesterExists(semester.SemesterId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Não foi possível atualizar o semestre. Verifique se já existe um semestre com este número no calendário escolar selecionado.");
            }
        }

        PopulateSchoolCalendarsDropDownList(semester.SchoolCalendarId);
        return View(semester);
    }

    // GET: Semester/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var semester = await _context.Semester
            .Include(s => s.SchoolCalendar)
                .ThenInclude(sc => sc!.AcademicYear)
            .FirstOrDefaultAsync(m => m.SemesterId == id);

        if (semester == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "O semestre já tinha sido eliminado por outro utilizador." });
        }

        return View(semester);
    }

    // POST: Semester/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var semester = await _context.Semester.FindAsync(id);
        if (semester != null)
        {
            try
            {
                _context.Semester.Remove(semester);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return RedirectToAction(nameof(Details),
                    new { id, successMessage = "Não é possível eliminar este semestre porque existem registos associados a ele." });
            }
        }

        return RedirectToAction(nameof(Index),
            new { successMessage = "Semestre eliminado com sucesso." });
    }

    private bool SemesterExists(int? id)
    {
        return _context.Semester.Any(e => e.SemesterId == id);
    }


    // Método auxiliar para preencher dropdown  com "Código | AnoLetivo"
    private void PopulateSchoolCalendarsDropDownList(object? selectedSchoolCalendar = null)
    {
        var calendars = _context.SchoolCalendar
            .Include(sc => sc.AcademicYear)
            .OrderByDescending(sc => sc.AcademicYear!.StartYear)
            .ThenBy(sc => sc.Code)
            .Select(sc => new
            {
                sc.SchoolCalendarId,
                DisplayText = sc.AcademicYear != null
                    ? $"{sc.Code} ({sc.AcademicYear.StartYear} | {sc.AcademicYear.EndYear})"
                    : sc.Code
            })
            .ToList();

        ViewBag.SchoolCalendarId = new SelectList(calendars, "SchoolCalendarId", "DisplayText", selectedSchoolCalendar);
    }
}
