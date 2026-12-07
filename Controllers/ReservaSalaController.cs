using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Models;
using UnivManagement.Data;
using UnivManagement.ViewModels;

public class ReservaSalaController : Controller
{
    private readonly UniversityDbContext _context;

    public ReservaSalaController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: RESERVASALAS
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        var reservas = _context.Reserva
            .Include(r => r.Student)
            .OrderBy(r => r.ReservaSalaId);

        var queryOptions = await QueryOptions<ReservaSala>
            .CreateAsync(reservas, page);

        return View(queryOptions);
    }

    // GET: RESERVASALAS/Details/5
    public async Task<IActionResult> Details(
        int? id,
        string? successMessage = null)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reservasala = await _context.Reserva
            .Include(r => r.Student)
            .FirstOrDefaultAsync(m => m.ReservaSalaId == id);

        if (reservasala == null)
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        return View(reservasala);
    }

    // GET: RESERVASALAS/Create
    public IActionResult Create()
    {
        ViewBag.StudentId = new SelectList(
            _context.Student, "StudentId", "Name");

        return View();
    }

    // POST: RESERVASALAS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("ReservaSalaId,Motivo,DataInicio,DataFim,SalaFk,StudentId")]
        ReservaSala reservasala)
    {
        // Validar se a data de início é anterior à data atual
        if (reservasala.DataInicio < DateTime.Now)
        {
            ModelState.AddModelError(
                nameof(ReservaSala.DataInicio),
                "A data de início não pode ser anterior à data e hora atuais.");
        }

        // Validar se a data de fim é posterior à data de início
        if (reservasala.DataFim <= reservasala.DataInicio)
        {
            ModelState.AddModelError(
                nameof(ReservaSala.DataFim),
                "A data de fim deve ser posterior à data de início.");
        }

        // Validar a duração máxima da reserva
        if (reservasala.DataFim - reservasala.DataInicio > TimeSpan.FromDays(2))
        {
            ModelState.AddModelError(
                nameof(ReservaSala.DataFim),
                "A duração da reserva não pode exceder dois dias.");
        }

        // Validar se o aluno existe
        if (!await _context.Student.AnyAsync(
            s => s.StudentId == reservasala.StudentId))
        {
            ModelState.AddModelError(
                nameof(ReservaSala.StudentId),
                "Selecione um responsável válido.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(reservasala);
            await _context.SaveChangesAsync();

            return RedirectToAction(
                nameof(Details),
                new
                {
                    id = reservasala.ReservaSalaId,
                    successMessage = "Reserva de sala criada com sucesso!"
                });
        }

        ViewBag.StudentId = new SelectList(
            _context.Student, "StudentId", "Name", reservasala.StudentId);

        return View(reservasala);
    }

    // GET: RESERVASALAS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reservasala = await _context.Reserva.FindAsync(id);

        if (reservasala == null)
        {
            return NotFound();
        }

        ViewBag.StudentId = new SelectList(
            _context.Student, "StudentId", "Name", reservasala.StudentId);

        return View(reservasala);
    }

    // POST: RESERVASALAS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("ReservaSalaId,Motivo,DataInicio,DataFim,Estado,SalaFk,StudentId")]
        ReservaSala reservasala)
    {
        if (id != reservasala.ReservaSalaId)
        {
            return NotFound();
        }

        // Validar se a data de início é anterior à data atual
        if (reservasala.DataInicio < DateTime.Now)
        {
            ModelState.AddModelError(
                nameof(ReservaSala.DataInicio),
                "A data de início não pode ser anterior à data e hora atuais.");
        }

        // Validar se a data de fim é posterior à data de início
        if (reservasala.DataFim <= reservasala.DataInicio)
        {
            ModelState.AddModelError(
                nameof(ReservaSala.DataFim),
                "A data de fim deve ser posterior à data de início.");
        }

        // Validar a duração máxima da reserva
        if (reservasala.DataFim - reservasala.DataInicio > TimeSpan.FromDays(2))
        {
            ModelState.AddModelError(
                nameof(ReservaSala.DataFim),
                "A duração da reserva não pode exceder dois dias.");
        }

        // Validar se o aluno existe
        if (!await _context.Student.AnyAsync(
            s => s.StudentId == reservasala.StudentId))
        {
            ModelState.AddModelError(
                nameof(ReservaSala.StudentId),
                "Selecione um responsável válido.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(reservasala);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReservaSalaExists(reservasala.ReservaSalaId))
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
                new
                {
                    id = reservasala.ReservaSalaId,
                    successMessage = "Reserva de sala atualizada com sucesso!"
                });
        }

        ViewBag.StudentId = new SelectList(
            _context.Student, "StudentId", "Name", reservasala.StudentId);

        return View(reservasala);
    }

    // GET: RESERVASALAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reservasala = await _context.Reserva
            .Include(r => r.Student)
            .FirstOrDefaultAsync(m => m.ReservaSalaId == id);

        if (reservasala == null)
        {
            return RedirectToAction(nameof(Index),
                new
                {
                    successMessage = "Sucesso: A reserva de sala já foi eliminada por outro utilizador."
                });
        }

        return View(reservasala);
    }

    // POST: RESERVASALAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var reservasala = await _context.Reserva.FindAsync(id);

        if (reservasala != null)
        {
            _context.Reserva.Remove(reservasala);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index),
            new
            {
                successMessage = "Reserva de sala eliminada com sucesso!"
            });
    }

    private bool ReservaSalaExists(int? id)
    {
        return _context.Reserva.Any(e => e.ReservaSalaId == id);
    }
}