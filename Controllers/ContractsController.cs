using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AccommodationManagement;
using UnivManagement.ViewModels;

public class ContractsController : Controller
{
    private readonly UniversityDbContext _context;

    public ContractsController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: CONTRACTS
    // Staff see every contract; a student only sees his/her own.
    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null, string? searchStudent = null, int? searchContractStateId = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        ViewBag.ContractStateId = new SelectList(_context.ContractState.OrderBy(s => s.ContractStateId), "ContractStateId", "Name", searchContractStateId);

        var contracts = ContractsWithRelatedData();

        if (!User.IsStaff())
        {
            var email = User.Identity?.Name;
            contracts = contracts.Where(c => c.Allocation!.AccommodationApplication!.Student!.Email == email);
        }

        if (!string.IsNullOrEmpty(searchStudent))
        {
            contracts = contracts.Where(c => c.Allocation!.AccommodationApplication!.Student!.Name.Contains(searchStudent)
                || c.Allocation!.AccommodationApplication!.Student!.NumStudent.Contains(searchStudent));
        }

        if (searchContractStateId != null)
        {
            contracts = contracts.Where(c => c.ContractStateId == searchContractStateId);
        }

        var queryOptions = await QueryOptions<Contract>.CreateAsync(
            contracts.OrderByDescending(c => c.StartDate).ThenBy(c => c.ContractId), page);

        ViewBag.SearchStudent = searchStudent;
        ViewBag.SearchContractStateId = searchContractStateId;

        return View(queryOptions);
    }

    // GET: CONTRACTS/Details/5
    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Details(int? id, string? successMessage = null, string? errorMessage = null)
    {
        if (id == null)
        {
            return NotFound();
        }

        var contract = await ContractsWithRelatedData()
            .FirstOrDefaultAsync(m => m.ContractId == id);

        if (contract == null || !CanAccess(contract))
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        ViewBag.ErrorMessage = errorMessage;

        return View(contract);
    }

    // POST: CONTRACTS/Sign/5
    // Signing activates the contract and the allocation, records the check-in and creates the first payment.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.All)]
    public async Task<IActionResult> Sign(int? id)
    {
        var contract = await ContractsWithRelatedData()
            .FirstOrDefaultAsync(c => c.ContractId == id);

        if (contract == null || !CanAccess(contract))
        {
            return View("NotFound");
        }

        var allocation = contract.Allocation!;

        if (contract.ContractStateId != ContractStateIds.PendingSignature
            || allocation.AllocationStateId != AllocationStateIds.Confirmed)
        {
            return Failed(contract.ContractId, "Only a pending contract of a confirmed allocation can be signed.");
        }

        if (contract.EndDate < DateTime.Today)
        {
            return Failed(contract.ContractId, "This contract has already ended.");
        }

        contract.ContractStateId = ContractStateIds.Active;
        contract.SignedDate = DateTime.Today;
        allocation.AllocationStateId = AllocationStateIds.Active;
        allocation.CheckInDate = DateTime.Today;

        // First payment: the whole month of entry plus the deposit.
        var entry = contract.StartDate > DateTime.Today ? contract.StartDate : DateTime.Today;
        await AddPaymentIfMissingAsync(contract, entry);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Failed(contract.ContractId, "The contract could not be signed. Please try again.");
        }

        return RedirectToAction(nameof(Details), new { id = contract.ContractId, successMessage = "Contract signed and check-in recorded." });
    }

    // POST: CONTRACTS/CheckOut/5
    // Ends the stay (normal or early). The month in which the student leaves is still paid.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> CheckOut(int? id)
    {
        var contract = await ContractsWithRelatedData()
            .FirstOrDefaultAsync(c => c.ContractId == id);

        if (contract == null)
        {
            return View("NotFound");
        }

        var allocation = contract.Allocation!;

        if (contract.ContractStateId != ContractStateIds.Active
            || allocation.AllocationStateId != AllocationStateIds.Active)
        {
            return Failed(contract.ContractId, "Only an active contract can be checked out.");
        }

        contract.ContractStateId = ContractStateIds.Terminated;
        allocation.AllocationStateId = AllocationStateIds.Ended;
        allocation.CheckOutDate = DateTime.Today;

        if (DateTime.Today >= contract.StartDate && DateTime.Today <= contract.EndDate)
        {
            await AddPaymentIfMissingAsync(contract, DateTime.Today);
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Failed(contract.ContractId, "The check-out could not be recorded. Please try again.");
        }

        return RedirectToAction(nameof(Details), new { id = contract.ContractId, successMessage = "Check-out recorded." });
    }

    // GET: CONTRACTS/Delete/5
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var contract = await ContractsWithRelatedData()
            .FirstOrDefaultAsync(m => m.ContractId == id);

        if (contract == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Success: The contract was already deleted by another user." });
        }

        return View(contract);
    }

    // POST: CONTRACTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AccommodationRoles.Staff)]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var contract = await ContractsWithRelatedData()
            .FirstOrDefaultAsync(m => m.ContractId == id);

        if (contract != null)
        {
            if (contract.ContractStateId != ContractStateIds.PendingSignature
                && contract.ContractStateId != ContractStateIds.Cancelled)
            {
                return Failed(contract.ContractId, "Signed contracts cannot be deleted.");
            }

            try
            {
                _context.Contract.Remove(contract);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "This contract has monthly payments. If you wish to delete this contract, please remove its payments first.");
                return View(contract);
            }
        }

        return RedirectToAction(nameof(Index), new { successMessage = "Contract deleted successfully." });
    }

    private IQueryable<Contract> ContractsWithRelatedData()
    {
        return _context.Contract
            .Include(c => c.Allocation)
                .ThenInclude(a => a!.AccommodationApplication)
                    .ThenInclude(app => app!.Student)
            .Include(c => c.SchoolCalendar)
                .ThenInclude(s => s!.AcademicYear)
            .Include(c => c.ContractState);
    }

    // Staff can access every contract; a student only his/her own.
    private bool CanAccess(Contract contract)
    {
        return User.IsStaff() || contract.Allocation?.AccommodationApplication?.Student?.Email == User.Identity?.Name;
    }

    // Adds the payment of the given month, unless it already exists. The first one includes the deposit.
    private async Task AddPaymentIfMissingAsync(Contract contract, DateTime date)
    {
        var month = new DateTime(date.Year, date.Month, 1);

        if (await _context.MonthlyPayment.AnyAsync(p => p.ContractId == contract.ContractId && p.ReferenceMonth == month))
        {
            return;
        }

        var isFirst = !await _context.MonthlyPayment.AnyAsync(p => p.ContractId == contract.ContractId);

        _context.MonthlyPayment.Add(new MonthlyPayment
        {
            ContractId = contract.ContractId,
            ReferenceMonth = month,
            DueDate = month.AddMonths(1).AddDays(-1),
            Amount = contract.MonthlyFee,
            DepositAmount = isFirst ? contract.DepositAmount : 0,
            PaymentStateId = PaymentStateIds.Pending
        });
    }

    private IActionResult Failed(int contractId, string message)
    {
        return RedirectToAction(nameof(Details), new { id = contractId, errorMessage = message });
    }
}
