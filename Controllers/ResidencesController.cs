using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AccommodationManagement;
using UnivManagement.ViewModels;

public class ResidencesController : Controller
{
    private readonly UniversityDbContext _context;

    public ResidencesController(UniversityDbContext context)
    {
        _context = context;
    }

    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null, string? searchName = null, int? searchResidenceTypeId = null, int? searchResidenceStateId = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        PopulateDropdowns(searchResidenceTypeId, searchResidenceStateId);

        var residences = _context.Residence
            .Include(r => r.ResidenceType)
            .Include(r => r.ResidenceState)
            .Include(r => r.Rooms)
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchName))
        {
            residences = residences.Where(r => r.Name.Contains(searchName));
        }

        if (searchResidenceTypeId != null)
        {
            residences = residences.Where(r => r.ResidenceTypeId == searchResidenceTypeId);
        }

        if (searchResidenceStateId != null)
        {
            residences = residences.Where(r => r.ResidenceStateId == searchResidenceStateId);
        }

        var queryOptions = await QueryOptions<Residence>.CreateAsync(residences.OrderBy(r => r.Name), page);

        ViewBag.SearchName = searchName;
        ViewBag.SearchResidenceTypeId = searchResidenceTypeId;
        ViewBag.SearchResidenceStateId = searchResidenceStateId;

        return View(queryOptions);
    }

    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Details(int? id, string? successMessage = null)
    {
        if (id == null)
        {
            return NotFound();
        }

        var residence = await _context.Residence
            .Include(r => r.ResidenceType)
            .Include(r => r.ResidenceState)
            .Include(r => r.Rooms)
            .FirstOrDefaultAsync(m => m.ResidenceId == id);

        if (residence == null)
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        return View(residence);
    }

    [Authorize(Roles = AccommodationRoles.Staff)]
    public IActionResult Create()
    {
        PopulateDropdowns();

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Create([Bind("ResidenceId,Name,Address,ResidenceTypeId,ResidenceStateId")] Residence residence)
    {
        if (await _context.Residence.AnyAsync(r => r.Name == residence.Name))
        {
            ModelState.AddModelError(nameof(Residence.Name), "A residence with this name already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(residence);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "The residence could not be created. Please try again later. If the problem persists, contact the administrator.");
                PopulateDropdowns(residence.ResidenceTypeId, residence.ResidenceStateId);
                return View(residence);
            }

            return RedirectToAction(nameof(Details), new { id = residence.ResidenceId, successMessage = "Residence successfully created." });
        }

        PopulateDropdowns(residence.ResidenceTypeId, residence.ResidenceStateId);
        return View(residence);
    }

    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var residence = await _context.Residence.FindAsync(id);
        if (residence == null)
        {
            return View("NotFound");
        }

        PopulateDropdowns(residence.ResidenceTypeId, residence.ResidenceStateId);

        return View(residence);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Edit(int? id, [Bind("ResidenceId,Name,Address,ResidenceTypeId,ResidenceStateId")] Residence residence)
    {
        if (id != residence.ResidenceId)
        {
            return NotFound();
        }

        if (await _context.Residence.AnyAsync(r => r.Name == residence.Name && r.ResidenceId != residence.ResidenceId))
        {
            ModelState.AddModelError(nameof(Residence.Name), "Another residence with this name already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(residence);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ResidenceExists(residence.ResidenceId))
                {
                    return View("NotFound");
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Details), new { id = residence.ResidenceId, successMessage = "Residence successfully updated." });
        }

        PopulateDropdowns(residence.ResidenceTypeId, residence.ResidenceStateId);
        return View(residence);
    }

    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var residence = await _context.Residence
            .Include(r => r.ResidenceType)
            .Include(r => r.ResidenceState)
            .Include(r => r.Rooms)
            .FirstOrDefaultAsync(m => m.ResidenceId == id);

        if (residence == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Success: The residence was already deleted by another user." });
        }

        return View(residence);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var residence = await _context.Residence
            .Include(r => r.ResidenceType)
            .Include(r => r.ResidenceState)
            .Include(r => r.Rooms)
            .FirstOrDefaultAsync(m => m.ResidenceId == id);

        if (residence != null)
        {
            try
            {
                _context.Residence.Remove(residence);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (residence.Rooms != null && residence.Rooms.Any())
                {
                    ModelState.AddModelError("", "This residence has rooms. If you wish to delete this residence, please remove its rooms first.");
                }
                else
                {
                    ModelState.AddModelError("", "The residence could not be deleted. Please try again later. If the problem persists, contact the administrator.");
                }

                return View(residence);
            }
        }

        return RedirectToAction(nameof(Index), new { successMessage = "Residence deleted successfully." });
    }

    private void PopulateDropdowns(int? residenceTypeId = null, int? residenceStateId = null)
    {
        ViewBag.ResidenceTypeId = new SelectList(_context.ResidenceType.OrderBy(t => t.Name), "ResidenceTypeId", "Name", residenceTypeId);
        ViewBag.ResidenceStateId = new SelectList(_context.ResidenceState.OrderBy(s => s.Name), "ResidenceStateId", "Name", residenceStateId);
    }

    private bool ResidenceExists(int id)
    {
        return _context.Residence.Any(e => e.ResidenceId == id);
    }
}
