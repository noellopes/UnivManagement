using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;
using UnivManagement.ViewModels;

namespace UnivManagement.Controllers
{
    // Comments written about the requests
    public class ServiceRequestCommentsController : Controller
    {
        private readonly UniversityDbContext _context;

        public ServiceRequestCommentsController(UniversityDbContext context)
        {
            _context = context;
        }

        // GET: ServiceRequestComments or ServiceRequestComments?requestId=5 (only the comments of one request)
        public async Task<IActionResult> Index(int? requestId, int page = 1, string? successMessage = null)
        {
            if (successMessage != null)
            {
                ViewBag.SuccessMessage = successMessage;
            }

            var query = _context.ServiceRequestComments
                .Include(c => c.ServiceRequest)
                .AsQueryable();

            if (requestId != null)
            {
                var serviceRequest = await _context.ServiceRequests.FindAsync(requestId);
                if (serviceRequest == null)
                {
                    return View("~/Views/ServiceRequests/NotFound.cshtml");
                }

                ViewBag.Request = serviceRequest;
                query = query.Where(c => c.ServiceRequestId == requestId);
            }

            query = query
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.ServiceRequestCommentId);

            var model = await QueryOptions<ServiceRequestComment>.CreateAsync(query, page);

            return View(model);
        }

        // GET: ServiceRequestComments/Details/5
        public async Task<IActionResult> Details(int? id, string? successMessage = null)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviceRequestComment = await _context.ServiceRequestComments
                .Include(c => c.ServiceRequest)
                .FirstOrDefaultAsync(m => m.ServiceRequestCommentId == id);
            if (serviceRequestComment == null)
            {
                return View("NotFound");
            }

            if (successMessage != null)
            {
                ViewBag.SuccessMessage = successMessage;
            }

            return View(serviceRequestComment);
        }

        // GET: ServiceRequestComments/Create?requestId=5 (the request comes chosen when we come from it)
        public IActionResult Create(int? requestId)
        {
            ViewData["ServiceRequestId"] = new SelectList(_context.ServiceRequests, "ServiceRequestId", "Title", requestId);
            ViewBag.RequestId = requestId;
            return View();
        }

        // POST: ServiceRequestComments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ServiceRequestCommentId,ServiceRequestId,Author,Text")] ServiceRequestComment serviceRequestComment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(serviceRequestComment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Details),
                    new { id = serviceRequestComment.ServiceRequestCommentId, successMessage = "Comment created successfully." });
            }
            // if the form has errors, the list has to be filled again
            ViewData["ServiceRequestId"] = new SelectList(_context.ServiceRequests, "ServiceRequestId", "Title", serviceRequestComment.ServiceRequestId);
            return View(serviceRequestComment);
        }

        // GET: ServiceRequestComments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviceRequestComment = await _context.ServiceRequestComments.FindAsync(id);
            if (serviceRequestComment == null)
            {
                return View("NotFound");
            }

            ViewData["ServiceRequestId"] = new SelectList(_context.ServiceRequests, "ServiceRequestId", "Title", serviceRequestComment.ServiceRequestId);
            return View(serviceRequestComment);
        }

        // POST: ServiceRequestComments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("ServiceRequestCommentId,ServiceRequestId,Author,Text,CreatedAt")] ServiceRequestComment serviceRequestComment)
        {
            if (id != serviceRequestComment.ServiceRequestCommentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(serviceRequestComment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ServiceRequestCommentExists(serviceRequestComment.ServiceRequestCommentId))
                    {
                        return View("NotFound");
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Details),
                    new { id = serviceRequestComment.ServiceRequestCommentId, successMessage = "Comment updated successfully." });
            }
            ViewData["ServiceRequestId"] = new SelectList(_context.ServiceRequests, "ServiceRequestId", "Title", serviceRequestComment.ServiceRequestId);
            return View(serviceRequestComment);
        }

        // GET: ServiceRequestComments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviceRequestComment = await _context.ServiceRequestComments
                .Include(c => c.ServiceRequest)
                .FirstOrDefaultAsync(m => m.ServiceRequestCommentId == id);
            if (serviceRequestComment == null)
            {
                return RedirectToAction(nameof(Index),
                    new { successMessage = "The comment was already deleted by another user." });
            }

            return View(serviceRequestComment);
        }

        // POST: ServiceRequestComments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var serviceRequestComment = await _context.ServiceRequestComments.FindAsync(id);
            if (serviceRequestComment != null)
            {
                _context.ServiceRequestComments.Remove(serviceRequestComment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { successMessage = "Comment deleted successfully." });
        }

        private bool ServiceRequestCommentExists(int id)
        {
            return _context.ServiceRequestComments.Any(e => e.ServiceRequestCommentId == id);
        }
    }
}
