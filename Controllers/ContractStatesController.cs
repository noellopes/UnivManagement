using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AccommodationManagement;
using UnivManagement.ViewModels;

public class ContractStatesController : Controller
{
    private readonly UniversityDbContext _context;

    public ContractStatesController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: CONTRACTSTATES
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        var items = _context.ContractState.OrderBy(e => e.ContractStateId);
        var queryOptions = await QueryOptions<ContractState>.CreateAsync(items, page);

        return View(queryOptions);
    }

    // GET: CONTRACTSTATES/Create
    [Authorize(Roles = AccommodationRoles.Admin)]
    public IActionResult Create()
    {
        return View();
    }

    // POST: CONTRACTSTATES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Create([Bind("ContractStateId,Name")] ContractState contractState)
    {
        if (await _context.ContractState.AnyAsync(e => e.Name == contractState.Name))
        {
            ModelState.AddModelError(nameof(ContractState.Name), "A contract state with this name already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(contractState);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "The contract state could not be created. Please try again later. If the problem persists, contact the administrator.");
                return View(contractState);
            }

            return RedirectToAction(nameof(Index), new { successMessage = "Contract state created successfully." });
        }

        return View(contractState);
    }

    // GET: CONTRACTSTATES/Edit/5
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var contractState = await _context.ContractState.FindAsync(id);
        if (contractState == null)
        {
            return View("NotFound");
        }

        return View(contractState);
    }

    // POST: CONTRACTSTATES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Edit(int? id, [Bind("ContractStateId,Name")] ContractState contractState)
    {
        if (id != contractState.ContractStateId)
        {
            return NotFound();
        }

        if (await _context.ContractState.AnyAsync(e => e.Name == contractState.Name && e.ContractStateId != contractState.ContractStateId))
        {
            ModelState.AddModelError(nameof(ContractState.Name), "Another contract state with this name already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(contractState);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ContractStateExists(contractState.ContractStateId))
                {
                    return View("NotFound");
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Index), new { successMessage = "Contract state updated successfully." });
        }

        return View(contractState);
    }

    // GET: CONTRACTSTATES/Delete/5
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var contractState = await _context.ContractState.FirstOrDefaultAsync(m => m.ContractStateId == id);
        if (contractState == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Success: The contract state was already deleted by another user." });
        }

        return View(contractState);
    }

    // POST: CONTRACTSTATES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var contractState = await _context.ContractState.FindAsync(id);
        if (contractState != null)
        {
            try
            {
                _context.ContractState.Remove(contractState);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "This contract state is used by contracts. If you wish to delete it, please remove or change those records first.");
                return View(contractState);
            }
        }

        return RedirectToAction(nameof(Index), new { successMessage = "Contract state deleted successfully." });
    }

    private bool ContractStateExists(int id)
    {
        return _context.ContractState.Any(e => e.ContractStateId == id);
    }
}
