using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.ViewModels;

namespace UnivManagement.Controllers {
    public class AdministrativeServicesController : Controller {
        private const int LATEST_REQUESTS = 5;

        private readonly UniversityDbContext _context;

        public AdministrativeServicesController(UniversityDbContext context) {
            _context = context;
        }

        // GET: AdministrativeServices
        public async Task<IActionResult> Index() {
            var requests = _context.ServiceRequests;

            // Same rule as ServiceRequest.IsClosed()
            var openRequests = requests.Where(r => r.ClosedAt == null && !r.Status!.IsFinal);

            var closingDates = await requests
                .Where(r => r.ClosedAt != null)
                .Select(r => new { r.CreatedAt, ClosedAt = r.ClosedAt!.Value })
                .ToListAsync();

            var model = new ServiceRequestDashboardViewModel {
                TotalRequests = await requests.CountAsync(),
                OpenRequests = await openRequests.CountAsync(),

                // Nobody written in the request and no current assignment
                UnassignedRequests = await openRequests.CountAsync(r => r.AssignedTo == null
                    && !_context.ServiceRequestAssignments.Any(a =>
                        a.ServiceRequestId == r.ServiceRequestId && a.EndedAt == null)),

                AverageDaysToClose = closingDates.Count == 0
                    ? null
                    : closingDates.Average(r => (r.ClosedAt - r.CreatedAt).TotalDays),

                // Statuses and types without requests are also listed, with 0
                RequestsByStatus = await _context.ServiceRequestStatuses
                    .OrderBy(s => s.DisplayOrder)
                    .Select(s => new ServiceRequestCount {
                        Id = s.ServiceRequestStatusId,
                        Name = s.Name,
                        Color = s.Color,
                        Count = requests.Count(r => r.ServiceRequestStatusId == s.ServiceRequestStatusId)
                    })
                    .ToListAsync(),

                RequestsByType = await _context.ServiceRequestTypes
                    .Select(t => new ServiceRequestCount {
                        Id = t.ServiceRequestTypeId,
                        Name = t.Name,
                        Count = requests.Count(r => r.ServiceRequestTypeId == t.ServiceRequestTypeId)
                    })
                    .OrderByDescending(t => t.Count)
                    .ThenBy(t => t.Name)
                    .ToListAsync(),

                LatestRequests = await requests
                    .Include(r => r.Status)
                    .OrderByDescending(r => r.CreatedAt)
                    .Take(LATEST_REQUESTS)
                    .ToListAsync()
            };

            return View(model);
        }
    }
}
