using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    }
}
