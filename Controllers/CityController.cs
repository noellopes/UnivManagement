using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Models.AcademicManagement;
using UnivManagement.Data;

public class CityController : Controller
{
    private readonly UniversityDbContext _context;

    public CityController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: CITYS
    public async Task<IActionResult> Index(string? successMessage = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        return View(await _context.City
            .Include(c => c.Country)
            .ToListAsync());
    }

    // GET: CITYS/Details/5
    public async Task<IActionResult> Details(int? id, string? successMessage = null)
    {
        if (id == null)
        {
            return NotFound();
        }

        var city = await _context.City
            .Include(c => c.Country)
            .FirstOrDefaultAsync(m => m.CityId == id);

        if (city == null)
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        return View(city);
    }

    // GET: CITYS/Create
    public IActionResult Create()
    {
        ViewBag.CountryId = new SelectList(_context.Country, "CountryId", "Name");
        return View();
    }

    // POST: CITYS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CityId,Name,CountryId,Country")] City city)
    {
        /* ---------- cidade única por país ---------- */
        if (await _context.City.AnyAsync(c =>
                c.Name == city.Name && c.CountryId == city.CountryId))
            ModelState.AddModelError(nameof(City.Name),
                "Já existe uma cidade com este Nome neste país.");

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(city);
                await _context.SaveChangesAsync();
                return RedirectToAction(
                    nameof(Details),
                    new { id = city.CityId, successMessage = "Cidade criada com sucesso." }
                );
            }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                ModelState.AddModelError("",
                    "Não foi possível guardar: já existe uma cidade com este Nome neste país.");
            }
        }

        ViewBag.CountryId = new SelectList(_context.Country, "CountryId", "Name", city.CountryId);
        return View(city);
    }

    // GET: CITYS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var city = await _context.City.FindAsync(id);
        if (city == null)
        {
            return View("NotFound");
        }

        ViewBag.CountryId = new SelectList(_context.Country, "CountryId", "Name", city.CountryId);
        return View(city);
    }

    // POST: CITYS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("CityId,Name,CountryId,Country")] City city)
    {
        if (id != city.CityId)
        {
            return NotFound();
        }

        /* ---------- Único ---------- */
        if (await _context.City.AnyAsync(c =>
                c.Name == city.Name && c.CountryId == city.CountryId && c.CityId != city.CityId))
            ModelState.AddModelError(nameof(City.Name),
                "Já existe outra cidade com este Nome neste país.");

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(city);
                await _context.SaveChangesAsync();

                return RedirectToAction(
                    nameof(Details),
                    new { id = city.CityId, successMessage = "Dados da cidade atualizados com sucesso." }
                );
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CityExists(city.CityId))
                {
                    return View("NotFound");
                }
                throw;
            }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                ModelState.AddModelError("",
                    "Não foi possível guardar: já existe uma cidade com este Nome neste país.");
            }
        }

        ViewBag.CountryId = new SelectList(_context.Country, "CountryId", "Name", city.CountryId);
        return View(city);
    }

    // GET: CITYS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var city = await _context.City
            .Include(c => c.Country)
            .FirstOrDefaultAsync(m => m.CityId == id);

        //casoregisto já tiver sido eliminado noutra janela
        if (city == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Aviso: A Cidade já tinha sido eliminada por outro utilizador." });
        }


        return View(city);
    }

    // POST: CITYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var city = await _context.City.FindAsync(id);

        if (city == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Aviso: A Cidade já não existe." });
        }

        try
        {
            _context.City.Remove(city);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            //cidade está a ser usada por alunos
            return RedirectToAction(nameof(Index),
                new { successMessage = "Não é possível eliminar esta Cidade porque está a ser usada por alunos." });
        }

        return RedirectToAction(nameof(Index),
            new { successMessage = "Cidade eliminada com sucesso." });
    }

    private bool CityExists(int? id)
    {
        return _context.City.Any(e => e.CityId == id);
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
    {
        return ex.InnerException is Microsoft.Data.SqlClient.SqlException sql
            && (sql.Number == 2601 || sql.Number == 2627);
    }
}