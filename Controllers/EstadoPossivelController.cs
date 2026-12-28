using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Models;
using UnivManagement.Data;
using UnivManagement.ViewModels;

public class EstadoPossivelController : Controller
{
    private readonly UniversityDbContext _context;

    public EstadoPossivelController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: EstadoPossivel
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null, string? successType = null)
    {
        ViewBag.SuccessMessage = successMessage;
        ViewBag.SuccessType = successType;

        var estados = _context.EstadoPossivel.OrderBy(e => e.Ordem);
        var queryOptions = await QueryOptions<EstadoPossivel>.CreateAsync(estados, page);

        return View(queryOptions);
    }

    // GET: EstadoPossivel/Details/5
    public async Task<IActionResult> Details(int? id, string? successMessage = null, string? successType = null)
    {
        if (id == null)
        {
            return NotFound();
        }

        var estadopossivel = await _context.EstadoPossivel
            .FirstOrDefaultAsync(m => m.EstadoPossivelId == id);
        if (estadopossivel == null)
        {
            return View("NotFound");
        }

        ViewBag.SuccessMessage = successMessage;
        ViewBag.SuccessType = successType;

        return View(estadopossivel);
    }

    // GET: EstadoPossivel/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: EstadoPossivel/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EstadoPossivelId,Ordem,NomeEstado,Descricao")] EstadoPossivel estadopossivel)
    {
        if (_context.EstadoPossivel.Any(e => e.NomeEstado == estadopossivel.NomeEstado))
        {
            ViewBag.Erro = "Já existe um estado com este nome.";
            return View(estadopossivel);
        }

        if (_context.EstadoPossivel.Any(e => e.Ordem == estadopossivel.Ordem))
        {
            ViewBag.Erro = "Já existe um estado com esta ordem.";
            return View(estadopossivel);
        }

        if (ModelState.IsValid)
        {
            _context.Add(estadopossivel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new
            {
                id = estadopossivel.EstadoPossivelId,
                successMessage = "Estado criado com sucesso.",
                successType = "success"
            });
        }
        return View(estadopossivel);
    }

    // GET: EstadoPossivel/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var estadopossivel = await _context.EstadoPossivel.FindAsync(id);
        if (estadopossivel == null)
        {
            return View("NotFound");
        }
        return View(estadopossivel);
    }

    // POST: EstadoPossivel/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("EstadoPossivelId,Ordem,NomeEstado,Descricao")] EstadoPossivel estadopossivel)
    {
        if (id != estadopossivel.EstadoPossivelId)
        {
            return NotFound();
        }

        if (_context.EstadoPossivel.Any(e => e.NomeEstado == estadopossivel.NomeEstado
                                          && e.EstadoPossivelId != estadopossivel.EstadoPossivelId))
        {
            ViewBag.Erro = "Já existe um estado com este nome.";
            return View(estadopossivel);
        }

        if (_context.EstadoPossivel.Any(e => e.Ordem == estadopossivel.Ordem
                                          && e.EstadoPossivelId != estadopossivel.EstadoPossivelId))
        {
            ViewBag.Erro = "Já existe um estado com esta ordem.";
            return View(estadopossivel);
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(estadopossivel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EstadoPossivelExists(estadopossivel.EstadoPossivelId))
                {
                    return View("NotFound");
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Details), new
            {
                id = estadopossivel.EstadoPossivelId,
                successMessage = "Estado atualizado com sucesso.",
                successType = "warning"
            });
        }
        return View(estadopossivel);
    }

    // GET: EstadoPossivel/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var estadopossivel = await _context.EstadoPossivel
            .FirstOrDefaultAsync(m => m.EstadoPossivelId == id);
        if (estadopossivel == null)
        {
            return RedirectToAction(nameof(Index), new
            {
                successMessage = "O estado já tinha sido eliminado por outro utilizador.",
                successType = "danger"
            });
        }

        return View(estadopossivel);
    }

    // POST: EstadoPossivel/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var estadopossivel = await _context.EstadoPossivel.FindAsync(id);
        if (estadopossivel != null)
        {
            _context.EstadoPossivel.Remove(estadopossivel);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index), new
        {
            successMessage = "Estado eliminado com sucesso.",
            successType = "danger"
        });
    }

    private bool EstadoPossivelExists(int id)
    {
        return _context.EstadoPossivel.Any(e => e.EstadoPossivelId == id);
    }
}