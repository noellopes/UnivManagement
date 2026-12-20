
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AcademicManagement;
using UnivManagement.ViewModels;

public class NationalityController : Controller
{
    private readonly UniversityDbContext _context;

    public NationalityController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: NATIONALITYS
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null,
        string? warningMessage = null, string? searchName = null)    
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        if (warningMessage != null)
        {
            ViewBag.WarningMessage = warningMessage;
        }

        ViewBag.SearchName = searchName;

        var query = _context.Nationality.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchName))
        {
            var term = searchName.Trim();
            query = query.Where(n => n.Name.Contains(term));
        }

        //query = query.OrderBy(n => n.Name);

        var queryOptions = await QueryOptions<Nationality>.CreateAsync(query, page);

        return View(queryOptions);
    }

    // GET: NATIONALITYS/Details/5
    public async Task<IActionResult> Details(int? id, string? successMessage = null)
    {
        if (id == null)
        {
            return NotFound();
        }

        var nationality = await _context.Nationality
            .FirstOrDefaultAsync(m => m.NationalityId == id);

        if (nationality == null)
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        return View(nationality);
    }

    // GET: NATIONALITYS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: NATIONALITYS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("NationalityId,Name")] Nationality nationality)
    {

        /* Name Único */
        if (await _context.Nationality.AnyAsync(n => n.Name == nationality.Name))
            ModelState.AddModelError(nameof(Nationality.Name),
                "Já existe uma nacionalidade com este Nome.");

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(nationality);
                await _context.SaveChangesAsync();

                return RedirectToAction(
                    nameof(Details),
                    new { id = nationality.NationalityId, successMessage = "Nacionalidade criada com sucesso." }
                );
            }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                ModelState.AddModelError("",
                    "Não foi possível guardar: já existe uma nacionalidade com este Nome.");
            }
        }

        return View(nationality);
    }

    // GET: NATIONALITYS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var nationality = await _context.Nationality.FindAsync(id);

        if (nationality == null)
        {
            return View("NotFound");
        }

        return View(nationality);
    }

    // POST: NATIONALITYS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("NationalityId,Name")] Nationality nationality)
    {
        if (id != nationality.NationalityId)
        {
            return NotFound();
        }

        /* Name Único */
        if (await _context.Nationality.AnyAsync(n =>
                n.Name == nationality.Name && n.NationalityId != nationality.NationalityId))
            ModelState.AddModelError(nameof(Nationality.Name),
                "Já existe outra nacionalidade com este Nome.");


        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(nationality);
                await _context.SaveChangesAsync();

                return RedirectToAction(
                    nameof(Details),
                    new { id = nationality.NationalityId, successMessage = "Dados da nacionalidade atualizados com sucesso." }
                );
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NationalityExists(nationality.NationalityId))
                {
                    return View("NotFound");
                }
                throw;
            }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                ModelState.AddModelError("",
                    "Não foi possível guardar: já existe uma nacionalidade com este Nome.");
            }
        }

        return View(nationality);
    }

    // GET: NATIONALITYS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var nationality = await _context.Nationality
            .FirstOrDefaultAsync(m => m.NationalityId == id);

        // Se já foi eliminada noutra janela
        if (nationality == null)
        {
            return RedirectToAction(nameof(Index),
                new { warningMessage = "Aviso: A Nacionalidade já tinha sido eliminada por outro utilizador." });
        }


        ///Verificação proativa: Se Student usar Nationality.id
        // var studentsUsing = await _context.Student
        //     .CountAsync(s => s.NationalityId == id);
        //
        // if (studentsUsing > 0)
        // {
        //     return RedirectToAction(nameof(Index),
        //         new { successMessage = $"Não é possível eliminar esta Nacionalidade porque está a ser usada por {studentsUsing} aluno(s)." });
        // }


        return View(nationality);
    }

    // POST: NATIONALITYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var nationality = await _context.Nationality.FindAsync(id);

        if (nationality == null)
        {
            return RedirectToAction(nameof(Index),
                new { warningMessage = "Aviso: A Nacionalidade já não existe." });
        }


        try
        {
            _context.Nationality.Remove(nationality);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // FK violation: a nacionalidade está a ser usada por alunos
            return RedirectToAction(nameof(Index),
                new { warningMessage = "Não é possível eliminar esta Nacionalidade porque está a ser usada por alunos." });
        }

        return RedirectToAction(nameof(Index),
            new { successMessage = "Nacionalidade eliminada com sucesso." });
    }

    private bool NationalityExists(int? id)
    {
        return _context.Nationality.Any(e => e.NationalityId == id);
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
    {
        return ex.InnerException is Microsoft.Data.SqlClient.SqlException sql
            && (sql.Number == 2601 || sql.Number == 2627);
    }
}
