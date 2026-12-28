using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AccommodationManagement;
using UnivManagement.ViewModels;

public class ResidenceStatesController : Controller
{
    private readonly UniversityDbContext _context;

    public ResidenceStatesController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: RESIDENCESTATES
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        var items = _context.ResidenceState.OrderBy(e => e.ResidenceStateId);
        var queryOptions = await QueryOptions<ResidenceState>.CreateAsync(items, page);

        return View(queryOptions);
    }

    // GET: RESIDENCESTATES/Create
    [Authorize(Roles = AccommodationRoles.Admin)]
    public IActionResult Create()
    {
        return View();
    }

    // POST: RESIDENCESTATES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Create([Bind("ResidenceStateId,Name")] ResidenceState residenceState)
    {
        if (await _context.ResidenceState.AnyAsync(e => e.Name == residenceState.Name))
        {
            ModelState.AddModelError(nameof(ResidenceState.Name), "A residence state with this name already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(residenceState);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "The residence state could not be created. Please try again later. If the problem persists, contact the administrator.");
                return View(residenceState);
            }

            return RedirectToAction(nameof(Index), new { successMessage = "Residence state created successfully." });
        }

        return View(residenceState);
    }

    // GET: RESIDENCESTATES/Edit/5
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var residenceState = await _context.ResidenceState.FindAsync(id);
        if (residenceState == null)
        {
            return View("NotFound");
        }

        return View(residenceState);
    }

    // POST: RESIDENCESTATES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Edit(int? id, [Bind("ResidenceStateId,Name")] ResidenceState residenceState)
    {
        if (id != residenceState.ResidenceStateId)
        {
            return NotFound();
        }

        if (await _context.ResidenceState.AnyAsync(e => e.Name == residenceState.Name && e.ResidenceStateId != residenceState.ResidenceStateId))
        {
            ModelState.AddModelError(nameof(ResidenceState.Name), "Another residence state with this name already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(residenceState);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ResidenceStateExists(residenceState.ResidenceStateId))
                {
                    return View("NotFound");
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Index), new { successMessage = "Residence state updated successfully." });
        }

        return View(residenceState);
    }

    // GET: RESIDENCESTATES/Delete/5
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var residenceState = await _context.ResidenceState.FirstOrDefaultAsync(m => m.ResidenceStateId == id);
        if (residenceState == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Success: The residence state was already deleted by another user." });
        }

        return View(residenceState);
    }

    // POST: RESIDENCESTATES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var residenceState = await _context.ResidenceState.FindAsync(id);
        if (residenceState != null)
        {
            try
            {
                _context.ResidenceState.Remove(residenceState);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "This residence state is used by residences. If you wish to delete it, please remove or change those records first.");
                return View(residenceState);
            }
        }

        return RedirectToAction(nameof(Index), new { successMessage = "Residence state deleted successfully." });
    }

    private bool ResidenceStateExists(int id)
    {
        return _context.ResidenceState.Any(e => e.ResidenceStateId == id);
    }
}
