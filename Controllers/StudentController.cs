using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Models.AcademicManagement;
using UnivManagement.Data;
using UnivManagement.ViewModels;

public class StudentController : Controller
{
    private readonly UniversityDbContext _context;

    public StudentController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: STUDENT
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null,
        string? searchName = null, string? searchNumStudent = null, string? searchNIF = null,
            string? searchEmail = null)
    {

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        // guarda o valor da pesquisa na ViewBag para que possa ser usado na View
        ViewBag.SearchName = searchName;
        ViewBag.SearchNumStudent = searchNumStudent;
        ViewBag.SearchNIF = searchNIF;
        ViewBag.SearchEmail = searchEmail;

        var students = _context.Student
             .Include(s => s.Nationality)
             .Include(s => s.CountryPhoneCode)
             .AsQueryable();


        // Aplica o filtro se o utilizador tiver escrito algo
        if (!string.IsNullOrWhiteSpace(searchName))
        {
            var term = searchName.Trim();
            students = students.Where(s => s.Name.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(searchNumStudent))
        {
            var term = searchNumStudent.Trim();
            students = students.Where(s => s.NumStudent.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(searchNIF))
        {
            var term = searchNIF.Trim();
            students = students.Where(s => s.NIF.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(searchEmail))
        {
            var term = searchEmail.Trim();
            students = students.Where(s => s.Email.Contains(term));
        }

        // Ordenação por defeito (ex.: por Nome)
        //students = students.OrderBy(s => s.Name);



        var queryOptions = await QueryOptions<Student>.CreateAsync(students, page);

        return View(queryOptions);
    }

    // GET: STUDENT/Details/5
    public async Task<IActionResult> Details(int? id, string? successMessage = null)
    {
        if (id == null)
        {
            return NotFound();
        }

        var student = await _context.Student
            .Include(s => s.Nationality)
            .Include(s => s.CountryPhoneCode)
            .FirstOrDefaultAsync(m => m.StudentId == id);

        if (student == null)
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        return View(student);
    }

    // GET: STUDENT/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.NextNumStudent = await GetNextNumStudentAsync();
        ViewBag.NationalityId = new SelectList(_context.Nationality, "NationalityId", "Name");
        ViewBag.CountryPhoneCodeId = new SelectList(_context.CountryPhoneCode, "CountryPhoneCodeId", "Code");

        return View();
    }

    // POST: STUDENTS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("StudentId,NumStudent,Name,Gender,NationalityId,BirthDate,Street,Apartment,PostalCode,City,Country,NIF,Email,CountryPhoneCodeId,Telephone")]
        Student student)
    {
        /* ---------- Verificação de unicidade ---------- */
        if (await _context.Student.AnyAsync(s => s.NumStudent == student.NumStudent))
            ModelState.AddModelError(nameof(Student.NumStudent), "Já existe um aluno com este Número de Aluno.");

        /* ---------- NIF — validade primeiro, unicidade depois ---------- */
        if (!Student.IsValidNif(student.NIF))
            ModelState.AddModelError(nameof(Student.NIF), "O NIF não é um NIF português válido.");
        else if (await _context.Student.AnyAsync(s => s.NIF == student.NIF))
            ModelState.AddModelError(nameof(Student.NIF), "Já existe um aluno com este NIF.");

        if (await _context.Student.AnyAsync(s => s.Email == student.Email))
            ModelState.AddModelError(nameof(Student.Email), "Já existe um aluno com este Email.");

        if (await _context.Student.AnyAsync(s => s.Telephone == student.Telephone))
            ModelState.AddModelError(nameof(Student.Telephone), "Já existe um aluno com este Telefone.");

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(
                    nameof(Details),
                    new { id = student.StudentId, successMessage = "Aluno criado com sucesso." }
                );
            }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                ModelState.AddModelError("",
                    "Não foi possível guardar: já existe um registo com um destes valores únicos (Número de Aluno, NIF, Email ou Telefone).");
            }
        }

        /* Repopula a ViewBag */
        // tenho de por isto porque senão as dropdowns ficam vazias
        ViewBag.NextNumStudent = student.NumStudent;
        ViewBag.NationalityId = new SelectList(_context.Nationality, "NationalityId", "Name", student.NationalityId);
        ViewBag.CountryPhoneCodeId = new SelectList(_context.CountryPhoneCode, "CountryPhoneCodeId", "Code", student.CountryPhoneCodeId);

        return View(student);
    }

    // GET: STUDENTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var student = await _context.Student.FindAsync(id);

        if (student == null)
        {
            return View("NotFound");
        }

        /* popula a ViewBag ANTES do null check.
         * o null check estefica primeiro — para evitar NullReferenceException. */
        ViewBag.NationalityId = new SelectList(_context.Nationality, "NationalityId", "Name", student.NationalityId);
        ViewBag.CountryPhoneCodeId = new SelectList(_context.CountryPhoneCode, "CountryPhoneCodeId", "Code", student.CountryPhoneCodeId);
        
        return View(student);
    }

    // POST: STUDENTS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id,
        [Bind("StudentId,NumStudent,Name,Gender,NationalityId,BirthDate,Street,Apartment,PostalCode,City,Country,NIF,Email,CountryPhoneCodeId,Telephone")]
        Student student)
    {
        if (id != student.StudentId)
        {
            return NotFound();
        }

        /* ---------- Verificação de unicidade ---------- */
        if (await _context.Student.AnyAsync(s =>
                s.NumStudent == student.NumStudent && s.StudentId != student.StudentId))
            ModelState.AddModelError(nameof(Student.NumStudent), "Já existe outro aluno com este Número de Aluno.");

        if (!Student.IsValidNif(student.NIF))
            ModelState.AddModelError(nameof(Student.NIF), "O NIF não é um NIF português válido.");
        else if (await _context.Student.AnyAsync(s =>
                    s.NIF == student.NIF && s.StudentId != student.StudentId))
            ModelState.AddModelError(nameof(Student.NIF), "Já existe outro aluno com este NIF.");

        if (await _context.Student.AnyAsync(s =>
                s.Email == student.Email && s.StudentId != student.StudentId))
            ModelState.AddModelError(nameof(Student.Email), "Já existe outro aluno com este Email.");

        if (await _context.Student.AnyAsync(s =>
                s.Telephone == student.Telephone && s.StudentId != student.StudentId))
            ModelState.AddModelError(nameof(Student.Telephone), "Já existe outro aluno com este Telefone.");

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(student);
                await _context.SaveChangesAsync();

                return RedirectToAction(
                    nameof(Details),
                    new { id = student.StudentId, successMessage = "Dados do aluno atualizados com sucesso." });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentExists(student.StudentId))
                {
                    return View("NotFound");
                }
                throw;
            }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                ModelState.AddModelError("",
                    "Não foi possível guardar: já existe um registo com um destes valores únicos (Número de Aluno, NIF, Email ou Telefone).");
            }
        }

        /* Repopula a ViewBag - sem isto fico com as dropsdwns vazias */
        ViewBag.NationalityId = new SelectList(_context.Nationality, "NationalityId", "Name", student.NationalityId);
        ViewBag.CountryPhoneCodeId = new SelectList(_context.CountryPhoneCode, "CountryPhoneCodeId", "Code", student.CountryPhoneCodeId);
        
        return View(student);
    }

    // GET: STUDENT/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var student = await _context.Student
            .Include(s => s.Nationality)
            .Include(s => s.CountryPhoneCode)
            .FirstOrDefaultAsync(m => m.StudentId == id);

        if (student == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Aviso: O Aluno já tinha sido eliminado por outro utilizador." });
        }

        return View(student);
    }

    // POST: STUDENT/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var student = await _context.Student.FindAsync(id);

        if (student == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Aviso: O Aluno já não existe." });
        }

        try
        {
            _context.Student.Remove(student);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Aviso: Não foi possível eliminar o aluno. Pode estar a ser utilizado noutro registo." });
        }

        return RedirectToAction(nameof(Index),
            new { successMessage = "Aluno eliminado com sucesso." });
    }

    private bool StudentExists(int? id)
    {
        return _context.Student.Any(e => e.StudentId == id);
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
    {
        return ex.InnerException is Microsoft.Data.SqlClient.SqlException sql
            && (sql.Number == 2601 || sql.Number == 2627);
    }

    private async Task<string> GetNextNumStudentAsync()
    {
        var existing = await _context.Student
            .Select(s => s.NumStudent)
            .ToListAsync();

        if (existing.Count == 0)
            return "1000000";

        int max = existing.Max(n => int.TryParse(n, out var v) ? v : 0);
        int next = max + 1;

        if (next > 2000000)
            throw new InvalidOperationException(
                "Limite máximo de alunos (2000000) foi atingido. Não é possível criar mais registos.");

        return next.ToString();
    }
}