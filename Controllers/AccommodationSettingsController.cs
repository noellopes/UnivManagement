using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AccommodationManagement;

public class AccommodationSettingsController : Controller
{
    private readonly UniversityDbContext _context;

    public AccommodationSettingsController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: ACCOMMODATIONSETTINGS
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Index(string? successMessage = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        // The table has exactly one row.
        var settings = await _context.AccommodationSettings
            .FirstOrDefaultAsync(s => s.AccommodationSettingsId == AccommodationSettings.SingleRowId);

        if (settings == null)
        {
            return View("NotFound");
        }

        return View(settings);
    }

    // GET: ACCOMMODATIONSETTINGS/Edit/1
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var settings = await _context.AccommodationSettings.FindAsync(id);
        if (settings == null)
        {
            return View("NotFound");
        }

        return View(settings);
    }

    // POST: ACCOMMODATIONSETTINGS/Edit/1
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Edit(int? id, [Bind("AccommodationSettingsId,MonthlyFee")] AccommodationSettings settings)
    {
        if (id != settings.AccommodationSettingsId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(settings);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SettingsExist(settings.AccommodationSettingsId))
                {
                    return View("NotFound");
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Index), new { successMessage = "Settings updated successfully." });
        }

        return View(settings);
    }

    private bool SettingsExist(int id)
    {
        return _context.AccommodationSettings.Any(e => e.AccommodationSettingsId == id);
    }
}
