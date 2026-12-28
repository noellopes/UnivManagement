using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;

namespace UnivManagement.Controllers
{
    public class EstadoReservasController : Controller
    {
        private readonly UniversityDbContext _context;

        public EstadoReservasController(UniversityDbContext context)
        {
            _context = context;
        }
        private IActionResult EstadoNotFound(string? mensagem = null)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            ViewData["NotFoundMessage"] = mensagem ?? "O estado de reserva indicado não existe ou foi removido.";
            return View("NotFound");
        }

        // GET: EstadoReservas
        public async Task<IActionResult> Index()
        {
            var estados = await _context.EstadoReservas
                .OrderBy(e => e.Nome)
                .ToListAsync();

            return View(estados);
        }

        // GET: EstadoReservas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return EstadoNotFound("ID de estado de reserva inválido.");

            var estadoReserva = await _context.EstadoReservas
                .FirstOrDefaultAsync(m => m.EstadoReservaId == id); // ou m.Id

            if (estadoReserva == null)
                return EstadoNotFound();

            return View(estadoReserva);
        }

        // GET: EstadoReservas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: EstadoReservas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EstadoReservaId,Nome")] EstadoReserva estadoReserva)
        {
            if (ModelState.IsValid)
            {
                _context.Add(estadoReserva);
                await _context.SaveChangesAsync();

                TempData["MensagemSucesso"] = "Estado de reserva criado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            return View(estadoReserva);
        }

        // GET: EstadoReservas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return EstadoNotFound("ID de estado de reserva inválido.");

            var estadoReserva = await _context.EstadoReservas.FindAsync(id);
            if (estadoReserva == null)
                return EstadoNotFound();

            return View(estadoReserva);
        }

        // POST: EstadoReservas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EstadoReservaId,Nome")] EstadoReserva estadoReserva)
        {
            if (id != estadoReserva.EstadoReservaId)
            {
                return EstadoNotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(estadoReserva);
                    await _context.SaveChangesAsync();

                    TempData["MensagemSucesso"] = "Estado de reserva atualizado com sucesso!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EstadoReservaExists(estadoReserva.EstadoReservaId))
                    {
                        return EstadoNotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(estadoReserva);
        }

        // GET: EstadoReservas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return EstadoNotFound("ID de estado de reserva inválido.");

            var estadoReserva = await _context.EstadoReservas
                .FirstOrDefaultAsync(m => m.EstadoReservaId == id); // ou m.Id

            if (estadoReserva == null)
                return EstadoNotFound();

            return View(estadoReserva);
        }

        // POST: EstadoReservas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var estadoReserva = await _context.EstadoReservas.FindAsync(id);
            if (estadoReserva == null)
            {
                return EstadoNotFound();
            }

            try
            {
                _context.EstadoReservas.Remove(estadoReserva);
                await _context.SaveChangesAsync();

                TempData["MensagemSucesso"] = "Estado de reserva eliminado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Não é possível eliminar este estado de reserva porque existem reservas associadas.");
                return View("Delete", estadoReserva);
            }
        }

        private bool EstadoReservaExists(int id)
        {
            return _context.EstadoReservas.Any(e => e.EstadoReservaId == id);
        }
    }
}
