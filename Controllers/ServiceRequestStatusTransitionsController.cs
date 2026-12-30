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
        public async Task<IActionResult> Index(int? statusId, int page = 1, string? successMessage = null)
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

            var model = await QueryOptions<ServiceRequestStatusTransition>.CreateAsync(query, page);

            ViewBag.Status = status;
            return View(model);
        }

        // GET: ServiceRequestStatusTransitions/Create?statusId=2
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(int? statusId)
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

            var transition = new ServiceRequestStatusTransition { FromStatusId = status.ServiceRequestStatusId };
            await PrepareCreateViewAsync(status);
            return View(transition);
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
                    ModelState.AddModelError(nameof(ServiceRequestStatusTransition.ToStatusId), "This status is already a next status.");
                }
            }

            await PrepareCreateViewAsync(status);
            return View(transition);
        }

        // GET: ServiceRequestStatusTransitions/Delete?fromStatusId=2&toStatusId=3
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? fromStatusId, int? toStatusId)
        {
            if (fromStatusId == null || toStatusId == null)
            {
                return NotFound();
            }

            var transition = await _context.ServiceRequestStatusTransitions
                .Include(t => t.From)
                .Include(t => t.To)
                .FirstOrDefaultAsync(t => t.FromStatusId == fromStatusId && t.ToStatusId == toStatusId);
            if (transition == null)
            {
                return RedirectToAction(nameof(Index),
                    new { statusId = fromStatusId, successMessage = "The next status was already deleted by another user." });
            }

            return View(transition);
        }

        // POST: ServiceRequestStatusTransitions/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int fromStatusId, int toStatusId)
        {
            var transition = await _context.ServiceRequestStatusTransitions.FindAsync(fromStatusId, toStatusId);
            if (transition != null)
            {
                _context.ServiceRequestStatusTransitions.Remove(transition);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index),
                new { statusId = fromStatusId, successMessage = "Next status deleted successfully." });
        }

        // The status we come from and the statuses that can be chosen as next (all except itself)
        private async Task PrepareCreateViewAsync(ServiceRequestStatus status)
        {
            var statuses = await _context.ServiceRequestStatuses
                .Where(s => s.ServiceRequestStatusId != status.ServiceRequestStatusId)
                .OrderBy(s => s.DisplayOrder)
                .ThenBy(s => s.ServiceRequestStatusId)
                .ToListAsync();

            ViewBag.Status = status;
            ViewData["ToStatusId"] = new SelectList(statuses,
                nameof(ServiceRequestStatus.ServiceRequestStatusId), nameof(ServiceRequestStatus.Name));
        }
    }
}
