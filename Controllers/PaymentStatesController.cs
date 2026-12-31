using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AccommodationManagement;
using UnivManagement.ViewModels;

public class PaymentStatesController : Controller
{
    private readonly UniversityDbContext _context;

    public PaymentStatesController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: PAYMENTSTATES
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        var items = _context.PaymentState.OrderBy(e => e.PaymentStateId);
        var queryOptions = await QueryOptions<PaymentState>.CreateAsync(items, page);

        return View(queryOptions);
    }

    // GET: PAYMENTSTATES/Create
    [Authorize(Roles = AccommodationRoles.Admin)]
    public IActionResult Create()
    {
        return View();
    }

    // POST: PAYMENTSTATES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Create([Bind("PaymentStateId,Name")] PaymentState paymentState)
    {
        if (await _context.PaymentState.AnyAsync(e => e.Name == paymentState.Name))
        {
            ModelState.AddModelError(nameof(PaymentState.Name), "A payment state with this name already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(paymentState);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "The payment state could not be created. Please try again later. If the problem persists, contact the administrator.");
                return View(paymentState);
            }

            return RedirectToAction(nameof(Index), new { successMessage = "Payment state created successfully." });
        }

        return View(paymentState);
    }

    // GET: PAYMENTSTATES/Edit/5
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var paymentState = await _context.PaymentState.FindAsync(id);
        if (paymentState == null)
        {
            return View("NotFound");
        }

        return View(paymentState);
    }

    // POST: PAYMENTSTATES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Edit(int? id, [Bind("PaymentStateId,Name")] PaymentState paymentState)
    {
        if (id != paymentState.PaymentStateId)
        {
            return NotFound();
        }

        if (await _context.PaymentState.AnyAsync(e => e.Name == paymentState.Name && e.PaymentStateId != paymentState.PaymentStateId))
        {
            ModelState.AddModelError(nameof(PaymentState.Name), "Another payment state with this name already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(paymentState);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PaymentStateExists(paymentState.PaymentStateId))
                {
                    return View("NotFound");
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Index), new { successMessage = "Payment state updated successfully." });
        }

        return View(paymentState);
    }

    // GET: PAYMENTSTATES/Delete/5
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var paymentState = await _context.PaymentState.FirstOrDefaultAsync(m => m.PaymentStateId == id);
        if (paymentState == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Success: The payment state was already deleted by another user." });
        }

        return View(paymentState);
    }

    // POST: PAYMENTSTATES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var paymentState = await _context.PaymentState.FindAsync(id);
        if (paymentState != null)
        {
            try
            {
                _context.PaymentState.Remove(paymentState);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "This payment state is used by monthly payments. If you wish to delete it, please remove or change those records first.");
                return View(paymentState);
            }
        }

        return RedirectToAction(nameof(Index), new { successMessage = "Payment state deleted successfully." });
    }

    private bool PaymentStateExists(int id)
    {
        return _context.PaymentState.Any(e => e.PaymentStateId == id);
    }
}
