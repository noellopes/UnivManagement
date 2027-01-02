
using System.Diagnostics.Metrics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AcademicManagement;
using UnivManagement.ViewModels;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

[Authorize]
public class EnrollmentController : Controller
{
    private readonly UniversityDbContext _context;

    public EnrollmentController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: ENROLLMENTS
    [Authorize(Roles = "Admin, Servicos_Academicos, Professor, Aluno")]
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null, string? warningMessage = null,
        string? numStudent = null, string? studentName = null, int? academicDegreeId = null,
            int? courseId = null, EnrollmentState? state = null)
    {

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }
        if (warningMessage != null)
        {
            ViewBag.WarningMessage = warningMessage;
        }

        // Guardar filtros para manter os valores preenchidos na View
        ViewBag.NumStudent = numStudent;
        ViewBag.StudentName = studentName;
        ViewBag.SelectedAcademicDegreeId = academicDegreeId;
        ViewBag.SelectedCourseId = courseId;
        ViewBag.SelectedState = state;

        // Carregar dropdowns
        ViewBag.AcademicDegrees = new SelectList(
            await _context.AcademicDegree.OrderBy(ad => ad.Name).ToListAsync(),
            "AcademicDegreeId", "Name", academicDegreeId);

        ViewBag.Courses = new SelectList(
            await _context.Course
                .OrderBy(c => c.Name)
                .Select(c => new { c.CourseId, Display = $"{c.Code} - {c.Name}" })
                .ToListAsync(),
            "CourseId", "Display", courseId);

        // Query base
        var enrollments = _context.Enrollment
            .Include(e => e.Student)
            .Include(e => e.StudyPlan)
                .ThenInclude(sp => sp.Course)
                    .ThenInclude(c => c.AcademicDegree)
            .Include(e => e.InscrCourses)
            .AsNoTracking()
            .AsQueryable();

        var userEmail = User.Identity?.Name;

        // Aluno vê apenas as suas matrículas
        if (User.IsInRole(IdentitySeeder.ALUNO_ROLE))
        {
            enrollments = enrollments.Where(e => e.Student.Email == userEmail);
        }
        // Professor vê apenas matrículas dos cursos em que é diretor
        else if (User.IsInRole(IdentitySeeder.PROFESSOR_ROLE))
        {
            // Ajusta o nome da propriedade (ex.: Director, Coordinator, Teacher, etc.)
            enrollments = enrollments.Where(e =>
            e.StudyPlan != null &&
            e.StudyPlan.Course != null &&
            e.StudyPlan.Course.Docente != null &&
            e.StudyPlan.Course.Docente.Email == userEmail);
        }



        // Aplicar filtros
        if (!string.IsNullOrWhiteSpace(numStudent))
        {
            var term = numStudent.Trim();
            enrollments = enrollments.Where(e => e.Student.NumStudent.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(studentName))
        {
            var term = studentName.Trim();
            enrollments = enrollments.Where(e => e.Student.Name.Contains(term));
        }

        if (academicDegreeId.HasValue && academicDegreeId.Value > 0)
        {
            enrollments = enrollments.Where(e => e.StudyPlan.Course.AcademicDegreeId == academicDegreeId.Value);
        }

        if (courseId.HasValue && courseId.Value > 0)
        {
            enrollments = enrollments.Where(e => e.StudyPlan.CourseId == courseId.Value);
        }

        if (state.HasValue)
        {
            enrollments = enrollments.Where(e => e.StateEnrollment == state.Value);
        }

        var queryOptions = await QueryOptions<Enrollment>.CreateAsync(enrollments, page);

        return View(queryOptions);
    }

    // GET: ENROLLMENTS/Details/5
    [Authorize(Roles = "Admin,Servicos_Academicos,Professor,Aluno")]
    public async Task<IActionResult> Details(int? id, string? successMessage = null, string?warningMessage = null)
    {
        if (id == null)
        {
            return NotFound();
        }

        // consulta tabelas relacionadas com a matricula e preenche campos
        var enrollment = await _context.Enrollment
            .Include(e => e.Student)
            .Include(e => e.StudyPlan)
                .ThenInclude(sp => sp.Course)
                .ThenInclude(c => c.Docente)
            .Include(e => e.InscrCourses)
            .FirstOrDefaultAsync(m => m.EnrollmentId == id);

        var userEmail = User.Identity?.Name;

        // Aluno só vê a própria matrícula
        if (User.IsInRole(IdentitySeeder.ALUNO_ROLE) &&
            enrollment.Student.Email != userEmail)
        {
            return Forbid();
        }

        // Professor só vê matrículas de cursos onde é diretor
        if (User.IsInRole(IdentitySeeder.PROFESSOR_ROLE) &&
            enrollment.StudyPlan.Course.Docente?.Email != userEmail)
        {
            return Forbid();
        }

        if (enrollment == null)
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }
        if(warningMessage != null)
        {
            ViewBag.WarningMessage = warningMessage;
        }

        return View(enrollment);
    }

    // GET: ENROLLMENTS/Create
    [Authorize(Roles = "Admin,Servicos_Academicos")]
    public async Task<IActionResult> Create(int? academicDegreeId, int? courseId, int? studentId,
        string? studentSearch = null)
    {

        var model = new Enrollment
        {
            DateInscr = DateOnly.FromDateTime(DateTime.Today),
            StateEnrollment = EnrollmentState.Ativa,
            StudentId = studentId ?? 0
        };

        // Se já escolheu o curso, pré-seleciona o plano de estudos mais recente desse curso
        if (courseId.HasValue)
        {
            model.StudyPlanId = await _context.StudyPlan
                .Where(sp => sp.CourseId == courseId.Value)
                .OrderByDescending(sp => sp.StudyPlanId)
                .Select(sp => sp.StudyPlanId)
                .FirstOrDefaultAsync();
        }

        await PopulateDropdownsAsync(studentId, model.StudyPlanId, academicDegreeId, courseId, studentSearch);
        return View(model);
    }

    // POST: ENROLLMENTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Servicos_Academicos")]
    public async Task<IActionResult> Create([Bind("EnrollmentId,DateInscr,DateGrad,SumECTS,StateEnrollment,StudentId,Student,StudyPlanId,StudyPlan,InscrCourses")] Enrollment enrollment)
    {
        ModelState.Remove(nameof(Enrollment.Student));
        ModelState.Remove(nameof(Enrollment.StudyPlan));
        ModelState.Remove(nameof(Enrollment.InscrCourses));

        await ValidateBusinessRulesAsync(enrollment, isEdit: false);

        if (ModelState.IsValid)
        {
            // 1. Procurar o calendário escolar atual (ou o mais recente)
            var currentCalendar = await _context.SchoolCalendar
                .OrderByDescending(sc => sc.StartDate)
                .FirstOrDefaultAsync(sc =>
                    sc.StartDate.HasValue && sc.EndDate.HasValue &&
                    enrollment.DateInscr >= sc.StartDate.Value &&
                    enrollment.DateInscr <= sc.EndDate.Value)
                ?? await _context.SchoolCalendar
                    .OrderByDescending(sc => sc.StartDate)
                    .FirstOrDefaultAsync();

            if (currentCalendar == null)
            {
                ModelState.AddModelError("",
                    "Não existe nenhum calendário escolar registado na base de dados para criar a inscrição inicial.");
            }
            else
            {
                // 2. Criar a inscrição anual inicial associada a esta matrícula
                var initialInscr = new InscrCourse
                {
                    Enrollment = enrollment,
                    SchoolCalendarId = currentCalendar.SchoolCalendarId,
                    YearCourse = 1,
                    DateInscr = enrollment.DateInscr ?? DateOnly.FromDateTime(DateTime.Today),
                    FeePaid = false,
                    TypeInscrCourse = InscrCourseType.Inicial,
                    StateInscrCourse = InscrCourseState.Pendente
                };

                try
                {
                    _context.Enrollment.Add(enrollment);
                    _context.InscrCourse.Add(initialInscr);
                    await _context.SaveChangesAsync();

                    return RedirectToAction(
                        nameof(Details),
                        new
                        {
                            id = enrollment.EnrollmentId,
                            successMessage = "Matrícula e inscrição inicial (1.º ano) criadas com sucesso."
                        }
                    );
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("",
                        "Não foi possível guardar a matrícula e a inscrição inicial. Verifique os dados e tente novamente.");
                }
            }
        }

        await PopulateDropdownsAsync(enrollment.StudentId, enrollment.StudyPlanId);
        return View(enrollment);
    }

    // GET: ENROLLMENTS/Edit/5
    [Authorize(Roles = "Admin,Servicos_Academicos")]
    public async Task<IActionResult> Edit(int? id, int? academicDegreeId, int? courseId,
        string? studentSearch = null)
    {
        if (id == null)
        {
            return NotFound();
        }

        var enrollment = await _context.Enrollment
            .Include(e => e.StudyPlan)
            .ThenInclude(sp => sp!.Course)
            .FirstOrDefaultAsync(e => e.EnrollmentId == id);


        if (enrollment == null)
        {
            return View("NotFound");
        }

        // Se o utilizador não mudou o grau/curso manualmente, usa os da matrícula atual
        var selectedCourseId = courseId ?? enrollment.StudyPlan?.CourseId;
        var selectedDegreeId = academicDegreeId ?? enrollment.StudyPlan?.Course?.AcademicDegreeId;

        // Se mudou de curso, pré-seleciona o plano mais recente do novo curso
        if (courseId.HasValue && courseId.Value != enrollment.StudyPlan?.CourseId)
        {
            enrollment.StudyPlanId = await _context.StudyPlan
                .Where(sp => sp.CourseId == courseId.Value)
                .OrderByDescending(sp => sp.StudyPlanId)
                .Select(sp => sp.StudyPlanId)
                .FirstOrDefaultAsync();
        }


        await PopulateDropdownsAsync(enrollment.StudentId, enrollment.StudyPlanId, selectedDegreeId, selectedCourseId, studentSearch);
        return View(enrollment);
    
}

    // POST: ENROLLMENTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Servicos_Academicos")]
    public async Task<IActionResult> Edit(int? id, [Bind("EnrollmentId,DateInscr,DateGrad,SumECTS,StateEnrollment,StudentId,Student,StudyPlanId,StudyPlan,InscrCourses")] Enrollment enrollment)
    {
        if (id != enrollment.EnrollmentId)
        {
            return NotFound();
        }

        // 
        ModelState.Remove(nameof(Enrollment.Student));
        ModelState.Remove(nameof(Enrollment.StudyPlan));
        ModelState.Remove(nameof(Enrollment.InscrCourses));

        await ValidateBusinessRulesAsync(enrollment, isEdit: true);

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(enrollment);
                await _context.SaveChangesAsync();

                return RedirectToAction(
                    nameof(Details),
                    new { id = enrollment.EnrollmentId, successMessage = "Dados da matrícula atualizados com sucesso." }
                );
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EnrollmentExists(enrollment.EnrollmentId))
                {
                    return View("NotFound");
                }
                throw;
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("",
                    "Não foi possível atualizar a matrícula. Verifique os dados e tente novamente.");
            }
        }

        await PopulateDropdownsAsync(enrollment.StudentId, enrollment.StudyPlanId);
        return View(enrollment);
    }

    // GET: ENROLLMENTS/Delete/5
    [Authorize(Roles = "Admin,Servicos_Academicos")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        // consulta tabelas relacionadas com a matricula e preenche campos
        var enrollment = await _context.Enrollment
            .Include(e => e.Student)
            .Include(e => e.StudyPlan)
            .Include(e => e.InscrCourses)
            .FirstOrDefaultAsync(m => m.EnrollmentId == id);

        if (enrollment == null)
        {
            return RedirectToAction(nameof(Index),
                new { warningMessage = "Aviso: A Matrícula já tinha sido eliminada por outro utilizador." });
        }

        return View(enrollment);
    }

    // POST: ENROLLMENTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Servicos_Academicos")]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var enrollment = await _context.Enrollment
                    .Include(e => e.InscrCourses)
                    .FirstOrDefaultAsync(e => e.EnrollmentId == id);

        if (enrollment == null)
        {
            return RedirectToAction(nameof(Index),
                new { successMessage = "Aviso: A Matrícula já não existe." });
        }

        if (enrollment.InscrCourses.Any())
        {
            return RedirectToAction(nameof(Index),
                new { warningMessage = "Aviso: Não foi possível eliminar a matrícula porque tem inscrições anuais associadas." });
        }

        try
        {
            _context.Enrollment.Remove(enrollment);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return RedirectToAction(nameof(Index),
                new { warningMessage = "Aviso: Não foi possível eliminar a matrícula. Pode estar a ser utilizada noutro registo." });
        }

        return RedirectToAction(nameof(Index),
            new { successMessage = "Matrícula eliminada com sucesso." });
    }

    private bool EnrollmentExists(int? id)
    {
        return _context.Enrollment.Any(e => e.EnrollmentId == id);
    }

    private async Task PopulateDropdownsAsync(
        int? selectedStudentId = null,
        int? selectedStudyPlanId = null,
        int? selectedAcademicDegreeId = null,
        int? selectedCourseId = null,
        string? studentSearch = null)
    {
        // Se vier de um POST com erro de validação, tenta descobrir o curso e o grau a partir do StudyPlanId
        if (selectedStudyPlanId.HasValue && selectedStudyPlanId.Value > 0 && (!selectedCourseId.HasValue || !selectedAcademicDegreeId.HasValue))
        {
            var spInfo = await _context.StudyPlan
                .Include(sp => sp.Course)
                .Where(sp => sp.StudyPlanId == selectedStudyPlanId.Value)
                .Select(sp => new
                {
                    sp.CourseId,
                    AcademicDegreeId = sp.Course != null ? (int?)sp.Course.AcademicDegreeId : null
                })
                .FirstOrDefaultAsync();

            selectedCourseId ??= spInfo?.CourseId;
            selectedAcademicDegreeId ??= spInfo?.AcademicDegreeId;
        }

        var studentsQuery = _context.Student.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(studentSearch))
        {
            var term = studentSearch.Trim();
            studentsQuery = studentsQuery.Where(s =>
                s.NumStudent.Contains(term) ||
                s.Name.Contains(term));
        }

        // Executa a query filtrada e limita a 20 resultados
        var students = await studentsQuery
            .OrderBy(s => s.Name)
            .Take(20)
            .Select(s => new { s.StudentId, Display = $"{s.NumStudent} - {s.Name}" })
            .ToListAsync();

        // Garante que, no Edit (ou pós-erro), o estudante já selecionado aparece sempre na lista
        if (selectedStudentId.HasValue && selectedStudentId.Value > 0 &&
            !students.Any(s => s.StudentId == selectedStudentId.Value))
        {
            var current = await _context.Student
                .Where(s => s.StudentId == selectedStudentId.Value)
                .Select(s => new { s.StudentId, Display = $"{s.NumStudent} - {s.Name}" })
                .FirstOrDefaultAsync();

            if (current != null)
                students.Insert(0, current);
        }

        var academicDegrees = await _context.AcademicDegree
            .OrderBy(ad => ad.Name)
            .Select(ad => new { ad.AcademicDegreeId, ad.Name })
            .ToListAsync();

        // Só carrega cursos se o utilizador já tiver selecionado um Grau Académico
        var courses = selectedAcademicDegreeId.HasValue
            ? await _context.Course
                .Where(c => c.AcademicDegreeId == selectedAcademicDegreeId.Value && c.CourseState == CourseStateEnum.Active)
                .OrderBy(c => c.Name)
                .Select(c => new
                {
                    c.CourseId,
                    Display = $"{c.Code} - {c.Name} ({c.Acronym})"
                })
                .ToListAsync()
            : [];

        // Só carrega planos se o utilizador já tiver selecionado um Curso (mais recente primeiro)
        var studyPlans = selectedCourseId.HasValue
            ? await _context.StudyPlan
                .Where(sp => sp.CourseId == selectedCourseId.Value)
                .OrderByDescending(sp => sp.StudyPlanId)
                .Select(sp => new { sp.StudyPlanId, sp.Code })
                .ToListAsync()
            : [];

        ViewBag.StudentSearch = studentSearch;
        ViewBag.StudentId = new SelectList(students, "StudentId", "Display", selectedStudentId);
        ViewBag.AcademicDegreeId = new SelectList(academicDegrees, "AcademicDegreeId", "Name", selectedAcademicDegreeId);
        ViewBag.CourseId = new SelectList(courses, "CourseId", "Display", selectedCourseId);
        ViewBag.StudyPlanId = new SelectList(studyPlans, "StudyPlanId", "Code", selectedStudyPlanId);
    }

    private async Task ValidateBusinessRulesAsync(Enrollment enrollment, bool isEdit)
    {
        // Existência das FKs
        if (!await _context.Student.AnyAsync(s => s.StudentId == enrollment.StudentId))
            ModelState.AddModelError(nameof(Enrollment.StudentId), "O estudante selecionado não existe.");

        if (!await _context.StudyPlan.AnyAsync(sp => sp.StudyPlanId == enrollment.StudyPlanId))
            ModelState.AddModelError(nameof(Enrollment.StudyPlanId), "O plano de estudos selecionado não existe.");

        // Data de conclusão não pode ser anterior ou igual à matrícula
        if (enrollment.DateGrad.HasValue && enrollment.DateGrad.Value <= enrollment.DateInscr)
            ModelState.AddModelError(nameof(Enrollment.DateGrad), "A data de conclusão não pode ser anterior ou igual à data de matrícula.");

        // Se marcada como Concluída sem data, preenche com a data de hoje
        if (enrollment.StateEnrollment == EnrollmentState.Concluida && !enrollment.DateGrad.HasValue)
            enrollment.DateGrad = DateOnly.FromDateTime(DateTime.Today);

        // Evitar matrícula duplicada em vigor para o mesmo Estudante + Plano de Estudos
        var activeStates = new[]
        {
            EnrollmentState.Ativa,
            EnrollmentState.Suspensa,
            EnrollmentState.AguardaRenovação,
            EnrollmentState.Pendente
        };

        if (activeStates.Contains(enrollment.StateEnrollment))
        {
            var duplicateExists = await _context.Enrollment.AnyAsync(e =>
                e.StudentId == enrollment.StudentId &&
                e.StudyPlanId == enrollment.StudyPlanId &&
                activeStates.Contains(e.StateEnrollment) &&
                (!isEdit || e.EnrollmentId != enrollment.EnrollmentId));

            if (duplicateExists)
            {
                ModelState.AddModelError(string.Empty,
                    "Este estudante já possui uma matrícula em vigor neste plano de estudos.");
            }
        }
    }

}
