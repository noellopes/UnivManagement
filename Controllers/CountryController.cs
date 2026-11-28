using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Models.AcademicManagement;
using UnivManagement.Data;

public class CountryController : Controller
{
    private readonly UniversityDbContext _context;

    public CountryController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: COUNTRYS
    public async Task<IActionResult> Index(string? successMessage = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        return View(await _context.Country.ToListAsync());
    }

    // GET: COUNTRYS/Details/5
    public async Task<IActionResult> Details(int? id, string? successMessage = null)
    {
        if (id == null)
        {
            return NotFound();
        }

        var country = await _context.Country
            .FirstOrDefaultAsync(m => m.CountryId == id);

        if (country == null)
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        return View(country);
    }

    // GET: COUNTRYS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: COUNTRYS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CountryId,Name,IsoCode,Cities")] Country country)
    {
        /* ---------- Verificação de unicidade ---------- */
        if (await _context.Country.AnyAsync(c => c.Name == country.Name))
            ModelState.AddModelError(nameof(Country.Name), "Já existe um país com este Nome.");

        if (await _context.Country.AnyAsync(c => c.IsoCode == country.IsoCode))
            ModelState.AddModelError(nameof(Country.IsoCode), "Já existe um país com este Código ISO.");

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(country);
                await _context.SaveChangesAsync();
                return RedirectToAction(
                    nameof(Details),
                    new { id = country.CountryId, successMessage = "País criado com sucesso." }
                );
            }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                ModelState.AddModelError("",
                    "Não foi possível guardar: já existe um registo com este Nome ou Código ISO.");
            }
        }
        return View(country);
    }

    // GET: COUNTRYS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var country = await _context.Country.FindAsync(id);
        if (country == null)
        {
            return View("NotFound");
        }
        return View(country);
    }

    // POST: COUNTRYS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("CountryId,Name,IsoCode,Cities")] Country country)
    {
        if (id != country.CountryId)
        {
            return NotFound();
        }

        /* ---------- Verificação de unicidade (excluindo o próprio) ---------- */
        if (await _context.Country.AnyAsync(c =>
                c.Name == country.Name && c.CountryId != country.CountryId))
            ModelState.AddModelError(nameof(Country.Name), "Já existe outro país com este Nome.");

        if (await _context.Country.AnyAsync(c =>
                c.IsoCode == country.IsoCode && c.CountryId != country.CountryId))
            ModelState.AddModelError(nameof(Country.IsoCode), "Já existe outro país com este Código ISO.");

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(country);
                await _context.SaveChangesAsync();

                return RedirectToAction(
                    nameof(Details),
                    new { id = country.CountryId, successMessage = "Dados do país atualizados com sucesso." }
                );
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CountryExists(country.CountryId))
                {
                    return View("NotFound");
                }
                else
                {
                    throw;
                }
            }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                ModelState.AddModelError("",
                    "Não foi possível guardar: já existe um registo com este Nome ou Código ISO.");
            }
        }
        return View(country);
    }

    // GET: COUNTRYS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var country = await _context.Country
            .FirstOrDefaultAsync(m => m.CountryId == id);

        // caso registo ja tenha sido eliminado
        if (country == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Aviso: O País já tinha sido eliminado por outro utilizador." });
        }

        // Verifica se está a ser utilizado por cidades (FK)
        var citiesUsing = await _context.City
            .CountAsync(c => c.CountryId == id);

        if (citiesUsing > 0)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = $"Não é possível eliminar este País porque está a ser utilizado por {citiesUsing} cidade(s)." });
        }

        return View(country);
    }

    // POST: COUNTRYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var country = await _context.Country.FindAsync(id);

        if (country == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Aviso: O País já não existe." });
        }

        try
        {
            _context.Country.Remove(country);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // FK violation: pais em uso por cidades
            return RedirectToAction(nameof(Index),
                new { successMessage = "Não é possível eliminar este País porque está a ser utilizado por cidades." });
        }

        return RedirectToAction(nameof(Index),
            new { successMessage = "País eliminado com sucesso." });
    }

    private bool CountryExists(int? id)
    {
        return _context.Country.Any(e => e.CountryId == id);
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
    {
        return ex.InnerException is Microsoft.Data.SqlClient.SqlException sql
            && (sql.Number == 2601 || sql.Number == 2627);
    }
}