using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AccommodationManagement;
using UnivManagement.ViewModels;

public class ResidenceTypesController : Controller
{
    private readonly UniversityDbContext _context;

    public ResidenceTypesController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: RESIDENCETYPES
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        var items = _context.ResidenceType.OrderBy(e => e.ResidenceTypeId);
        var queryOptions = await QueryOptions<ResidenceType>.CreateAsync(items, page);

        return View(queryOptions);
    }

    // GET: RESIDENCETYPES/Create
    [Authorize(Roles = AccommodationRoles.Admin)]
    public IActionResult Create()
    {
        return View();
    }

    // POST: RESIDENCETYPES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Create([Bind("ResidenceTypeId,Name,GenderCode")] ResidenceType residenceType)
    {
        if (await _context.ResidenceType.AnyAsync(e => e.Name == residenceType.Name))
        {
            ModelState.AddModelError(nameof(ResidenceType.Name), "A residence type with this name already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(residenceType);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "The residence type could not be created. Please try again later. If the problem persists, contact the administrator.");
                return View(residenceType);
            }

            return RedirectToAction(nameof(Index), new { successMessage = "Residence type created successfully." });
        }

        return View(residenceType);
    }

    // GET: RESIDENCETYPES/Edit/5
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var residenceType = await _context.ResidenceType.FindAsync(id);
        if (residenceType == null)
        {
            return View("NotFound");
        }

        return View(residenceType);
    }

    // POST: RESIDENCETYPES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Edit(int? id, [Bind("ResidenceTypeId,Name,GenderCode")] ResidenceType residenceType)
    {
        if (id != residenceType.ResidenceTypeId)
        {
            return NotFound();
        }

        if (await _context.ResidenceType.AnyAsync(e => e.Name == residenceType.Name && e.ResidenceTypeId != residenceType.ResidenceTypeId))
        {
            ModelState.AddModelError(nameof(ResidenceType.Name), "Another residence type with this name already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(residenceType);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ResidenceTypeExists(residenceType.ResidenceTypeId))
                {
                    return View("NotFound");
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Index), new { successMessage = "Residence type updated successfully." });
        }

        return View(residenceType);
    }

    // GET: RESIDENCETYPES/Delete/5
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var residenceType = await _context.ResidenceType.FirstOrDefaultAsync(m => m.ResidenceTypeId == id);
        if (residenceType == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Success: The residence type was already deleted by another user." });
        }

        return View(residenceType);
    }

    // POST: RESIDENCETYPES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var residenceType = await _context.ResidenceType.FindAsync(id);
        if (residenceType != null)
        {
            try
            {
                _context.ResidenceType.Remove(residenceType);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "This residence type is used by residences. If you wish to delete it, please remove or change those records first.");
                return View(residenceType);
            }
        }

        return RedirectToAction(nameof(Index), new { successMessage = "Residence type deleted successfully." });
    }

    private bool ResidenceTypeExists(int id)
    {
        return _context.ResidenceType.Any(e => e.ResidenceTypeId == id);
    }
}
