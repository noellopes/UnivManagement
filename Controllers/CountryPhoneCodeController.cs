
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Models.AcademicManagement;
using UnivManagement.Data;

public class CountryPhoneCodeController : Controller
{
    private readonly UniversityDbContext _context;

    public CountryPhoneCodeController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: COUNTRYPHONECODES
    public async Task<IActionResult> Index(string? successMessage = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        return View(await _context.CountryPhoneCode.ToListAsync());
    }

    // GET: COUNTRYPHONECODES/Details/5
    public async Task<IActionResult> Details(int? id, string? successMessage = null)
    {
        if (id == null)
        {
            return NotFound();
        }

        var countryphonecode = await _context.CountryPhoneCode
            .FirstOrDefaultAsync(m => m.CountryPhoneCodeId == id);

        if (countryphonecode == null)
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        return View(countryphonecode);
    }

    // GET: COUNTRYPHONECODES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: COUNTRYPHONECODES/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CountryPhoneCodeId,Name,Code,Flag")] CountryPhoneCode countryphonecode)
    {
        /* Name único */
        if (await _context.CountryPhoneCode.AnyAsync(c => c.Name == countryphonecode.Name))
            ModelState.AddModelError(nameof(CountryPhoneCode.Name),
                "Já existe um país com este Nome.");

        /* Code único */
        if (await _context.CountryPhoneCode.AnyAsync(c => c.Code == countryphonecode.Code))
            ModelState.AddModelError(nameof(CountryPhoneCode.Code),
                "Já existe um indicativo com este Código.");

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(countryphonecode);
                await _context.SaveChangesAsync();

                return RedirectToAction(
                    nameof(Details),
                    new { id = countryphonecode.CountryPhoneCodeId, successMessage = "Indicativo telefónico criado com sucesso." }
                );
            }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                ModelState.AddModelError("",
                    "Não foi possível guardar: já existe um registo com este Nome ou Código.");
            }
        }

        return View(countryphonecode);
    }

    // GET: COUNTRYPHONECODES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var countryphonecode = await _context.CountryPhoneCode.FindAsync(id);

        if (countryphonecode == null)
        {
            return View("NotFound");
        }

        return View(countryphonecode);
    }

    // POST: COUNTRYPHONECODES/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("CountryPhoneCodeId,Name,Code,Flag")] CountryPhoneCode countryphonecode)
    {
        if (id != countryphonecode.CountryPhoneCodeId)
        {
            return NotFound();
        }

        /* Name único (excluindo o próprio) */
        if (await _context.CountryPhoneCode.AnyAsync(c =>
                c.Name == countryphonecode.Name && c.CountryPhoneCodeId != countryphonecode.CountryPhoneCodeId))
            ModelState.AddModelError(nameof(CountryPhoneCode.Name),
                "Já existe outro país com este Nome.");

        /* Code único (excluindo o próprio) */
        if (await _context.CountryPhoneCode.AnyAsync(c =>
                c.Code == countryphonecode.Code && c.CountryPhoneCodeId != countryphonecode.CountryPhoneCodeId))
            ModelState.AddModelError(nameof(CountryPhoneCode.Code),
                "Já existe outro indicativo com este Código.");

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(countryphonecode);
                await _context.SaveChangesAsync();

                return RedirectToAction(
                    nameof(Details),
                    new { id = countryphonecode.CountryPhoneCodeId, successMessage = "Indicativo telefónico atualizado com sucesso." }
                );
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CountryPhoneCodeExists(countryphonecode.CountryPhoneCodeId))
                {
                    return View("NotFound");
                }
                throw;
            }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                ModelState.AddModelError("",
                    "Não foi possível guardar: já existe um registo com este Nome ou Código.");
            }
        }

        return View(countryphonecode);
    }

    // GET: COUNTRYPHONECODES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var countryphonecode = await _context.CountryPhoneCode
            .FirstOrDefaultAsync(m => m.CountryPhoneCodeId == id);

        // Se registo já tiver sido eliminado noutra janela
        if (countryphonecode == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Aviso: O Indicativo já tinha sido eliminado por outro utilizador." });
        }

        return View(countryphonecode);
    }

    // POST: COUNTRYPHONECODES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var countryphonecode = await _context.CountryPhoneCode.FindAsync(id);

        if (countryphonecode == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Aviso: O Indicativo já não existe." });
        }

        try
        {
            _context.CountryPhoneCode.Remove(countryphonecode);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // FK violation: o indicativo está a ser usado por alunos
            return RedirectToAction(nameof(Index),
                new { successMessage = "Não é possível eliminar este Indicativo porque está a ser usado por alunos." });
        }

        return RedirectToAction(nameof(Index),
            new { successMessage = "Indicativo telefónico eliminado com sucesso." });
    }

    private bool CountryPhoneCodeExists(int? id)
    {
        return _context.CountryPhoneCode.Any(e => e.CountryPhoneCodeId == id);
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
    {
        return ex.InnerException is Microsoft.Data.SqlClient.SqlException sql
            && (sql.Number == 2601 || sql.Number == 2627);
    }
}
