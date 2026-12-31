using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AccommodationManagement;
using UnivManagement.ViewModels;

public class MonthlyPaymentsController : Controller
{
    private readonly UniversityDbContext _context;

    public MonthlyPaymentsController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: MONTHLYPAYMENTS
    // Staff see every payment; a student only sees his/her own. The optional contractId shows one contract's payments.
    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null, string? searchStudent = null, int? searchPaymentStateId = null, int? contractId = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        ViewBag.PaymentStateId = new SelectList(_context.PaymentState.OrderBy(s => s.PaymentStateId), "PaymentStateId", "Name", searchPaymentStateId);

        await UpdatePaymentsAsync();

        var payments = PaymentsWithRelatedData();

        if (!User.IsStaff())
        {
            var email = User.Identity?.Name;
            payments = payments.Where(p => p.Contract!.Allocation!.AccommodationApplication!.Student!.Email == email);
        }

        if (contractId != null)
        {
            payments = payments.Where(p => p.ContractId == contractId);
        }

        if (!string.IsNullOrEmpty(searchStudent))
        {
            payments = payments.Where(p => p.Contract!.Allocation!.AccommodationApplication!.Student!.Name.Contains(searchStudent)
                || p.Contract!.Allocation!.AccommodationApplication!.Student!.NumStudent.Contains(searchStudent));
        }

        if (searchPaymentStateId != null)
        {
            payments = payments.Where(p => p.PaymentStateId == searchPaymentStateId);
        }

        var queryOptions = await QueryOptions<MonthlyPayment>.CreateAsync(
            payments.OrderBy(p => p.ContractId).ThenBy(p => p.ReferenceMonth), page);

        ViewBag.SearchStudent = searchStudent;
        ViewBag.SearchPaymentStateId = searchPaymentStateId;
        ViewBag.ContractId = contractId;

        return View(queryOptions);
    }

    // GET: MONTHLYPAYMENTS/Details/5
    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Details(int? id, string? successMessage = null)
    {
        if (id == null)
        {
            return NotFound();
        }

        await UpdatePaymentsAsync();

        var payment = await PaymentsWithRelatedData()
            .FirstOrDefaultAsync(m => m.MonthlyPaymentId == id);

        if (payment == null || !CanAccess(payment))
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        return View(payment);
    }

    // POST: MONTHLYPAYMENTS/Pay/5
    // The payment is recorded at the moment it is made. A student can only pay his/her own.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Pay(int? id)
    {
        var payment = await PaymentsWithRelatedData()
            .FirstOrDefaultAsync(p => p.MonthlyPaymentId == id);

        if (payment == null || !CanAccess(payment))
        {
            return View("NotFound");
        }

        if (payment.PaymentStateId != PaymentStateIds.Pending && payment.PaymentStateId != PaymentStateIds.Overdue)
        {
            return RedirectToAction(nameof(Details), new { id = payment.MonthlyPaymentId });
        }

        payment.PaymentStateId = PaymentStateIds.Paid;
        payment.PaidDate = DateTime.Today;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = payment.MonthlyPaymentId, successMessage = "Payment recorded." });
    }

    // Creates the missing monthly payments of active contracts (up to the current month) and marks late ones.
    // It runs when the payments are listed or opened, so no background service is needed.
    private async Task UpdatePaymentsAsync()
    {
        var today = DateTime.Today;
        var thisMonth = new DateTime(today.Year, today.Month, 1);

        var contracts = await _context.Contract
            .Where(c => c.ContractStateId == ContractStateIds.Active)
            .ToListAsync();

        foreach (var contract in contracts)
        {
            var months = await _context.MonthlyPayment
                .Where(p => p.ContractId == contract.ContractId)
                .Select(p => p.ReferenceMonth)
                .ToListAsync();

            // The first payment (with the deposit) is created when the contract is signed.
            if (months.Count == 0) continue;

            for (var month = months.Min().AddMonths(1); month <= thisMonth && month <= contract.EndDate; month = month.AddMonths(1))
            {
                if (months.Contains(month)) continue;

                _context.MonthlyPayment.Add(new MonthlyPayment
                {
                    ContractId = contract.ContractId,
                    ReferenceMonth = month,
                    DueDate = month.AddMonths(1).AddDays(-1),
                    Amount = contract.MonthlyFee,
                    PaymentStateId = PaymentStateIds.Pending
                });
            }
        }

        await _context.SaveChangesAsync();

        var late = await _context.MonthlyPayment
            .Where(p => p.PaymentStateId == PaymentStateIds.Pending && p.DueDate < today)
            .ToListAsync();

        foreach (var payment in late)
        {
            payment.PaymentStateId = PaymentStateIds.Overdue;
        }

        await _context.SaveChangesAsync();
    }

    private IQueryable<MonthlyPayment> PaymentsWithRelatedData()
    {
        return _context.MonthlyPayment
            .Include(p => p.Contract)
                .ThenInclude(c => c!.Allocation)
                    .ThenInclude(a => a!.AccommodationApplication)
                        .ThenInclude(app => app!.Student)
            .Include(p => p.PaymentState);
    }

    // Staff can access every payment; a student only his/her own.
    private bool CanAccess(MonthlyPayment payment)
    {
        return User.IsStaff()
            || payment.Contract?.Allocation?.AccommodationApplication?.Student?.Email == User.Identity?.Name;
    }
}
