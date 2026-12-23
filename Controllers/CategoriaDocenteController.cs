
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;
using UnivManagement.ViewModels;


[Authorize(Roles = "AdminCantina")]
public class CategoriaDocenteController : Controller
{
    private readonly UniversityDbContext _context;

    public CategoriaDocenteController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: CATEGORIADOCENTES
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null, string? nomePesquisa = "")    
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        var categoriasDocente = _context.CategoriaDocente.AsQueryable();

        if (!string.IsNullOrEmpty(nomePesquisa))
        {
            categoriasDocente = categoriasDocente.Where(c => c.Nome.Contains(nomePesquisa));
        }

        ViewBag.nomePesquisa = nomePesquisa;

        var queryOptions = await QueryOptions<CategoriaDocente>.CreateAsync(categoriasDocente, page);

        return View(queryOptions);
    }

    // GET: CATEGORIADOCENTES/Details/5
    [HttpGet("CategoriaDocente/Details/{categoriadocenteid}")]
    public async Task<IActionResult> Details(int? categoriadocenteid, string? successMessage = null)
    {
        if (categoriadocenteid == null)
        {
            return NotFound();
        }

        var categoriadocente = await _context.CategoriaDocente
            .FirstOrDefaultAsync(m => m.CategoriaDocenteId == categoriadocenteid);
        if (categoriadocente == null)
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        return View(categoriadocente);
    }

    // GET: CATEGORIADOCENTES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CATEGORIADOCENTES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CategoriaDocenteId,Nome,Ativo,DataCriacao")] CategoriaDocente categoriadocente)
    {
        if (ModelState.IsValid)
        {
            _context.Add(categoriadocente);
            await _context.SaveChangesAsync();
            return RedirectToAction(
                nameof(Details), 
                new { id = categoriadocente.CategoriaDocenteId, successMessage = "Fução docente criado com sucesso." });
        }
        return View(categoriadocente);
    }

    // GET: CATEGORIADOCENTES/Edit/5
    [HttpGet("CategoriaDocente/Edit/{categoriadocenteid}")]
    public async Task<IActionResult> Edit(int? categoriadocenteid)
    {
        if (categoriadocenteid == null)
        {
            return View("NotFound");
        }

        var categoriadocente = await _context.CategoriaDocente.FindAsync(categoriadocenteid);
        if (categoriadocente == null)
        {
            return NotFound();
        }
        return View(categoriadocente);
    }

    // POST: CATEGORIADOCENTES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? categoriadocenteid, [Bind("CategoriaDocenteId,Nome,Ativo,DataCriacao")] CategoriaDocente categoriadocente)
    {
        if (categoriadocenteid != categoriadocente.CategoriaDocenteId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(categoriadocente);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoriaDocenteExists(categoriadocente.CategoriaDocenteId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(
                nameof(Details),
                new { id = categoriadocente.CategoriaDocenteId, successMessage = "Informações da Categoria docente atualizadas com sucesso." });
        }
        return View(categoriadocente);
    }

    // GET: CATEGORIADOCENTES/Delete/5
    [HttpGet("CategoriaDocente/Delete/{categoriadocenteid}")]
    public async Task<IActionResult> Delete(int? categoriadocenteid)
    {
        if (categoriadocenteid == null)
        {
            return NotFound();
        }

        var categoriadocente = await _context.CategoriaDocente
            .FirstOrDefaultAsync(m => m.CategoriaDocenteId == categoriadocenteid);
        if (categoriadocente == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Sucesso: A categoria docente já foi eliminada por outro utilizador." });
        }

        return View(categoriadocente);
    }

    // POST: CATEGORIADOCENTES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? categoriadocenteid )
    {
        var categoriadocente = await _context.CategoriaDocente.FindAsync(categoriadocenteid);
        if (categoriadocente != null)
        {
            _context.CategoriaDocente.Remove(categoriadocente);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index), new { successMessage = "Categoria docente eliminada com sucesso." });
    }

    private bool CategoriaDocenteExists(int? categoriadocenteid)
    {
        return _context.CategoriaDocente.Any(e => e.CategoriaDocenteId == categoriadocenteid);
    }
}
