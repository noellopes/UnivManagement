using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;
using UnivManagement.ViewModels;

namespace UnivManagement.Controllers
{
    // The next statuses a request can move to from each status
    [Authorize]
    public class ServiceRequestStatusTransitionsController : Controller
    {
        private readonly UniversityDbContext _context;

        public ServiceRequestStatusTransitionsController(UniversityDbContext context)
        {
            _context = context;
        }

        // GET: ServiceRequestStatusTransitions?statusId=2
        public async Task<IActionResult> Index(int? statusId, int page = 1, string? successMessage = null, int? statusRemoved = null)
        {
            if (statusId == null)
            {
                return NotFound();
            }

            var status = await _context.ServiceRequestStatuses.FindAsync(statusId);
            if (status == null)
            {
                return View("NotFound");
            }

            if (successMessage != null)
            {
                ViewBag.SuccessMessage = successMessage;
            }

            var query = _context.ServiceRequestStatusTransitions
                .Include(t => t.To)
                .Where(t => t.FromStatusId == statusId)
                .OrderBy(t => t.To!.DisplayOrder)
                .ThenBy(t => t.ToStatusId)
                .AsQueryable();

            ServiceRequestStatus? removed = null;
            if (statusRemoved != null)
            {
                removed = await _context.ServiceRequestStatuses.FindAsync(statusRemoved);
            }

            var model = new ServiceRequestStatusTransitionsViewModel
            {
                Status = status,
                TransitionsQueryOptions = await QueryOptions<ServiceRequestStatusTransition>.CreateAsync(query, page),
                StatusRemoved = removed
            };

            return View(model);
        }

        // GET: ServiceRequestStatusTransitions/Create?statusId=2
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(int? statusId, int? toStatusId = null)
        {
            if (statusId == null)
            {
                return NotFound();
            }

            var status = await _context.ServiceRequestStatuses.FindAsync(statusId);
            if (status == null)
            {
                return View("NotFound");
            }

            if (status.IsFinal)
            {
                return RedirectToAction(nameof(Index), new { statusId });
            }

            PrepareCreateView(status, toStatusId);
            return View(new ServiceRequestStatusTransition { FromStatusId = status.ServiceRequestStatusId, ToStatusId = toStatusId ?? 0 });
        }

        // POST: ServiceRequestStatusTransitions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("FromStatusId,ToStatusId")] ServiceRequestStatusTransition transition)
        {
            var status = await _context.ServiceRequestStatuses.FindAsync(transition.FromStatusId);
            if (status == null)
            {
                return View("NotFound");
            }

            // A request cannot leave a status that closes it
            if (status.IsFinal)
            {
                ModelState.AddModelError(string.Empty, "This status closes the request, so it cannot have next statuses.");
            }

            // A request cannot move to the status it already has
            if (transition.ToStatusId == transition.FromStatusId)
            {
                ModelState.AddModelError(nameof(ServiceRequestStatusTransition.ToStatusId), "A status cannot be its own next status.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(transition);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index),
                        new { statusId = transition.FromStatusId, successMessage = "Next status added successfully." });
                }
                catch (DbUpdateException)
                {
                    // The composite key does not allow the same pair twice
                    ModelState.AddModelError(string.Empty, "This status is already a next status, or the chosen status does not exist.");
                    _context.Entry(transition).State = EntityState.Detached;
                }
            }

            PrepareCreateView(status, transition.ToStatusId);
            return View(transition);
        }

        // POST: ServiceRequestStatusTransitions/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? fromStatusId, int? toStatusId)
        {
            if (fromStatusId == null || toStatusId == null)
            {
                return NotFound();
            }

            var transition = await _context.ServiceRequestStatusTransitions.FindAsync(fromStatusId, toStatusId);
            if (transition == null)
            {
                return RedirectToAction(nameof(Index),
                    new { statusId = fromStatusId, successMessage = "The next status was already removed by another user." });
            }

            _context.ServiceRequestStatusTransitions.Remove(transition);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { statusId = fromStatusId, statusRemoved = toStatusId });
        }

        // The status we come from and the statuses that can still be chosen as next (not itself and not already next)
        private void PrepareCreateView(ServiceRequestStatus status, int? selectedStatusId = null)
        {
            var availableStatuses = _context.ServiceRequestStatuses
                .Where(s => s.ServiceRequestStatusId != status.ServiceRequestStatusId
                    && !_context.ServiceRequestStatusTransitions.Any(t => t.FromStatusId == status.ServiceRequestStatusId && t.ToStatusId == s.ServiceRequestStatusId))
                .OrderBy(s => s.DisplayOrder)
                .ThenBy(s => s.ServiceRequestStatusId);

            ViewBag.Status = status;
            ViewData["ToStatusId"] = new SelectList(availableStatuses,
                nameof(ServiceRequestStatus.ServiceRequestStatusId), nameof(ServiceRequestStatus.Name), selectedStatusId);
        }
    }
}
