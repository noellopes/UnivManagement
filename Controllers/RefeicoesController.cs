using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;

namespace UnivManagement.Controllers
{
    public class RefeicoesController : Controller
    {
        private readonly UniversityDbContext _context;

        public RefeicoesController(UniversityDbContext context)
        {
            _context = context;
        }

        // GET: Refeicoes
        public async Task<IActionResult> Index(string? successMessage = null)
        {
            if (successMessage != null)
            {
                ViewBag.SuccessMessage = successMessage;
            }

            var refeicoes = _context.Refeicoes.Include(r => r.TipoRefeicao);
            return View(await refeicoes.ToListAsync());
        }

        // GET: Refeicoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var refeicao = await _context.Refeicoes
                .Include(r => r.TipoRefeicao)
                .FirstOrDefaultAsync(m => m.RefeicaoId == id);
            if (refeicao == null) return View("NotFound");

            return View(refeicao);
        }

        // GET: Refeicoes/Create
        public IActionResult Create()
        {
            ViewData["TipoRefeicaoId"] = new SelectList(_context.TiposRefeicao, "TipoRefeicaoId", "Nome");
            return View();
        }

        // POST: Refeicoes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RefeicaoId,Nome,Preco,TipoRefeicaoId")] Refeicao refeicao)
        {
            if (ModelState.IsValid)
            {
                _context.Add(refeicao);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index),
                    new { successMessage = "Refeição criada com sucesso." });
            }
            ViewData["TipoRefeicaoId"] = new SelectList(_context.TiposRefeicao, "TipoRefeicaoId", "Nome", refeicao.TipoRefeicaoId);
            return View(refeicao);
        }

        // GET: Refeicoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var refeicao = await _context.Refeicoes.FindAsync(id);
            if (refeicao == null) return View("NotFound");

            ViewData["TipoRefeicaoId"] = new SelectList(_context.TiposRefeicao, "TipoRefeicaoId", "Nome", refeicao.TipoRefeicaoId);
            return View(refeicao);
        }

        // POST: Refeicoes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RefeicaoId,Nome,Preco,TipoRefeicaoId")] Refeicao refeicao)
        {
            if (id != refeicao.RefeicaoId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(refeicao);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RefeicaoExists(refeicao.RefeicaoId)) return View("NotFound");
                    else throw;
                }
                return RedirectToAction(nameof(Index),
                    new { successMessage = "Refeição alterada com sucesso." });
            }
            ViewData["TipoRefeicaoId"] = new SelectList(_context.TiposRefeicao, "TipoRefeicaoId", "Nome", refeicao.TipoRefeicaoId);
            return View(refeicao);
        }

        // GET: Refeicoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var refeicao = await _context.Refeicoes
                .Include(r => r.TipoRefeicao)
                .FirstOrDefaultAsync(m => m.RefeicaoId == id);

            // Caso o registo já tenha sido eliminado
            if (refeicao == null)
            {
                return RedirectToAction(nameof(Index),
                    new { successMessage = "Aviso: A refeição já tinha sido eliminada por outro utilizador." });
            }

            return View(refeicao);
        }

        // POST: Refeicoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var refeicao = await _context.Refeicoes.FindAsync(id);

            // Caso o registo já tenha sido eliminado
            if (refeicao == null)
            {
                return RedirectToAction(nameof(Index),
                    new { successMessage = "Aviso: A refeição já tinha sido eliminada por outro utilizador." });
            }

            _context.Refeicoes.Remove(refeicao);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index),
                new { successMessage = "Refeição eliminada com sucesso." });
        }

        private bool RefeicaoExists(int id)
        {
            return _context.Refeicoes.Any(e => e.RefeicaoId == id);
        }
    }
}