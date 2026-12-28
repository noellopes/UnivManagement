using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AccommodationManagement;
using UnivManagement.ViewModels;

public class ApplicationStatesController : Controller
{
    private readonly UniversityDbContext _context;

    public ApplicationStatesController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: APPLICATIONSTATES
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        var items = _context.ApplicationState.OrderBy(e => e.ApplicationStateId);
        var queryOptions = await QueryOptions<ApplicationState>.CreateAsync(items, page);

        return View(queryOptions);
    }

    // GET: APPLICATIONSTATES/Create
    [Authorize(Roles = AccommodationRoles.Admin)]
    public IActionResult Create()
    {
        return View();
    }

    // POST: APPLICATIONSTATES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Create([Bind("ApplicationStateId,Name")] ApplicationState applicationState)
    {
        if (await _context.ApplicationState.AnyAsync(e => e.Name == applicationState.Name))
        {
            ModelState.AddModelError(nameof(ApplicationState.Name), "A application state with this name already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(applicationState);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "The application state could not be created. Please try again later. If the problem persists, contact the administrator.");
                return View(applicationState);
            }

            return RedirectToAction(nameof(Index), new { successMessage = "Application state created successfully." });
        }

        return View(applicationState);
    }

    // GET: APPLICATIONSTATES/Edit/5
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var applicationState = await _context.ApplicationState.FindAsync(id);
        if (applicationState == null)
        {
            return View("NotFound");
        }

        return View(applicationState);
    }

    // POST: APPLICATIONSTATES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Edit(int? id, [Bind("ApplicationStateId,Name")] ApplicationState applicationState)
    {
        if (id != applicationState.ApplicationStateId)
        {
            return NotFound();
        }

        if (await _context.ApplicationState.AnyAsync(e => e.Name == applicationState.Name && e.ApplicationStateId != applicationState.ApplicationStateId))
        {
            ModelState.AddModelError(nameof(ApplicationState.Name), "Another application state with this name already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(applicationState);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ApplicationStateExists(applicationState.ApplicationStateId))
                {
                    return View("NotFound");
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Index), new { successMessage = "Application state updated successfully." });
        }

        return View(applicationState);
    }

    // GET: APPLICATIONSTATES/Delete/5
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var applicationState = await _context.ApplicationState.FirstOrDefaultAsync(m => m.ApplicationStateId == id);
        if (applicationState == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Success: The application state was already deleted by another user." });
        }

        return View(applicationState);
    }

    // POST: APPLICATIONSTATES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var applicationState = await _context.ApplicationState.FindAsync(id);
        if (applicationState != null)
        {
            try
            {
                _context.ApplicationState.Remove(applicationState);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "This application state is used by applications. If you wish to delete it, please remove or change those records first.");
                return View(applicationState);
            }
        }

        return RedirectToAction(nameof(Index), new { successMessage = "Application state deleted successfully." });
    }

    private bool ApplicationStateExists(int id)
    {
        return _context.ApplicationState.Any(e => e.ApplicationStateId == id);
    }
}
