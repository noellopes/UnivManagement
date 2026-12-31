using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AccommodationManagement;
using UnivManagement.ViewModels;

public class AllocationStatesController : Controller
{
    private readonly UniversityDbContext _context;

    public AllocationStatesController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: ALLOCATIONSTATES
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        var items = _context.AllocationState.OrderBy(e => e.AllocationStateId);
        var queryOptions = await QueryOptions<AllocationState>.CreateAsync(items, page);

        return View(queryOptions);
    }

    // GET: ALLOCATIONSTATES/Create
    [Authorize(Roles = AccommodationRoles.Admin)]
    public IActionResult Create()
    {
        return View();
    }

    // POST: ALLOCATIONSTATES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Create([Bind("AllocationStateId,Name")] AllocationState allocationState)
    {
        if (await _context.AllocationState.AnyAsync(e => e.Name == allocationState.Name))
        {
            ModelState.AddModelError(nameof(AllocationState.Name), "A allocation state with this name already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(allocationState);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "The allocation state could not be created. Please try again later. If the problem persists, contact the administrator.");
                return View(allocationState);
            }

            return RedirectToAction(nameof(Index), new { successMessage = "Allocation state created successfully." });
        }

        return View(allocationState);
    }

    // GET: ALLOCATIONSTATES/Edit/5
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var allocationState = await _context.AllocationState.FindAsync(id);
        if (allocationState == null)
        {
            return View("NotFound");
        }

        return View(allocationState);
    }

    // POST: ALLOCATIONSTATES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Edit(int? id, [Bind("AllocationStateId,Name")] AllocationState allocationState)
    {
        if (id != allocationState.AllocationStateId)
        {
            return NotFound();
        }

        if (await _context.AllocationState.AnyAsync(e => e.Name == allocationState.Name && e.AllocationStateId != allocationState.AllocationStateId))
        {
            ModelState.AddModelError(nameof(AllocationState.Name), "Another allocation state with this name already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(allocationState);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AllocationStateExists(allocationState.AllocationStateId))
                {
                    return View("NotFound");
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Index), new { successMessage = "Allocation state updated successfully." });
        }

        return View(allocationState);
    }

    // GET: ALLOCATIONSTATES/Delete/5
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var allocationState = await _context.AllocationState.FirstOrDefaultAsync(m => m.AllocationStateId == id);
        if (allocationState == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Success: The allocation state was already deleted by another user." });
        }

        return View(allocationState);
    }

    // POST: ALLOCATIONSTATES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var allocationState = await _context.AllocationState.FindAsync(id);
        if (allocationState != null)
        {
            try
            {
                _context.AllocationState.Remove(allocationState);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "This allocation state is used by allocations. If you wish to delete it, please remove or change those records first.");
                return View(allocationState);
            }
        }

        return RedirectToAction(nameof(Index), new { successMessage = "Allocation state deleted successfully." });
    }

    private bool AllocationStateExists(int id)
    {
        return _context.AllocationState.Any(e => e.AllocationStateId == id);
    }
}

