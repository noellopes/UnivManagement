using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;

namespace UnivManagement.Controllers
{
    public class EmprestimosController : Controller
    {
        private readonly UniversityDbContext _context;

        public EmprestimosController(UniversityDbContext context)
        {
            _context = context;
        }

        // GET: Emprestimos
        public async Task<IActionResult> Index(string? estado = null, int? obraId = null)
        {
            var query = _context.Emprestimo
                .Include(e => e.Student)
                .Include(e => e.Exemplar)
                    .ThenInclude(ex => ex!.Obra)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(estado) && estado != "Todos")
            {
                query = query.Where(e => e.estado == estado);
            }

            if (obraId.HasValue)
            {
                query = query.Where(e => e.Exemplar != null && e.Exemplar.ObraId == obraId.Value);
            }

            ViewBag.EstadoAtual = estado ?? "Todos";
            ViewBag.ObraSelecionada = obraId;
            ViewBag.Obras = new SelectList(_context.Obras.OrderBy(o => o.Titulo), "ObraId", "Titulo", obraId);

            var emprestimos = await query
                .OrderByDescending(e => e.estado == "Ativo")
                .ThenByDescending(e => e.dataEmprestimo)
                .ToListAsync();

            return View(emprestimos);
        }

        // GET: Emprestimos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var emprestimo = await _context.Emprestimo
                .Include(e => e.Student)
                .Include(e => e.Exemplar)
                    .ThenInclude(ex => ex!.Obra)
                .FirstOrDefaultAsync(m => m.EmprestimoId == id);

            if (emprestimo == null) return NotFound();

            return View(emprestimo);
        }

        // GET: Emprestimos/Create
        public IActionResult Create(int? obraId = null)
        {
            CarregarDadosFormulario(obraId: obraId);

            return View(new Emprestimo
            {
                dataEmprestimo = DateTime.Today,
                dataDevolucao = DateTime.Today.AddDays(7),
                estado = "Ativo"
            });
        }

        // POST: Emprestimos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmprestimoId,dataEmprestimo,dataDevolucao,ExemplarId,StudentId")] Emprestimo emprestimo)
        {
            emprestimo.estado = "Ativo";
            ModelState.Remove(nameof(emprestimo.estado));

            var exemplar = await _context.Exemplares
                .Include(e => e.Obra)
                .FirstOrDefaultAsync(e => e.ExemplarId == emprestimo.ExemplarId);

            if (exemplar == null)
            {
                ModelState.AddModelError(nameof(emprestimo.ExemplarId), "Selecione um exemplar válido.");
            }
            else if (exemplar.Estado != "Disponível")
            {
                ModelState.AddModelError(nameof(emprestimo.ExemplarId),
                    $"O exemplar '{exemplar.Codigo}' não está disponível (estado atual: {exemplar.Estado}).");
            }

            if (emprestimo.dataDevolucao < emprestimo.dataEmprestimo)
            {
                ModelState.AddModelError(nameof(emprestimo.dataDevolucao),
                    "A data de devolução não pode ser anterior à data de empréstimo.");
            }

            if (ModelState.IsValid && exemplar != null)
            {
                emprestimo.estado = "Ativo";
                exemplar.Estado = "Emprestado";

                _context.Add(emprestimo);
                await _context.SaveChangesAsync();

                TempData["MensagemSucesso"] = $"Empréstimo registado ({exemplar.Obra?.Titulo} — {exemplar.Codigo}) com estado Ativo.";
                return RedirectToAction(nameof(Index));
            }

            CarregarDadosFormulario(emprestimo.ExemplarId, emprestimo.StudentId, exemplar?.ObraId);
            return View(emprestimo);
        }

        // GET: Emprestimos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var emprestimo = await _context.Emprestimo
                .Include(e => e.Exemplar)
                .FirstOrDefaultAsync(e => e.EmprestimoId == id);

            if (emprestimo == null) return NotFound();

            CarregarDadosFormulario(emprestimo.ExemplarId, emprestimo.StudentId, emprestimo.Exemplar?.ObraId);
            return View(emprestimo);
        }

        // POST: Emprestimos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EmprestimoId,dataEmprestimo,dataDevolucao,ExemplarId,StudentId")] Emprestimo emprestimo)
        {
            if (id != emprestimo.EmprestimoId) return NotFound();

            var existente = await _context.Emprestimo
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.EmprestimoId == id);

            if (existente == null) return NotFound();

            // Mantém o estado automático (não deixa forçar manualmente no formulário)
            emprestimo.estado = existente.estado;
            ModelState.Remove(nameof(emprestimo.estado));

            if (emprestimo.dataDevolucao < emprestimo.dataEmprestimo)
            {
                ModelState.AddModelError(nameof(emprestimo.dataDevolucao),
                    "A data de devolução não pode ser anterior à data de empréstimo.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(emprestimo);

                    if (existente.ExemplarId != emprestimo.ExemplarId)
                    {
                        var exAntigo = await _context.Exemplares.FindAsync(existente.ExemplarId);
                        if (exAntigo != null) exAntigo.Estado = "Disponível";

                        var exNovo = await _context.Exemplares.FindAsync(emprestimo.ExemplarId);
                        if (exNovo != null) exNovo.Estado = emprestimo.estado == "Ativo" ? "Emprestado" : "Disponível";
                    }

                    await _context.SaveChangesAsync();
                    TempData["MensagemSucesso"] = "Empréstimo atualizado.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmprestimoExists(emprestimo.EmprestimoId)) return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            CarregarDadosFormulario(emprestimo.ExemplarId, emprestimo.StudentId);
            return View(emprestimo);
        }

        // GET: Emprestimos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var emprestimo = await _context.Emprestimo
                .Include(e => e.Student)
                .Include(e => e.Exemplar)
                    .ThenInclude(ex => ex!.Obra)
                .FirstOrDefaultAsync(m => m.EmprestimoId == id);

            if (emprestimo == null) return NotFound();

            return View(emprestimo);
        }

        // POST: Emprestimos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var emprestimo = await _context.Emprestimo
                .Include(e => e.Exemplar)
                .FirstOrDefaultAsync(e => e.EmprestimoId == id);

            if (emprestimo != null)
            {
                if (emprestimo.estado == "Ativo" && emprestimo.Exemplar != null)
                {
                    emprestimo.Exemplar.Estado = "Disponível";
                }

                _context.Emprestimo.Remove(emprestimo);
                await _context.SaveChangesAsync();
                TempData["MensagemSucesso"] = "Empréstimo eliminado.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Emprestimos/ReturnBook/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnBook(int id)
        {
            var emprestimo = await _context.Emprestimo
                .Include(e => e.Exemplar)
                .FirstOrDefaultAsync(e => e.EmprestimoId == id);

            if (emprestimo == null) return NotFound();

            if (emprestimo.estado != "Devolvido")
            {
                emprestimo.estado = "Devolvido";
                emprestimo.dataDevolucao = DateTime.Today;

                if (emprestimo.Exemplar != null)
                {
                    emprestimo.Exemplar.Estado = "Disponível";
                }

                await _context.SaveChangesAsync();
                TempData["MensagemSucesso"] = "Livro devolvido! Estado atualizado automaticamente para Devolvido.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool EmprestimoExists(int id)
        {
            return _context.Emprestimo.Any(e => e.EmprestimoId == id);
        }

        private void CarregarDadosFormulario(int? exemplarId = null, int? studentId = null, int? obraId = null)
        {
            var queryExemplares = _context.Exemplares
                .Include(e => e.Obra)
                .Where(e => e.Estado == "Disponível" || (exemplarId.HasValue && e.ExemplarId == exemplarId.Value));

            if (obraId.HasValue)
            {
                queryExemplares = queryExemplares.Where(e => e.ObraId == obraId.Value || (exemplarId.HasValue && e.ExemplarId == exemplarId.Value));
            }

            var exemplares = queryExemplares
                .OrderBy(e => e.Obra!.Titulo)
                .ThenBy(e => e.Codigo)
                .Select(e => new
                {
                    e.ExemplarId,
                    Texto = e.Obra != null ? $"{e.Obra.Titulo} — {e.Codigo}" : e.Codigo
                })
                .ToList();

            var estudantes = _context.Student
                .OrderBy(s => s.Name)
                .Select(s => new
                {
                    s.StudentId,
                    Texto = $"{s.NumStudent} — {s.Name}"
                })
                .ToList();

            ViewBag.Obras = new SelectList(_context.Obras.OrderBy(o => o.Titulo), "ObraId", "Titulo", obraId);
            ViewBag.ExemplarId = new SelectList(exemplares, "ExemplarId", "Texto", exemplarId);
            ViewBag.StudentId = new SelectList(estudantes, "StudentId", "Texto", studentId);
        }
    }
}