using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;
using UnivManagement.ViewModels;

namespace UnivManagement.Controllers {
    // Requests are never deleted: they are closed with a status, and every change stays in their history
    public class ServiceRequestsController : Controller {
        private readonly UniversityDbContext _context;

        public ServiceRequestsController(UniversityDbContext context) {
            _context = context;
        }

        // GET: ServiceRequests?search=...&status=2&type=1&page=2
        public async Task<IActionResult> Index(string? search, int? status, int? type, int page = 1, string? msg = null) {
            if (msg != null) {
                ViewBag.SuccessMessage = msg;
            }

            IQueryable<ServiceRequest> requests = _context.ServiceRequests
                .Include(r => r.Type)
                .Include(r => r.Status);

            if (!string.IsNullOrWhiteSpace(search)) {
                search = search.Trim();
                requests = requests.Where(r => r.Title.Contains(search)
                    || r.RequesterName.Contains(search)
                    || r.RequesterEmail.Contains(search));
            }
            if (status.HasValue) {
                requests = requests.Where(r => r.ServiceRequestStatusId == status.Value);
            }
            if (type.HasValue) {
                requests = requests.Where(r => r.ServiceRequestTypeId == type.Value);
            }

            // Keep the filter values so the view and the pagination can use them again
            ViewData["Search"] = search;
            ViewData["Status"] = status;
            ViewData["Type"] = type;
            await PopulateListsAsync(type, status);

            var queryOptions = await QueryOptions<ServiceRequest>.CreateAsync(
                requests.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.ServiceRequestId),
                page);

            return View(queryOptions);
        }

        // GET: ServiceRequests/Details/5
        public async Task<IActionResult> Details(int? id, string? msg = null) {
            if (id == null) {
                return NotFound();
            }

            var serviceRequest = await FindRequestAsync(id.Value);
            if (serviceRequest == null) {
                return View("NotFound");
            }

            if (msg != null) {
                ViewBag.SuccessMessage = msg;
            }

            // One button for each status the request can move to
            ViewBag.NextStatuses = await FindNextStatusesAsync(serviceRequest);
            return View(serviceRequest);
        }

        // GET: ServiceRequests/Create
        // GET: ServiceRequests/Create?requesterRole=Student
        public async Task<IActionResult> Create(RequesterRole? requesterRole) {
            // First step: ask who is asking, because each one can ask for different types
            if (!IsRequester(requesterRole)) {
                return View("ChooseRequester");
            }

            await PopulateListsAsync(requesterRole: requesterRole);
            return View(new ServiceRequest {
                RequesterRole = requesterRole!.Value,
                Title = string.Empty,
                RequesterName = string.Empty,
                RequesterEmail = string.Empty
            });
        }

        // POST: ServiceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Title,Description,ServiceRequestTypeId,RequesterRole,RequesterName,RequesterEmail")] ServiceRequest serviceRequest) {
            if (!IsRequester(serviceRequest.RequesterRole)) {
                return View("ChooseRequester");
            }

            await ValidateTypeAsync(serviceRequest.ServiceRequestTypeId, serviceRequest.RequesterRole);

            var firstStatus = await FindFirstStatusAsync();
            if (firstStatus == null) {
                ModelState.AddModelError(string.Empty, "There are no request statuses yet. Add them before creating requests.");
            }

            if (!ModelState.IsValid) {
                await PopulateListsAsync(serviceRequest.ServiceRequestTypeId, requesterRole: serviceRequest.RequesterRole);
                return View(serviceRequest);
            }

            // Status and dates are always set by the server, never by the form
            serviceRequest.ServiceRequestStatusId = firstStatus!.ServiceRequestStatusId;
            serviceRequest.CreatedAt = DateTime.Now;
            _context.Add(serviceRequest);

            // The history starts with the request. EF fills in the request id when it saves both
            _context.ServiceRequestHistories.Add(new ServiceRequestHistory {
                ServiceRequest = serviceRequest,
                NewStatusId = firstStatus.ServiceRequestStatusId,
                Action = "Request submitted",
                Author = serviceRequest.RequesterName,
                ChangedAt = serviceRequest.CreatedAt
            });
            await _context.SaveChangesAsync();

            return RedirectToAction(
                nameof(Details),
                new { id = serviceRequest.ServiceRequestId, msg = "Request created successfully." });
        }

        // GET: ServiceRequests/Edit/5
        public async Task<IActionResult> Edit(int? id) {
            if (id == null) {
                return NotFound();
            }

            var serviceRequest = await FindRequestAsync(id.Value);
            if (serviceRequest == null) {
                return View("NotFound");
            }

            ViewBag.StatusName = serviceRequest.Status?.Name;
            await PopulateListsAsync(serviceRequest.ServiceRequestTypeId);
            return View(serviceRequest);
        }

        // POST: ServiceRequests/Edit/5
        // The status is not in the form: it only changes through ChangeStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("ServiceRequestId,Title,Description,ServiceRequestTypeId,RequesterName,RequesterEmail,AssignedTo")] ServiceRequest posted) {
            if (id != posted.ServiceRequestId) {
                return NotFound();
            }

            var serviceRequest = await FindRequestAsync(id);
            if (serviceRequest == null) {
                return View("NotFound");
            }

            await ValidateTypeAsync(posted.ServiceRequestTypeId);

            if (!ModelState.IsValid) {
                ViewBag.StatusName = serviceRequest.Status?.Name;
                await PopulateListsAsync(posted.ServiceRequestTypeId);
                return View(posted);
            }

            // Copy only the editable fields; status and CreatedAt are kept from the database
            serviceRequest.Title = posted.Title;
            serviceRequest.Description = posted.Description;
            serviceRequest.ServiceRequestTypeId = posted.ServiceRequestTypeId;
            serviceRequest.RequesterName = posted.RequesterName;
            serviceRequest.RequesterEmail = posted.RequesterEmail;
            serviceRequest.AssignedTo = string.IsNullOrWhiteSpace(posted.AssignedTo) ? null : posted.AssignedTo.Trim();
            serviceRequest.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction(
                nameof(Details),
                new { id = serviceRequest.ServiceRequestId, msg = "Request edited successfully." });
        }

        // GET: ServiceRequests/ChangeStatus/5?newStatusId=4
        public async Task<IActionResult> ChangeStatus(int? id, int? newStatusId) {
            if (id == null || newStatusId == null) {
                return NotFound();
            }

            var serviceRequest = await FindRequestAsync(id.Value);
            if (serviceRequest == null) {
                return View("NotFound");
            }

            await PrepareChangeStatusViewAsync(serviceRequest, newStatusId.Value);
            return View(new ChangeStatusViewModel {
                ServiceRequestId = id.Value,
                NewStatusId = newStatusId.Value
            });
        }

        // POST: ServiceRequests/ChangeStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id,
            [Bind("ServiceRequestId,NewStatusId,FuncionarioId,Note")] ChangeStatusViewModel posted) {
            if (id != posted.ServiceRequestId) {
                return NotFound();
            }

            var serviceRequest = await FindRequestAsync(id);
            if (serviceRequest == null) {
                return View("NotFound");
            }

            var newStatus = await PrepareChangeStatusViewAsync(serviceRequest, posted.NewStatusId);
            if (newStatus == null) {
                return View(posted);
            }

            var funcionario = posted.FuncionarioId == null
                ? null
                : await _context.Funcionario.FindAsync(posted.FuncionarioId);
            if (posted.FuncionarioId != null && funcionario == null) {
                ModelState.AddModelError(nameof(ChangeStatusViewModel.FuncionarioId), "Please choose an employee from the list.");
            }
            if (newStatus.RequiresNote && string.IsNullOrWhiteSpace(posted.Note)) {
                ModelState.AddModelError(nameof(ChangeStatusViewModel.Note), $"A note is required to set the status {newStatus.Name}.");
            }

            if (!ModelState.IsValid) {
                return View(posted);
            }

            await ChangeStatusAsync(serviceRequest, newStatus, funcionario!.Nome, posted.Note);

            return RedirectToAction(
                nameof(Details),
                new { id = serviceRequest.ServiceRequestId, msg = $"Status changed to {newStatus.Name}." });
        }

        // The only place where the status of a request changes: the request and its new history entry
        // are saved together, so the status shown is always the one of the last entry
        private async Task ChangeStatusAsync(ServiceRequest serviceRequest, ServiceRequestStatus newStatus, string author, string? note) {
            var now = DateTime.Now;

            _context.ServiceRequestHistories.Add(new ServiceRequestHistory {
                ServiceRequestId = serviceRequest.ServiceRequestId,
                OldStatusId = serviceRequest.ServiceRequestStatusId,
                NewStatusId = newStatus.ServiceRequestStatusId,
                Action = newStatus.IsFinal ? $"Request {newStatus.Name.ToLower()}" : "Status changed",
                Author = author,
                Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
                ChangedAt = now
            });

            serviceRequest.Status = newStatus;
            serviceRequest.UpdatedAt = now;
            if (newStatus.IsFinal) {
                serviceRequest.ClosedAt = now;
            }

            await _context.SaveChangesAsync();
        }

        // The statuses a request can move to: any other one while it is open, except going back to the first.
        // When the table of status transitions exists, this is the only method that has to change
        private async Task<List<ServiceRequestStatus>> FindNextStatusesAsync(ServiceRequest serviceRequest) {
            if (serviceRequest.IsClosed()) {
                return new List<ServiceRequestStatus>();
            }

            var firstStatus = await FindFirstStatusAsync();
            var statuses = await _context.ServiceRequestStatuses.OrderBy(s => s.DisplayOrder).ToListAsync();

            return statuses
                .Where(s => s.ServiceRequestStatusId != serviceRequest.ServiceRequestStatusId
                    && s.ServiceRequestStatusId != firstStatus?.ServiceRequestStatusId)
                .ToList();
        }

        // What the ChangeStatus page shows. Returns null if the request cannot move to that status
        private async Task<ServiceRequestStatus?> PrepareChangeStatusViewAsync(ServiceRequest serviceRequest, int newStatusId) {
            var newStatus = (await FindNextStatusesAsync(serviceRequest))
                .FirstOrDefault(s => s.ServiceRequestStatusId == newStatusId);

            var funcionarios = await _context.Funcionario
                .Where(f => f.Ativo)
                .OrderBy(f => f.Nome)
                .ToListAsync();

            ViewBag.Request = serviceRequest;
            ViewBag.NewStatus = newStatus;
            ViewData["Funcionarios"] = new SelectList(funcionarios,
                nameof(Funcionario.FuncionarioId), nameof(Funcionario.Nome));

            return newStatus;
        }

        private async Task<ServiceRequest?> FindRequestAsync(int id) {
            return await _context.ServiceRequests
                .Include(r => r.Type)
                .Include(r => r.Status)
                .FirstOrDefaultAsync(r => r.ServiceRequestId == id);
        }

        // New requests start with the first status of the list that does not close the request
        private async Task<ServiceRequestStatus?> FindFirstStatusAsync() {
            return await _context.ServiceRequestStatuses
                .Where(s => !s.IsFinal)
                .OrderBy(s => s.DisplayOrder)
                .FirstOrDefaultAsync();
        }

        // "Anyone" is only for request types: a request is always made by a student, a teacher or an employee
        private static bool IsRequester(RequesterRole? role) {
            return role is RequesterRole.Student or RequesterRole.Teacher or RequesterRole.Employee;
        }

        private async Task ValidateTypeAsync(int typeId, RequesterRole? requesterRole = null) {
            // Leaving the select empty fails the model binding with a generic message, so ours replaces it
            ModelState.Remove(nameof(ServiceRequest.ServiceRequestTypeId));

            var type = await _context.ServiceRequestTypes.FindAsync(typeId);
            if (type == null) {
                ModelState.AddModelError(nameof(ServiceRequest.ServiceRequestTypeId), "Please choose a request type from the list.");
            } else if (requesterRole != null && type.AllowedRole != RequesterRole.Anyone && type.AllowedRole != requesterRole) {
                // The list only offers valid types, but the form can be changed in the browser
                ModelState.AddModelError(nameof(ServiceRequest.ServiceRequestTypeId), "This type of request is not available for this requester.");
            }
        }

        // Types and statuses for the select lists of the forms and the filters
        private async Task PopulateListsAsync(int? selectedTypeId = null, int? selectedStatusId = null, RequesterRole? requesterRole = null) {
            // With a role, only the types for that role and the ones for anyone
            var types = await _context.ServiceRequestTypes
                .Where(t => requesterRole == null || t.AllowedRole == RequesterRole.Anyone || t.AllowedRole == requesterRole)
                .OrderBy(t => t.Name)
                .ToListAsync();
            ViewData["Types"] = new SelectList(types,
                nameof(ServiceRequestType.ServiceRequestTypeId), nameof(ServiceRequestType.Name), selectedTypeId);

            var statuses = await _context.ServiceRequestStatuses.OrderBy(s => s.DisplayOrder).ToListAsync();
            ViewData["Statuses"] = new SelectList(statuses,
                nameof(ServiceRequestStatus.ServiceRequestStatusId), nameof(ServiceRequestStatus.Name), selectedStatusId);
        }
    }
}
