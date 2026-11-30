
using Microsoft.AspNetCore.Mvc;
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
    // GET: RESERVASALAS
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        var reservas = _context.Reserva
            .OrderBy(r => r.ReservaSalaId);

        var queryOptions = await QueryOptions<ReservaSala>
            .CreateAsync(reservas, page);

        return View(queryOptions);
    }

    // GET: RESERVASALAS/Details/5
    [HttpGet("ReservaSala/Details/{ReservaSalaId}")]
    public async Task<IActionResult> Details(
        int? reservasalaid,
        string? successMessage = null)
    {
        if (reservasalaid == null)
        {
            return NotFound();
        }

        var reservasala = await _context.Reserva
            .FirstOrDefaultAsync(m => m.ReservaSalaId == reservasalaid);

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
        return View();
    }

    // POST: RESERVASALAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("ReservaSalaId,Responsavel,Motivo,DataInicio,DataFim,SalaFk")]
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

        if (ModelState.IsValid)
        {
            _context.Add(reservasala);
            await _context.SaveChangesAsync();

            return RedirectToAction(
                nameof(Details),
                new
                {
                    ReservaSalaId = reservasala.ReservaSalaId,
                    successMessage = "Reserva de sala criada com sucesso!"
                });
        }

        return View(reservasala);
    }

    // GET: RESERVASALAS/Edit/5
    [HttpGet("ReservaSala/Edit/{ReservaSalaId}")]
    public async Task<IActionResult> Edit(int? reservasalaid)
    {
        if (reservasalaid == null)
        {
            return NotFound();
        }

        var reservasala = await _context.Reserva.FindAsync(reservasalaid);

        if (reservasala == null)
        {
            return NotFound();
        }

        return View(reservasala);
    }

    // POST: RESERVASALAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? reservasalaid,
        [Bind("ReservaSalaId,Responsavel,Motivo,DataInicio,DataFim,Estado,SalaFk")]
        ReservaSala reservasala)
    {
        if (reservasalaid != reservasala.ReservaSalaId)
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
                    ReservaSalaId = reservasala.ReservaSalaId,
                    successMessage = "Reserva de sala atualizada com sucesso!"
                });
        }

        return View(reservasala);
    }

    // GET: RESERVASALAS/Delete/5
    [HttpGet("ReservaSala/Delete/{ReservaSalaId}")]
    public async Task<IActionResult> Delete(int? reservasalaid)
    {
        if (reservasalaid == null)
        {
            return NotFound();
        }

        var reservasala = await _context.Reserva
            .FirstOrDefaultAsync(m => m.ReservaSalaId == reservasalaid);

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
    public async Task<IActionResult> DeleteConfirmed(int? reservasalaid)
    {
        var reservasala = await _context.Reserva.FindAsync(reservasalaid);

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

    private bool ReservaSalaExists(int? reservasalaid)
    {
        return _context.Reserva.Any(e => e.ReservaSalaId == reservasalaid);
    }
}
