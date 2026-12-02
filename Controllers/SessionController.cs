using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;


namespace UnivManagement.Controllers
{
    public class SessionController : Controller
    {
        private readonly UniversityDbContext _context;

        public SessionController(UniversityDbContext context)
        {
            _context = context;
        }

        // GET: SESSIONS
        public async Task<IActionResult> Index()
        {
            var sessions = _context.ClassSession
                .Include(s => s.LessonType)
                .Include(s => s.Room)
                .Include(s => s.Group)
                .Include(s => s.Course)
                .Include(s => s.AcademicYear);

            return View(await sessions.ToListAsync());
        }

        // GET: SESSIONS/Details/5
        [HttpGet("Session/Details/{SessionId}")]
        public async Task<IActionResult> Details(int? SessionId)
        {
            if (SessionId == null || SessionId <= 0)
            {
                Response.StatusCode = 404;
                return View("NotFound");
            }

            var session = await _context.ClassSession
                .Include(s => s.LessonType)
                .Include(s => s.Room)
                .Include(s => s.Group)
                .Include(s => s.Course)
                .Include(s => s.AcademicYear)
                .FirstOrDefaultAsync(m => m.SessionId == SessionId);

            if (session == null)
            {
                Response.StatusCode = 404;
                return View("NotFound");
            }

            return View(session);
        }

        // GET: SESSIONS/Create
        public IActionResult Create()
        {
            PopularDropdowns();
            return View();
        }

        // POST: SESSIONS/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SessionId,DiaSemana,HoraInicio,HoraFim,LessonTypeId,Ativo,RoomId,GroupId,CourseId,AcademicYearId,Semestre")] Session session)
        {
            if (ModelState.IsValid)
            {
                _context.Add(session);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Sessão registada com sucesso!";
                return RedirectToAction(nameof(Details), new { SessionId = session.SessionId });
            }

            PopularDropdowns(session);
            return View(session);
        }

        // GET: SESSIONS/Edit/5
        [HttpGet("Session/Edit/{SessionId}")]
        public async Task<IActionResult> Edit(int? SessionId)
        {
            if (SessionId == null || SessionId <= 0)
            {
                Response.StatusCode = 404;
                return View("NotFound");
            }

            var session = await _context.ClassSession.FindAsync(SessionId);
            if (session == null)
            {
                Response.StatusCode = 404;
                return View("NotFound");
            }

            PopularDropdowns(session);
            return View(session);
        }

        // POST: SESSIONS/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int SessionId, [Bind("SessionId,DiaSemana,HoraInicio,HoraFim,LessonTypeId,Ativo,RoomId,GroupId,CourseId,AcademicYearId,Semestre")] Session session)
        {
            if (SessionId != session.SessionId)
            {
                Response.StatusCode = 404;
                return View("NotFound");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(session);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Sessão atualizada com sucesso!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SessionExists(session.SessionId))
                    {
                        Response.StatusCode = 404;
                        return View("NotFound");
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            PopularDropdowns(session);
            return View(session);
        }

        // GET: SESSIONS/Delete/5
        [HttpGet("Session/Delete/{SessionId}")]
        public async Task<IActionResult> Delete(int? SessionId)
        {
            if (SessionId == null || SessionId <= 0)
            {
                Response.StatusCode = 404;
                return View("NotFound");
            }

            var session = await _context.ClassSession
                .Include(s => s.LessonType)
                .Include(s => s.Room)
                .Include(s => s.Group)
                .Include(s => s.Course)
                .Include(s => s.AcademicYear)
                .FirstOrDefaultAsync(m => m.SessionId == SessionId);

            if (session == null)
            {
                Response.StatusCode = 404;
                return View("NotFound");
            }

            return View(session);
        }

        // POST: SESSIONS/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int SessionId)
        {
            var session = await _context.ClassSession.FindAsync(SessionId);
            if (session == null)
            {
                Response.StatusCode = 404;
                return View("NotFound");
            }

            _context.ClassSession.Remove(session);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Sessão eliminada com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        private bool SessionExists(int? sessionId)
        {
            return _context.ClassSession.Any(e => e.SessionId == sessionId);
        }

        private void PopularDropdowns(Session? session = null)
        {
            ViewData["LessonTypeId"] = new SelectList(_context.LessonType, "LessonTypeId", "Nome", session?.LessonTypeId);
            ViewData["RoomId"] = new SelectList(_context.Room, "RoomId", "Nome", session?.RoomId);
            ViewData["GroupId"] = new SelectList(_context.ClassGroup, "GroupId", "NomeTurma", session?.GroupId);
            ViewData["CourseId"] = new SelectList(_context.Course, "CourseId", "Nome", session?.CourseId);
            ViewData["AcademicYearId"] = new SelectList(_context.AcademicYear, "AcademicYearId", "Ano", session?.AcademicYearId);
        }
    }
}