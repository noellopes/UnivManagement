using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;

namespace UnivManagement.Controllers
{
    public class TecnicosController : Controller
    {
        private readonly UniversityDbContext _context;

        public TecnicosController(UniversityDbContext context)
        {
            _context = context;
        }

        // GET: Tecnicos
        public async Task<IActionResult> Index()
        {
            var tecnicos = _context.Tecnicos
                .Include(t => t.Departamento)
                .Include(t => t.Avaliacoes);
            return View(await tecnicos.ToListAsync());
        }

        // GET: Tecnicos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var tecnico = await _context.Tecnicos
                .Include(t => t.Departamento)
                .Include(t => t.Avaliacoes.OrderByDescending(a => a.DataAvaliacao))
                .FirstOrDefaultAsync(m => m.TecnicoId == id);

            if (tecnico == null) return View("NotFound");

            return View(tecnico);
        }

        // GET: Tecnicos/Create
        public IActionResult Create()
        {
            ViewData["DepartamentoId"] = new SelectList(_context.Departamentos, "DepartamentoId", "Nome");
            return View();
        }

        // POST: Tecnicos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TecnicoId,Nome,Email,Telefone,DepartamentoId")] Tecnico tecnico)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tecnico);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Técnico criado com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["DepartamentoId"] = new SelectList(_context.Departamentos, "DepartamentoId", "Nome", tecnico.DepartamentoId);
            return View(tecnico);
        }

        // GET: Tecnicos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var tecnico = await _context.Tecnicos.FindAsync(id);
            if (tecnico == null) return View("NotFound");

            ViewData["DepartamentoId"] = new SelectList(_context.Departamentos, "DepartamentoId", "Nome", tecnico.DepartamentoId);
            return View(tecnico);
        }

        // POST: Tecnicos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TecnicoId,Nome,Email,Telefone,DepartamentoId")] Tecnico tecnico)
        {
            if (id != tecnico.TecnicoId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tecnico);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Dados do técnico atualizados com sucesso.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Tecnicos.Any(e => e.TecnicoId == tecnico.TecnicoId))
                        return View("NotFound");
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["DepartamentoId"] = new SelectList(_context.Departamentos, "DepartamentoId", "Nome", tecnico.DepartamentoId);
            return View(tecnico);
        }

        // GET: Tecnicos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var tecnico = await _context.Tecnicos
                .Include(t => t.Departamento)
                .FirstOrDefaultAsync(m => m.TecnicoId == id);

            if (tecnico == null) return View("NotFound");

            return View(tecnico);
        }

        // POST: Tecnicos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tecnico = await _context.Tecnicos.FindAsync(id);
            if (tecnico != null)
            {
                _context.Tecnicos.Remove(tecnico);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Técnico eliminado com sucesso.";
            }
            return RedirectToAction(nameof(Index));
        }

        // ============================================================
        // AÇÕES DO DIAGRAMA DE CLASSES DO TÉCNICO DE BOLSAS
        // ============================================================

        // GET: Tecnicos/ConsultarCandidaturas/5
        public async Task<IActionResult> ConsultarCandidaturas(int? id)
        {
            if (id == null) return NotFound();

            var tecnico = await _context.Tecnicos
                .Include(t => t.Departamento)
                .Include(t => t.Avaliacoes)
                .FirstOrDefaultAsync(t => t.TecnicoId == id);

            if (tecnico == null) return View("NotFound");

            var candidaturasAvaliadas = tecnico.ConsultarCandidaturas();
            ViewBag.TecnicoNome = tecnico.Nome;
            ViewBag.TecnicoId = tecnico.TecnicoId;

            return View("~/Views/AvaliacaoBolsas/Index.cshtml", candidaturasAvaliadas);
        }

        // POST: Tecnicos/AvaliarCandidatura
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AvaliarCandidatura(
            int tecnicoId,
            int candidaturaBolsaId,
            string resultado,
            string parecer,
            string? observacoes)
        {
            var tecnico = await _context.Tecnicos
                .Include(t => t.Avaliacoes)
                .FirstOrDefaultAsync(t => t.TecnicoId == tecnicoId);

            if (tecnico == null) return View("NotFound");

            try
            {
                var avaliacao = tecnico.AvaliarCandidatura(candidaturaBolsaId, resultado, parecer, observacoes);
                _context.AvaliacaoBolsas.Add(avaliacao);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Parecer técnico registado com sucesso para a candidatura #{candidaturaBolsaId} ({resultado}).";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id = tecnicoId });
        }

        // POST: Tecnicos/ValidarDocumento
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ValidarDocumento(
            int tecnicoId,
            int documentoId,
            bool valido,
            string? motivoRejeicao)
        {
            var tecnico = await _context.Tecnicos.FindAsync(tecnicoId);
            if (tecnico == null) return View("NotFound");

            try
            {
                tecnico.ValidarDocumento(documentoId, valido, motivoRejeicao);
                TempData["SuccessMessage"] = valido
                    ? $"Documento #{documentoId} validado com sucesso."
                    : $"Documento #{documentoId} marcado como inválido (Motivo: {motivoRejeicao}).";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id = tecnicoId });
        }

        // POST: Tecnicos/AlterarEstadoCandidatura
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AlterarEstadoCandidatura(
            int tecnicoId,
            int candidaturaBolsaId,
            string novoEstado)
        {
            var tecnico = await _context.Tecnicos
                .Include(t => t.Avaliacoes)
                .FirstOrDefaultAsync(t => t.TecnicoId == tecnicoId);

            if (tecnico == null) return View("NotFound");

            try
            {
                tecnico.AlterarEstadoCandidatura(candidaturaBolsaId, novoEstado);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Estado da candidatura #{candidaturaBolsaId} alterado para '{novoEstado}'.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id = tecnicoId });
        }
    }
}