using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AcademicManagement;
using UnivManagement.ViewModels;

namespace UnivManagement.Controllers;

public class SchoolCalendarController : Controller
{
    private readonly UniversityDbContext _context;

    public SchoolCalendarController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: SchoolCalendar
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        var calendars = _context.SchoolCalendar
            .Include(sc => sc.AcademicYear)
            .OrderByDescending(sc => sc.AcademicYear!.StartYear)
            .ThenBy(sc => sc.Code);

        var queryOptions = await QueryOptions<SchoolCalendar>.CreateAsync(calendars, page);

        return View(queryOptions);
    }

    // GET: SchoolCalendar/Details/5
    public async Task<IActionResult> Details(int? id, string? successMessage = null)
    {
        if (id == null)
        {
            return View("NotFound");
        }

        var schoolCalendar = await _context.SchoolCalendar
            .Include(sc => sc.AcademicYear)
            .FirstOrDefaultAsync(m => m.SchoolCalendarId == id);

        if (schoolCalendar == null)
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        return View(schoolCalendar);
    }

    // GET: SchoolCalendar/Create
    public IActionResult Create()
    {
        PopulateAcademicYearsDropDownList();
        return View();
    }

    // POST: SchoolCalendar/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("SchoolCalendarId,Code,TotalSemesters,StartDate,EndDate,StartSpecialExam,EndSpecialExam,StartInscrPeriod,EndInscrPeriod,AcademicYearId")]
        SchoolCalendar schoolCalendar)
    {
        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(schoolCalendar);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Details),
                    new { id = schoolCalendar.SchoolCalendarId, successMessage = "Calendário escolar criado com sucesso." });
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Não foi possível guardar o calendário escolar. Verifique se o código já existe ou se o ano letivo é válido.");
            }
        }

        PopulateAcademicYearsDropDownList(schoolCalendar.AcademicYearId);
        return View(schoolCalendar);
    }

    // GET: SchoolCalendar/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return View("NotFound");
        }

        var schoolCalendar = await _context.SchoolCalendar.FindAsync(id);
        if (schoolCalendar == null)
        {
            return View("NotFound");
        }

        PopulateAcademicYearsDropDownList(schoolCalendar.AcademicYearId);
        return View(schoolCalendar);
    }

    // POST: SchoolCalendar/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("SchoolCalendarId,Code,TotalSemesters,StartDate,EndDate,StartSpecialExam,EndSpecialExam,StartInscrPeriod,EndInscrPeriod,AcademicYearId")]
        SchoolCalendar schoolCalendar)
    {
        if (id != schoolCalendar.SchoolCalendarId)
        {
            return View("NotFound");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(schoolCalendar);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Details),
                    new { id = schoolCalendar.SchoolCalendarId, successMessage = "Calendário escolar atualizado com sucesso." });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SchoolCalendarExists(schoolCalendar.SchoolCalendarId))
                {
                    return View("NotFound");
                }
                else
                {
                    ModelState.AddModelError(string.Empty,
                        "O registo foi alterado por outro utilizador. Tente novamente.");
                }
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Não foi possível atualizar o calendário escolar. Verifique se o código já está a ser utilizado.");
            }
        }

        PopulateAcademicYearsDropDownList(schoolCalendar.AcademicYearId);
        return View(schoolCalendar);
    }

    // GET: SchoolCalendar/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return View("NotFound");
        }

        var schoolCalendar = await _context.SchoolCalendar
            .Include(sc => sc.AcademicYear)
            .FirstOrDefaultAsync(m => m.SchoolCalendarId == id);

        if (schoolCalendar == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "O calendário escolar já tinha sido eliminado por outro utilizador." });
        }

        return View(schoolCalendar);
    }

    // POST: SchoolCalendar/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var schoolCalendar = await _context.SchoolCalendar.FindAsync(id);
        if (schoolCalendar != null)
        {
            try
            {
                _context.SchoolCalendar.Remove(schoolCalendar);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return RedirectToAction(nameof(Details),
                    new { id, successMessage = "Não é possível eliminar este calendário escolar porque existem cursos associados a ele." });
            }
        }

        return RedirectToAction(nameof(Index),
            new { successMessage = "Calendário escolar eliminado com sucesso." });
    }

    private bool SchoolCalendarExists(int? id)
    {
        return _context.SchoolCalendar.Any(e => e.SchoolCalendarId == id);
    }

    //metodo para preencher a dropdown com formato "StartYear | EndYear" concatenado
    private void PopulateAcademicYearsDropDownList(object? selectedAcademicYear = null)
    {
        var academicYears = _context.AcademicYear
            .OrderByDescending(ay => ay.StartYear)
            .Select(ay => new
            {
                ay.AcademicYearId,
                DisplayText = $"{ay.StartYear} | {ay.EndYear}"
            })
            .ToList();

        ViewBag.AcademicYearId = new SelectList(academicYears, "AcademicYearId", "DisplayText", selectedAcademicYear);
    }
}