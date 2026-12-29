using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;
using UnivManagement.ViewModels;

namespace UnivManagement.Controllers
{
    public class DocentesController : Controller
    {
        private readonly UniversityDbContext _context;

        public DocentesController(UniversityDbContext context)
        {
            _context = context;
        }

        private IActionResult DocenteNotFound()
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            return View("NotFound");
        }

        // GET: Docentes
        public async Task<IActionResult> Index(string? searchString, int page = 1, int pageSize = 10)
        {
            ViewData["CurrentFilter"] = searchString;

            var query = _context.Docentes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                string termo = searchString.Trim().ToLower();

                query = query.Where(d =>
                    (d.Nome != null && d.Nome.ToLower().Contains(termo)) ||
                    d.NumDocente.ToString().Contains(termo));
            }

            query = query.OrderBy(d => d.NumDocente);

            var model = await QueryOptions<Docente>.CreateAsync(query, page, pageSize);
            return View(model);
        }

        // GET: Docentes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return DocenteNotFound();

            var docente = await _context.Docentes
                .Include(d => d.Departamento)
                .FirstOrDefaultAsync(m => m.DocenteId == id);

            if (docente == null) return DocenteNotFound();

            return View(docente);
        }

        // GET: Docentes/Create
        public IActionResult Create()
        {
            PopularDepartamentosDropDown();
            return View();
        }

        // POST: Docentes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DocenteId,NumDocente,Nome,Nif,Email,Telefone,Ativo,DataAdmissao,Morada,DepartamentoId")] Docente docente)
        {
            if (ModelState.IsValid)
            {
                _context.Add(docente);
                await _context.SaveChangesAsync();

                TempData["MensagemSucesso"] = "Docente criado com sucesso!";
                return RedirectToAction(nameof(Index));
            }

            PopularDepartamentosDropDown(docente.DepartamentoId);
            return View(docente);
        }

        // GET: Docentes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return DocenteNotFound();

            var docente = await _context.Docentes
                .Include(d => d.Departamento)
                .FirstOrDefaultAsync(m => m.DocenteId == id);

            if (docente == null) return DocenteNotFound();

            PopularDepartamentosDropDown(docente.DepartamentoId);
            return View(docente);
        }

        // POST: Docentes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DocenteId,NumDocente,Nome,Nif,Email,Telefone,Ativo,DataAdmissao,Morada,DepartamentoId")] Docente docente)
        {
            if (id != docente.DocenteId) return DocenteNotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(docente);
                    await _context.SaveChangesAsync();

                    TempData["MensagemSucesso"] = "Docente atualizado com sucesso!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DocenteExists(docente.DocenteId)) return DocenteNotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            PopularDepartamentosDropDown(docente.DepartamentoId);
            return View(docente);
        }

        // GET: Docentes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return DocenteNotFound();

            var docente = await _context.Docentes
                .Include(d => d.Departamento)
                .FirstOrDefaultAsync(m => m.DocenteId == id);

            if (docente == null) return DocenteNotFound();

            return View(docente);
        }

        // POST: Docentes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var docente = await _context.Docentes
                .Include(d => d.Departamento)
                .FirstOrDefaultAsync(d => d.DocenteId == id);

            if (docente == null)
            {
                return DocenteNotFound();
            }

            try
            {
                _context.Docentes.Remove(docente);
                await _context.SaveChangesAsync();

                TempData["MensagemSucesso"] = "Docente eliminado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Não é possível eliminar este docente porque existem registos associados.");
                return View("Delete", docente);
            }
        }

        private void PopularDepartamentosDropDown(int? departamentoSelecionado = null)
        {
            ViewData["DepartamentoId"] = new SelectList(_context.Departamentos, "DepartamentoId", "Nome", departamentoSelecionado);
        }

        private bool DocenteExists(int id)
        {
            return _context.Docentes.Any(e => e.DocenteId == id);
        }
    }
}