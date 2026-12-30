using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;
using UnivManagement.ViewModels;

namespace UnivManagement.Controllers {
    // Requests are never deleted: they are closed with a status, and every change stays in their history
    [Authorize(Roles = IdentitySeeder.ALL_ROLES)]
    public class ServiceRequestsController : Controller {
        // The only status a requester can set by themselves
        private const string CANCELLED_STATUS = "Cancelled";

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

            // Anyone who is not staff only sees the requests they asked for
            if (!IsStaff()) {
                var email = User.Identity?.Name;
                requests = requests.Where(r => r.RequesterEmail == email);
            }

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
            if (serviceRequest == null || !CanSee(serviceRequest)) {
                return View("NotFound");
            }

            if (msg != null) {
                ViewBag.SuccessMessage = msg;
            }

            // One button for each status the request can move to
            var nextStatuses = await FindNextStatusesAsync(serviceRequest);
            ViewBag.NextStatuses = nextStatuses;
            // Someone who is not staff can only cancel their own request (this page is already limited to it)
            ViewBag.CanCancel = !IsStaff() && nextStatuses.Any(s => s.Name == CANCELLED_STATUS);
            return View(serviceRequest);
        }

        // GET: ServiceRequests/Create
        // GET: ServiceRequests/Create?requesterRole=Student
        public async Task<IActionResult> Create(RequesterRole? requesterRole) {
            // Someone who is not staff always asks as themselves, so they skip the first step
            requesterRole = RequesterRoleOfUser() ?? requesterRole;

            // First step: ask who is asking, because each one can ask for different types
            if (!IsRequester(requesterRole)) {
                return View("ChooseRequester");
            }

            var serviceRequest = new ServiceRequest {
                RequesterRole = requesterRole!.Value,
                Title = string.Empty,
                RequesterName = string.Empty,
                RequesterEmail = string.Empty
            };
            await PopulateListsAsync(requesterRole: requesterRole);
            await PopulatePeopleAsync(serviceRequest);
            return View(serviceRequest);
        }

        // POST: ServiceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Title,Description,ServiceRequestTypeId,RequesterRole,StudentId,FuncionarioId,RequesterName,RequesterEmail")] ServiceRequest serviceRequest) {
            // Someone who is not staff always asks as themselves, whatever the form sends
            await SetOwnRequesterAsync(serviceRequest);

            if (!IsRequester(serviceRequest.RequesterRole)) {
                return View("ChooseRequester");
            }

            await SetRequesterAsync(serviceRequest);
            await ValidateTypeAsync(serviceRequest.ServiceRequestTypeId, serviceRequest.RequesterRole);

            var firstStatus = await FindFirstStatusAsync();
            if (firstStatus == null) {
                ModelState.AddModelError(string.Empty, "There are no request statuses yet. Add them before creating requests.");
            }

            if (!ModelState.IsValid) {
                await PopulateListsAsync(serviceRequest.ServiceRequestTypeId, requesterRole: serviceRequest.RequesterRole);
                await PopulatePeopleAsync(serviceRequest);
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
        [Authorize(Roles = IdentitySeeder.STAFF_ROLES)]
        public async Task<IActionResult> Edit(int? id) {
            if (id == null) {
                return NotFound();
            }

            var serviceRequest = await FindRequestAsync(id.Value);
            if (serviceRequest == null) {
                return View("NotFound");
            }

            await PrepareEditViewAsync(serviceRequest, serviceRequest.ServiceRequestTypeId);
            return View(serviceRequest);
        }

        // POST: ServiceRequests/Edit/5
        // The status is not in the form: it only changes through ChangeStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = IdentitySeeder.STAFF_ROLES)]
        public async Task<IActionResult> Edit(int id,
            [Bind("ServiceRequestId,Title,Description,ServiceRequestTypeId,RequesterName,RequesterEmail,AssignedTo")] ServiceRequest posted) {
            if (id != posted.ServiceRequestId) {
                return NotFound();
            }

            var serviceRequest = await FindRequestAsync(id);
            if (serviceRequest == null) {
                return View("NotFound");
            }

            // The name and email of a linked person come from their record: they are not edited here
            if (serviceRequest.HasLinkedPerson()) {
                CopyRequester(posted, serviceRequest.RequesterName, serviceRequest.RequesterEmail);
            }

            // Only a new type has to suit the requester: the current one can always stay
            var typeChanged = posted.ServiceRequestTypeId != serviceRequest.ServiceRequestTypeId;
            await ValidateTypeAsync(posted.ServiceRequestTypeId, typeChanged ? RoleOf(serviceRequest) : null);

            if (!ModelState.IsValid) {
                await PrepareEditViewAsync(serviceRequest, posted.ServiceRequestTypeId);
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
        [Authorize(Roles = IdentitySeeder.STAFF_ROLES)]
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
        [Authorize(Roles = IdentitySeeder.STAFF_ROLES)]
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

            // Only active employees, as in the list of the form
            var funcionario = posted.FuncionarioId == null
                ? null
                : await _context.Funcionario.FirstOrDefaultAsync(f => f.FuncionarioId == posted.FuncionarioId && f.Ativo);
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

        // POST: ServiceRequests/Cancel/5
        // The only change of status that someone who is not staff can make: cancelling a request of their own.
        // Staff use ChangeStatus, where they say who they are
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var serviceRequest = await FindRequestAsync(id);
            if (serviceRequest == null || IsStaff() || !CanSee(serviceRequest))
            {
                return View("NotFound");
            }

            var cancelled = (await FindNextStatusesAsync(serviceRequest)).FirstOrDefault(s => s.Name == CANCELLED_STATUS);
            if (cancelled == null)
            {
                return RedirectToAction(nameof(Details), new { id });
            }

            await ChangeStatusAsync(serviceRequest, cancelled, serviceRequest.RequesterName, null);

            return RedirectToAction(nameof(Details), new { id, msg = "Request cancelled." });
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

        // Staff handle every request; anyone else only deals with the ones they asked for
        private bool IsStaff() {
            return User.IsInRole(IdentitySeeder.ADMIN_ROLE) || User.IsInRole(IdentitySeeder.EMPLOYEE_ROLE);
        }

        private bool CanSee(ServiceRequest serviceRequest) {
            return IsStaff() || string.Equals(serviceRequest.RequesterEmail, User.Identity?.Name, StringComparison.OrdinalIgnoreCase);
        }

        // The requester type of someone who is not staff comes from their account. Staff have none: they choose it
        private RequesterRole? RequesterRoleOfUser()
        {
            if (User.IsInRole(IdentitySeeder.STUDENT_ROLE))
            {
                return RequesterRole.Student;
            }
            if (User.IsInRole(IdentitySeeder.TEACHER_ROLE))
            {
                return RequesterRole.Teacher;
            }
            return null;
        }

        // Role and person come from the account, never from the form: a student is the one with their email,
        // and a teacher keeps the name they type but always has the email of their account
        private async Task SetOwnRequesterAsync(ServiceRequest serviceRequest)
        {
            var role = RequesterRoleOfUser();
            if (role == null)
            {
                return;
            }

            serviceRequest.RequesterRole = role.Value;
            var email = User.Identity?.Name;

            if (role == RequesterRole.Student)
            {
                var student = await _context.Student.FirstOrDefaultAsync(s => s.Email == email);
                if (student == null)
                {
                    ModelState.AddModelError(string.Empty, "There is no student with the email of your account.");
                }
                serviceRequest.StudentId = student?.StudentId;
            }
            else
            {
                ModelState.Remove(nameof(ServiceRequest.RequesterEmail));
                serviceRequest.RequesterEmail = email ?? string.Empty;
            }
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

        // Requests made before the requester type existed have none, so their types are not filtered
        private static RequesterRole? RoleOf(ServiceRequest serviceRequest) {
            return IsRequester(serviceRequest.RequesterRole) ? serviceRequest.RequesterRole : null;
        }

        // What the edit page needs besides the request: what it shows but cannot change, and the types
        private async Task PrepareEditViewAsync(ServiceRequest serviceRequest, int selectedTypeId) {
            ViewBag.StatusName = serviceRequest.Status?.Name;
            ViewBag.RequesterRole = RoleOf(serviceRequest);
            ViewBag.HasLinkedPerson = serviceRequest.HasLinkedPerson();
            await PopulateListsAsync(selectedTypeId, requesterRole: RoleOf(serviceRequest),
                currentTypeId: serviceRequest.ServiceRequestTypeId);
        }

        // Students and employees are chosen from a list, so their name and email come from the database.
        // Teachers write them, because there are no teachers in the database yet
        private async Task SetRequesterAsync(ServiceRequest serviceRequest) {
            // Only the id that matches the role is kept, whatever the form sends
            switch (serviceRequest.RequesterRole) {
                case RequesterRole.Student:
                    serviceRequest.FuncionarioId = null;
                    var student = await _context.Student.FirstOrDefaultAsync(s => s.StudentId == serviceRequest.StudentId);
                    if (student == null) {
                        ModelState.AddModelError(nameof(ServiceRequest.StudentId), "Please choose a student from the list.");
                    }
                    CopyRequester(serviceRequest, student?.Name, student?.Email);
                    break;

                case RequesterRole.Employee:
                    serviceRequest.StudentId = null;
                    var employee = await _context.Funcionario
                        .FirstOrDefaultAsync(f => f.FuncionarioId == serviceRequest.FuncionarioId && f.Ativo);
                    if (employee == null) {
                        ModelState.AddModelError(nameof(ServiceRequest.FuncionarioId), "Please choose an employee from the list.");
                    }
                    CopyRequester(serviceRequest, employee?.Nome, employee?.Email);
                    break;

                default:
                    serviceRequest.StudentId = null;
                    serviceRequest.FuncionarioId = null;
                    break;
            }
        }

        // The form has no name and email fields for a person chosen from a list
        private void CopyRequester(ServiceRequest serviceRequest, string? name, string? email) {
            serviceRequest.RequesterName = name ?? string.Empty;
            serviceRequest.RequesterEmail = email ?? string.Empty;
            ModelState.Remove(nameof(ServiceRequest.RequesterName));
            ModelState.Remove(nameof(ServiceRequest.RequesterEmail));
        }

        // The list the person is chosen from, depending on the role
        private async Task PopulatePeopleAsync(ServiceRequest serviceRequest) {
            if (serviceRequest.RequesterRole == RequesterRole.Student) {
                // The number tells apart students with similar names
                var students = await _context.Student
                    .OrderBy(s => s.Name)
                    .Select(s => new { s.StudentId, Text = s.Name + " (" + s.NumStudent + ")" })
                    .ToListAsync();
                ViewData["Students"] = new SelectList(students, "StudentId", "Text", serviceRequest.StudentId);
            } else if (serviceRequest.RequesterRole == RequesterRole.Employee) {
                var employees = await _context.Funcionario
                    .Where(f => f.Ativo)
                    .OrderBy(f => f.Nome)
                    .ToListAsync();
                ViewData["Employees"] = new SelectList(employees,
                    nameof(Funcionario.FuncionarioId), nameof(Funcionario.Nome), serviceRequest.FuncionarioId);
            }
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
        private async Task PopulateListsAsync(int? selectedTypeId = null, int? selectedStatusId = null, RequesterRole? requesterRole = null, int? currentTypeId = null) {
            // With a role, only the types for that role and the ones for anyone. The current type of a request
            // is always listed: without it, saving the edit would silently change the type
            var types = await _context.ServiceRequestTypes
                .Where(t => requesterRole == null || t.AllowedRole == RequesterRole.Anyone || t.AllowedRole == requesterRole
                    || t.ServiceRequestTypeId == currentTypeId)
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
