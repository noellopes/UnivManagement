using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;
using UnivManagement.ViewModels;

namespace UnivManagement.Controllers {
    // The history is a log: entries can be listed, read and added (notes), but never edited or deleted
    [Authorize(Roles = IdentitySeeder.ALL_ROLES)]
    public class ServiceRequestHistoriesController : Controller
    {
        private readonly UniversityDbContext _context;

        public ServiceRequestHistoriesController(UniversityDbContext context)
        {
            _context = context;
        }

        // GET: ServiceRequestHistories
        // GET: ServiceRequestHistories?requestId=5 (only the history of one request)
        public async Task<IActionResult> Index(int? requestId, int page = 1, string? msg = null)
        {
            if (msg != null)
            {
                ViewBag.SuccessMessage = msg;
            }

            IQueryable<ServiceRequestHistory> histories = _context.ServiceRequestHistories
                .Include(h => h.ServiceRequest)
                .Include(h => h.OldStatus)
                .Include(h => h.NewStatus);

            // Anyone who is not staff only sees the history of the requests they asked for
            if (!IsStaff())
            {
                var email = User.Identity?.Name;
                histories = histories.Where(h => h.ServiceRequest!.RequesterEmail == email);
            }

            if (requestId != null)
            {
                var request = await _context.ServiceRequests.FindAsync(requestId);
                if (request == null || !CanSee(request))
                {
                    return NotFound();
                }

                ViewBag.RequestId = request.ServiceRequestId;
                ViewBag.RequestTitle = request.Title;
                histories = histories.Where(h => h.ServiceRequestId == requestId);
            }

            var queryOptions = await QueryOptions<ServiceRequestHistory>.CreateAsync(
                histories.OrderByDescending(h => h.ChangedAt).ThenByDescending(h => h.ServiceRequestHistoryId),
                page);

            return View(queryOptions);
        }

        // GET: ServiceRequestHistories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviceRequestHistory = await _context.ServiceRequestHistories
                .Include(h => h.ServiceRequest)
                .Include(h => h.OldStatus)
                .Include(h => h.NewStatus)
                .FirstOrDefaultAsync(m => m.ServiceRequestHistoryId == id);

            if (serviceRequestHistory == null || !CanSee(serviceRequestHistory.ServiceRequest!))
            {
                return View("NotFound");
            }

            return View(serviceRequestHistory);
        }

        // GET: ServiceRequestHistories/Create?requestId=5
        [Authorize(Roles = IdentitySeeder.STAFF_ROLES)]
        public async Task<IActionResult> Create(int? requestId)
        {
            if (requestId == null)
            {
                return NotFound();
            }

            var request = await _context.ServiceRequests.FindAsync(requestId);
            if (request == null)
            {
                return NotFound();
            }

            ViewBag.RequestTitle = request.Title;
            return View(new ServiceRequestHistory
            {
                ServiceRequestId = request.ServiceRequestId,
                Action = "Note added",
                Author = string.Empty
            });
        }

        // POST: ServiceRequestHistories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = IdentitySeeder.STAFF_ROLES)]
        public async Task<IActionResult> Create([Bind("ServiceRequestId,Note")] ServiceRequestHistory serviceRequestHistory)
        {
            // The user does not type the action: everything created here is a note
            serviceRequestHistory.Action = "Note added";
            ModelState.Remove(nameof(ServiceRequestHistory.Action));

            // The author is the logged-in user, never what the form sends
            serviceRequestHistory.Author = await FindAuthorAsync();
            ModelState.Remove(nameof(ServiceRequestHistory.Author));

            if (string.IsNullOrWhiteSpace(serviceRequestHistory.Note))
            {
                ModelState.AddModelError(nameof(ServiceRequestHistory.Note), "The note is required.");
            }

            var request = await _context.ServiceRequests.FindAsync(serviceRequestHistory.ServiceRequestId);
            if (request == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Add(serviceRequestHistory);
                await _context.SaveChangesAsync();
                return RedirectToAction(
                    nameof(Index),
                    new { requestId = request.ServiceRequestId, msg = "Note added successfully." });
            }

            ViewBag.RequestTitle = request.Title;
            return View(serviceRequestHistory);
        }

        // Staff handle every request; anyone else only deals with the ones they asked for
        private bool IsStaff()
        {
            return User.IsInRole(IdentitySeeder.ADMIN_ROLE) || User.IsInRole(IdentitySeeder.EMPLOYEE_ROLE);
        }

        private bool CanSee(ServiceRequest serviceRequest)
        {
            return IsStaff() || string.Equals(serviceRequest.RequesterEmail, User.Identity?.Name, StringComparison.OrdinalIgnoreCase);
        }

        // Who signs what the user does: the employee of the account, or the email if the account has no employee record
        private async Task<string> FindAuthorAsync()
        {
            var email = User.Identity?.Name;
            var funcionario = await _context.Funcionario.FirstOrDefaultAsync(f => f.Email == email);
            return funcionario?.Nome ?? email ?? string.Empty;
        }
    }
}
