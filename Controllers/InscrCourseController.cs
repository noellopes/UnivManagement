
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models.AcademicManagement;
using UnivManagement.ViewModels;

[Authorize]
public class InscrCourseController : Controller
{
    private readonly UniversityDbContext _context;

    public InscrCourseController(UniversityDbContext context)
    {
        _context = context;
    }


    // GET: INSCRCOURSES
    [Authorize(Roles = "Admin,Servicos_Academicos,Aluno")]
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null,
            string? warningMessage = null, string? searchNumStudent = null, string? searchName = null,
            int? courseId = null, int? schoolCalendarId = null, InscrCourseState? state = null,
            InscrCourseType? type = null, bool? feePaid = null)    
    {

        // 1. Atualizar automaticamente os estados com base nas datas do calendário
        int updatedCount = await AtualizarEstadosPorCalendarioAsync();
        if (updatedCount > 0 && warningMessage == null)
        {
            warningMessage = $"{updatedCount} inscrição(ões) tiveram o seu estado atualizado automaticamente devido ao fim de prazos do calendário escolar.";
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        if (warningMessage != null)
        {
            ViewBag.WarningMessage = warningMessage;
        }

        // Guardar filtros na ViewBag para a View
        ViewBag.SearchNumStudent = searchNumStudent;
        ViewBag.SearchName = searchName;
        ViewBag.CourseId = courseId;
        ViewBag.SchoolCalendarId = schoolCalendarId;
        ViewBag.State = state;
        ViewBag.Type = type;
        ViewBag.FeePaid = feePaid;

        var query = _context.InscrCourse
            .Include(i => i.Enrollment)
                .ThenInclude(e => e.Student)
            .Include(i => i.Enrollment)
                .ThenInclude(e => e.StudyPlan)
                    .ThenInclude(sp => sp.Course)
            .Include(i => i.SchoolCalendar)
                .ThenInclude(sc => sc.AcademicYear)
            .AsQueryable();

        // Filtrar por aluno autenticado
        if (User.IsInRole(IdentitySeeder.ALUNO_ROLE))
        {
            var userEmail = User.Identity?.Name;
            query = query.Where(i => i.Enrollment.Student.Email == userEmail);
        }

        // Filtros
        if (!string.IsNullOrWhiteSpace(searchNumStudent))
        {
            var term = searchNumStudent.Trim();
            query = query.Where(i => i.Enrollment.Student.NumStudent.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(searchName))
        {
            var term = searchName.Trim();
            query = query.Where(i => i.Enrollment.Student.Name.Contains(term));
        }

        if (courseId.HasValue && courseId.Value > 0)
        {
            query = query.Where(i => i.Enrollment.StudyPlan.CourseId == courseId.Value);
        }

        if (schoolCalendarId.HasValue && schoolCalendarId.Value > 0)
        {
            query = query.Where(i => i.SchoolCalendarId == schoolCalendarId.Value);
        }

        if (state.HasValue)
        {
            query = query.Where(i => i.StateInscrCourse == state.Value);
        }

        if (type.HasValue)
        {
            query = query.Where(i => i.TypeInscrCourse == type.Value);
        }

        if (feePaid.HasValue)
        {
            query = query.Where(i => i.FeePaid == feePaid.Value);
        }

        // Ordenação por defeito
        query = query
            .OrderByDescending(i => i.DateInscr)
            .ThenBy(i => i.Enrollment.Student.Name);

        // Dropdown de calendários já com o Ano Académico (ex.: 2025/2026)
        var calendars = await _context.SchoolCalendar
            .Include(sc => sc.AcademicYear)
            .OrderByDescending(sc => sc.StartDate)
            .Select(sc => new
            {
                sc.SchoolCalendarId,
                Label = sc.AcademicYear != null
                    ? sc.AcademicYear.StartYear + "/" + sc.AcademicYear.EndYear + " - " + sc.Code
                    : sc.Code
            })
            .ToListAsync();


        // Dropdown de Cursos
        var courses = await _context.Course
            .OrderBy(c => c.Name)
            .Select(c => new
            {
                c.CourseId,
                Label = c.Name + " (" + c.Code + ")"
            })
            .ToListAsync();

        ViewBag.Courses = new SelectList(courses, "CourseId", "Label", courseId);

        ViewBag.SchoolCalendars = new SelectList(calendars, "SchoolCalendarId", "Label", schoolCalendarId);

        var queryOptions = await QueryOptions<InscrCourse>.CreateAsync(query, page);
        return View(queryOptions);
    }

    // GET: INSCRCOURSES/Details/5
    [Authorize(Roles = "Admin,Servicos_Academicos,Aluno")]
    public async Task<IActionResult> Details(int? id, string? successMessage = null, string? warningMessage = null)
    {
        if (id == null)
        {
            return NotFound();
        }



        await AtualizarEstadosPorCalendarioAsync();

        var inscrCourse = await _context.InscrCourse
            .Include(i => i.Enrollment)
                .ThenInclude(e => e.Student)
            .Include(i => i.Enrollment)
                .ThenInclude(e => e.StudyPlan)
                    .ThenInclude(sp => sp.Course)
            .Include(i => i.SchoolCalendar)
                .ThenInclude(sc => sc.AcademicYear)
            .Include(i => i.InscUCs)
            .FirstOrDefaultAsync(m => m.InscrCourseId == id);

        if (inscrCourse == null)
        {
            return View("NotFound");
        }

        if (User.IsInRole(IdentitySeeder.ALUNO_ROLE) &&
            inscrCourse.Enrollment.Student.Email != User.Identity?.Name)
        {
            return Forbid();
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        if (warningMessage != null)
        {
            ViewBag.WarningMessage = warningMessage;
        }

        return View(inscrCourse);
    }

    // GET: INSCRCOURSES/Create
    [Authorize(Roles ="Admin,Servicos_Academicos")]
    public async Task<IActionResult> Create(string? studentSearch = null)
    {
        await LoadDropdownsAsync(studentSearch: studentSearch);
        ViewBag.StudentSearch = studentSearch;

        var model = new InscrCourse
        {
            DateInscr = DateOnly.FromDateTime(DateTime.Today),
            YearCourse = 1,
            StateInscrCourse = InscrCourseState.Pendente,
            TypeInscrCourse = InscrCourseType.Renovacao
        };

        return View(model);
    }

    // POST: INSCRCOURSES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Servicos_Academicos")]
    public async Task<IActionResult> Create([Bind("InscrCourseId,EnrollmentId,Enrollment,SchoolCalendarId,SchoolCalendar,YearCourse,DateInscr,FeePaid,StateInscrCourse,TypeInscrCourse,InscUCs")] InscrCourse inscrcourse,
        string? studentSearch = null)
    {
        // Verifica se YearCourse veio vazio ou inválido
        if (ModelState.TryGetValue(nameof(InscrCourse.YearCourse), out var yearState) &&
            yearState.Errors.Any(e => e.ErrorMessage.Contains("is invalid")))
        {
            ModelState.Remove(nameof(InscrCourse.YearCourse));
            if (inscrcourse.TypeInscrCourse != InscrCourseType.Renovacao)
            {
                ModelState.AddModelError(nameof(InscrCourse.YearCourse), "O Ano do Curso é obrigatório.");
            }
        }

        // Verifica se DateInscr veio vazia ou inválida
        if (ModelState.TryGetValue(nameof(InscrCourse.DateInscr), out var dateState) &&
            dateState.Errors.Any(e => e.ErrorMessage.Contains("is invalid")))
        {
            ModelState.Remove(nameof(InscrCourse.DateInscr));
            ModelState.AddModelError(nameof(InscrCourse.DateInscr), "A Data da Inscrição é obrigatória.");
        }


        ModelState.Remove(nameof(InscrCourse.Enrollment));
        ModelState.Remove(nameof(InscrCourse.SchoolCalendar));
        ModelState.Remove(nameof(InscrCourse.InscUCs));

        await ValidateBusinessRulesAsync(inscrcourse, isEdit: false);

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(inscrcourse);
                await _context.SaveChangesAsync();

                if (inscrcourse.FeePaid)
                {
                    return RedirectToAction(
                        nameof(Details),
                        new
                        {
                            id = inscrcourse.InscrCourseId,
                            successMessage = "Inscrição criada e ativada automaticamente (propina paga)."
                        });
                }

                return RedirectToAction(
                    nameof(Details),
                    new
                    {
                        id = inscrcourse.InscrCourseId,
                        warningMessage = "Inscrição criada com estado 'Pendente'. Passará a 'Ativa' assim que a propina for marcada como paga."
                    });
            }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                ModelState.AddModelError("",
                    "Não foi possível guardar: esta matrícula já possui uma inscrição registada para este calendário escolar.");
            }
        }

        await LoadDropdownsAsync(inscrcourse.EnrollmentId, inscrcourse.SchoolCalendarId, studentSearch);
        ViewBag.StudentSearch = studentSearch;
        return View(inscrcourse);

    }

    // GET: INSCRCOURSES/Edit/5
    [Authorize(Roles = "Admin,Servicos_Academicos")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var inscrCourse = await _context.InscrCourse.FindAsync(id);
        if (inscrCourse == null)
        {
            return View("NotFound");
        }

        await LoadDropdownsAsync(inscrCourse.EnrollmentId, inscrCourse.SchoolCalendarId);
        return View(inscrCourse);

    }

    // POST: INSCRCOURSES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Servicos_Academicos")]
    public async Task<IActionResult> Edit(int? id, [Bind("InscrCourseId,EnrollmentId,Enrollment,SchoolCalendarId,SchoolCalendar,YearCourse,DateInscr,FeePaid,StateInscrCourse,TypeInscrCourse,InscUCs")] InscrCourse inscrcourse)
    {
        // Verifica se YearCourse veio vazio ou inválido
        if (ModelState.TryGetValue(nameof(InscrCourse.YearCourse), out var yearState) &&
            yearState.Errors.Any(e => e.ErrorMessage.Contains("is invalid")))
        {
            ModelState.Remove(nameof(InscrCourse.YearCourse));
            if (inscrcourse.TypeInscrCourse != InscrCourseType.Renovacao)
            {
                ModelState.AddModelError(nameof(InscrCourse.YearCourse), "O Ano do Curso é obrigatório.");
            }
        }

        // Verifica se DateInscr veio vazia ou inválida
        if (ModelState.TryGetValue(nameof(InscrCourse.DateInscr), out var dateState) &&
            dateState.Errors.Any(e => e.ErrorMessage.Contains("is invalid")))
        {
            ModelState.Remove(nameof(InscrCourse.DateInscr));
            ModelState.AddModelError(nameof(InscrCourse.DateInscr), "A Data da Inscrição é obrigatória.");
        }

        if (id != inscrcourse.InscrCourseId)
        {
            return NotFound();
        }

        ModelState.Remove(nameof(InscrCourse.Enrollment));
        ModelState.Remove(nameof(InscrCourse.SchoolCalendar));
        ModelState.Remove(nameof(InscrCourse.InscUCs));

        await ValidateBusinessRulesAsync(inscrcourse, isEdit: true);

        if (ModelState.IsValid)
        {
            try
            {
                // guarda o estado antes da edição para mostrar mensagem personalizada
                var estadoAntes = await _context.InscrCourse
                    .AsNoTracking()
                    .Where(i => i.InscrCourseId == id)
                    .Select(i => i.StateInscrCourse)
                    .FirstOrDefaultAsync();

                _context.Update(inscrcourse);
                await _context.SaveChangesAsync();

                // Mensagem de sucesso personalizada dependendo do estado antes e depois da edição
                var msg = (estadoAntes == InscrCourseState.Pendente && inscrcourse.StateInscrCourse == InscrCourseState.Ativa)
                    ? "Propina confirmada! Estado atualizado automaticamente para 'Ativa'."
                    : "Dados da inscrição atualizados com sucesso.";

                //deppois de guardar redireciona pra pagina detalhes da inscrição
                return RedirectToAction(
                    nameof(Details),
                    new { id = inscrcourse.InscrCourseId, successMessage = msg });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InscrCourseExists(inscrcourse.InscrCourseId))
                {
                    return View("NotFound");
                }
                throw;
            }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                ModelState.AddModelError("",
                    "Não foi possível guardar: já existe outra inscrição para esta matrícula no mesmo calendário escolar.");
            }
        }

        await LoadDropdownsAsync(inscrcourse.EnrollmentId, inscrcourse.SchoolCalendarId);
        return View(inscrcourse);
    }

    // GET: INSCRCOURSES/Delete/5
    [Authorize(Roles = "Admin,Servicos_Academicos")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var inscrCourse = await _context.InscrCourse
            .Include(i => i.Enrollment)
                .ThenInclude(e => e.Student)
            .Include(i => i.Enrollment)
                .ThenInclude(e => e.StudyPlan)
                    .ThenInclude(sp => sp.Course)
            .Include(i => i.SchoolCalendar)
            .Include(i => i.InscUCs)
            .FirstOrDefaultAsync(m => m.InscrCourseId == id);

        if (inscrCourse == null)
        {
            return RedirectToAction(nameof(Index),
                new { warningMessage = "Aviso: A inscrição já tinha sido eliminada por outro utilizador." });
        }

        if (inscrCourse.InscUCs.Any())
        {
            ViewBag.WarningMessage = "Aviso: Esta inscrição possui UCs associadas e não poderá ser eliminada diretamente.";
        }

        return View(inscrCourse);
    }

    // POST: INSCRCOURSES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Servicos_Academicos")]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var inscrCourse = await _context.InscrCourse
             .Include(i => i.InscUCs)
             .FirstOrDefaultAsync(i => i.InscrCourseId == id);

        if (inscrCourse == null)
        {
            return RedirectToAction(nameof(Index),
                new { warningMessage = "Aviso: A inscrição já não existe." });
        }

        if (inscrCourse.InscUCs.Any())
        {
            return RedirectToAction(nameof(Index),
                new { warningMessage = "Aviso: Não é possível eliminar uma inscrição que possui UCs associadas. Cancele a inscrição em alternativa." });
        }

        try
        {
            _context.InscrCourse.Remove(inscrCourse);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return RedirectToAction(nameof(Index),
                new { warningMessage = "Aviso: Não foi possível eliminar a inscrição. Pode estar a ser utilizada noutro registo." });
        }

        return RedirectToAction(nameof(Index),
            new { successMessage = "Inscrição eliminada com sucesso." });
    }


    // =========================================================================
    // MÉTODOS AUXILIARES
    // =========================================================================

    private async Task LoadDropdownsAsync(
        int? selectedEnrollmentId = null,
        int? selectedSchoolCalendarId = null,
        string? studentSearch = null)
    {
        var enrollmentQuery = _context.Enrollment
            .Include(e => e.Student)
            .Include(e => e.StudyPlan)
                .ThenInclude(sp => sp.Course)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(studentSearch))
        {
            var term = studentSearch.Trim();
            enrollmentQuery = enrollmentQuery.Where(e =>
                e.Student.Name.Contains(term) ||
                e.Student.NumStudent.Contains(term));
        }

        var enrollmentsList = await enrollmentQuery
            .OrderBy(e => e.Student.Name)
            .Take(20)
            .Select(e => new
            {
                e.EnrollmentId,
                Label = e.Student.NumStudent + " - " + e.Student.Name + " | " + e.StudyPlan.Course.Name + " (" + e.StudyPlan.Course.Code + ")"
            })
            .ToListAsync();

        var calendarsList = await _context.SchoolCalendar
            .Include(sc => sc.AcademicYear)
            .OrderByDescending(sc => sc.StartDate)
            .Select(sc => new
            {
                sc.SchoolCalendarId,
                Label = (sc.AcademicYear != null
                    ? sc.AcademicYear.StartYear + "/" + sc.AcademicYear.EndYear + " - "
                    : "") + sc.Code +
                    (sc.StartInscrPeriod.HasValue && sc.EndInscrPeriod.HasValue
                        ? " (" + sc.StartInscrPeriod.Value.ToString("dd/MM/yyyy") + " a " + sc.EndInscrPeriod.Value.ToString("dd/MM/yyyy") + ")"
                        : "")
            })
            .ToListAsync();

        ViewBag.EnrollmentId = new SelectList(enrollmentsList, "EnrollmentId", "Label", selectedEnrollmentId);
        ViewBag.SchoolCalendarId = new SelectList(calendarsList, "SchoolCalendarId", "Label", selectedSchoolCalendarId);
    }

    private async Task<int> CalculateYearCourseByEctsAsync(int enrollmentId)
    {
        var enrollment = await _context.Enrollment
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EnrollmentId == enrollmentId);

        if (enrollment == null)
            return 1;

        // Procura os anos do plano de estudos deste aluno, ordenados do mais alto para o mais baixo
        var yearRules = await _context.StudyPlanYear
            .AsNoTracking()
            .Where(spy => spy.StudyPlanId == enrollment.StudyPlanId)
            .OrderByDescending(spy => spy.NumYear)
            .ToListAsync();

        // Encontra o maior NumYear cujo minECTS o aluno já atingiu com o sumECTS
        var matchedYear = yearRules
            .FirstOrDefault(spy => enrollment.SumECTS >= spy.MinECTS);

        return matchedYear?.NumYear ?? 1;
    }

    private async Task ValidateBusinessRulesAsync(InscrCourse inscrCourse, bool isEdit)
    {
        // Verifica existencia de chaves estrangeiras e se a matrícula existe
        var enrollmentExists = await _context.Enrollment
            .AnyAsync(e => e.EnrollmentId == inscrCourse.EnrollmentId);
        //mensagem de erro se a matrícula não existir
        if (!enrollmentExists)
        {
            ModelState.AddModelError(nameof(InscrCourse.EnrollmentId), "A matrícula selecionada não existe.");
        }

        // guarda o calendário escolar para validar dados
        var calendar = await _context.SchoolCalendar
            .FirstOrDefaultAsync(sc => sc.SchoolCalendarId == inscrCourse.SchoolCalendarId);
        //mensagem de erro se o calendário escolar não existir
        if (calendar == null)
        {
            ModelState.AddModelError(nameof(InscrCourse.SchoolCalendarId), "O calendário escolar selecionado não existe.");
            return;
        }

        // uma inscrição é única por matricula e calendario escolar
        // Verificar unicidade (mesma matrícula + mesmo calendário)
        var duplicateExists = await _context.InscrCourse.AnyAsync(ic =>
            ic.EnrollmentId == inscrCourse.EnrollmentId &&
            ic.SchoolCalendarId == inscrCourse.SchoolCalendarId &&
            (!isEdit || ic.InscrCourseId != inscrCourse.InscrCourseId));

        //mensagem de erro se já existir uma inscrição para a mesma matrícula e calendário escolar
        if (duplicateExists)
        {
            ModelState.AddModelError("",
                "Esta matrícula já possui uma inscrição registada para este calendário escolar.");
        }


        if (!isEdit)
        {
            // estado inicial da inscrição
            // estado quando é criada a inscrição, se propina paga -> Ativa, senão -> Pendente
            inscrCourse.StateInscrCourse = inscrCourse.FeePaid
                ? InscrCourseState.Ativa
                : InscrCourseState.Pendente;


            // Regras para renovação de inscrição
            if (inscrCourse.TypeInscrCourse == InscrCourseType.Renovacao)
            {
                // verifica se a data da inscrição tem algum erro de validação (ex.: vazia ou inválida)
                var dateHasError = ModelState.TryGetValue(nameof(InscrCourse.DateInscr), out var dState)
                && dState.Errors.Any();

                // verifica se datas (StartInscrPeriod e EndInscrPeriod) não são NULL
                if (!dateHasError && calendar.StartInscrPeriod.HasValue && calendar.EndInscrPeriod.HasValue)
                {
                    //verifica se data da inscrição está dentro do periodo de renovação do calendario escolar
                    if (inscrCourse.DateInscr < calendar.StartInscrPeriod.Value ||
                        inscrCourse.DateInscr > calendar.EndInscrPeriod.Value)
                    {
                        //mensagem de erro se a data da inscrição não estiver dentro do periodo de renovação do calendario escolar
                        ModelState.AddModelError(
                            nameof(InscrCourse.DateInscr),
                            $"A renovação só é permitida entre {calendar.StartInscrPeriod.Value:dd/MM/yyyy} e {calendar.EndInscrPeriod.Value:dd/MM/yyyy}.");
                    }
                }

                // consulta inscrição anterior do aluno da matricula
                var previousInscr = await _context.InscrCourse
                    .Where(ic => ic.EnrollmentId == inscrCourse.EnrollmentId)
                    .OrderByDescending(ic => ic.YearCourse)
                    .FirstOrDefaultAsync();

                // com base na consulta anterior ferifica 3 situações:
                // 1.se não tem Inscrição Inicial, não pode renovar tem de ser Inscrição Inicial
                if (previousInscr == null)
                {
                    ModelState.AddModelError(
                        nameof(InscrCourse.TypeInscrCourse),
                        "Não existe inscrição anterior para renovar. Selecione 'Inscrição Inicial'.");
                }
                // 2. verifica se a propina da inscrição anterior está paga, caso não esteja
                // não pode renovar, tem de pagar a propina da inscrição anterior primeiro
                else if (!previousInscr.FeePaid)
                {
                    ModelState.AddModelError(
                        "",
                        $"Não é possível renovar: a propina do {previousInscr.YearCourse}.º ano ainda não se encontra paga.");
                }
                else
                // 3. chama função para calcular ano do curso com base no sumECTS da matrícula, se ano do curso não for definido, define automaticamente
                {
                    inscrCourse.YearCourse = await CalculateYearCourseByEctsAsync(inscrCourse.EnrollmentId);
                    ModelState.Remove(nameof(InscrCourse.YearCourse));
                }
            }
            else if (inscrCourse.YearCourse <= 0)
            {
                // define valor do ano curso = 1, se não for renovação e ano do curso não estiver definido
                inscrCourse.YearCourse = 1;
                ModelState.Remove(nameof(InscrCourse.YearCourse));
            }
        }
    }


    // GET: InscrCourse/GetSuggestedYear?enrollmentId=5
    // Retorna o ano do curso sugerido com base no sumECTS da matrícula como
    // uma especie de API, para ser usado via AJAX no formulário de criação de inscrição
    [HttpGet]
    [Authorize(Roles = "Admin,Servicos_Academicos")]
    public async Task<IActionResult> GetSuggestedYear(int enrollmentId)
    {
        // valores default caso não exista matrícula ou não seja encontrada
        if (enrollmentId <= 0)
            return Json(new { year = 1, sumECTS = 0 });

        // consulta a matricula
        var enrollment = await _context.Enrollment
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EnrollmentId == enrollmentId);
        // se não existir registo da matrícula, retorna valores default
        if (enrollment == null)
            return Json(new { year = 1, sumECTS = 0 });

        // chama o metodo auxiliar pra calcular o ano do curso com base no
        // sumECTS da matrícula
        int suggestedYear = await CalculateYearCourseByEctsAsync(enrollmentId);
        // objeto anonimo em C# e serializado para JSON, com o ano do
        // curso sugerido e o sumECTS da matrícula
        return Json(new
        {
            year = suggestedYear,
            sumECTS = enrollment.SumECTS
        });
    }


    //atualiza estados das inscrições automaticamente
    private async Task<int> AtualizarEstadosPorCalendarioAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        int changes = 0;

        // obtem inscrições que estão Pendente, Ativa ou AguardaRenovacao,
        //n~ão preciso das que estão Concluidas, suspensa ou cancelada por incumprimento
        var inscricoes = await _context.InscrCourse
        .Include(i => i.SchoolCalendar)
        .Include(i => i.Enrollment)
        .Where(i =>
            i.StateInscrCourse == InscrCourseState.Pendente ||
            i.StateInscrCourse == InscrCourseState.Ativa ||
            i.StateInscrCourse == InscrCourseState.AguardaRenovacao)
        .ToListAsync();


        if (!inscricoes.Any()) { 
            return 0; 
        }

        // carrega anos dos planos de estudo, sabe-se ects e anos
        var studyPlanYears = await _context.StudyPlanYear
            .AsNoTracking()
            .ToListAsync();

        //carrega calendarios escolares
        var allCalendars = await _context.SchoolCalendar
            .OrderBy(sc => sc.StartDate)
            .ToListAsync();

        foreach (var inscr in inscricoes)
        {

            // Verifica se a inscrição já atingiu o total de ECTS do curso
            var totalEctsCurso = studyPlanYears
            .Where(spy => spy.StudyPlanId == inscr.Enrollment.StudyPlanId)
            .Sum(spy => spy.ECTSTotalYear);


            if (totalEctsCurso > 0 && inscr.Enrollment.SumECTS >= totalEctsCurso)
            {
                //se SumECTS do aluno >= totalEctsCurso, fica concluido
                inscr.StateInscrCourse = InscrCourseState.Concluida;


                if (inscr.Enrollment.StateEnrollment != EnrollmentState.Concluida)
                {
                    //muda estado da matrícula para concluida, se ainda não estiver
                    inscr.Enrollment.StateEnrollment = EnrollmentState.Concluida;
                    //Atualiza a data de graduazação para a ddata de hoje
                    inscr.Enrollment.DateGrad ??= today;
                }

                changes++;
                continue;
            }

            // 1. Pendente + propina paga -> Ativa
            if (inscr.StateInscrCourse == InscrCourseState.Pendente && inscr.FeePaid)
            {
                //inscrição passa a Ativa, quando propina é paga
                inscr.StateInscrCourse = InscrCourseState.Ativa;
                changes++;
                continue;
            }

            // 2. Pendente + passou EndInscrPeriod sem pagar -> CanceladaPorIncumprimento
            if (inscr.StateInscrCourse == InscrCourseState.Pendente &&
                !inscr.FeePaid &&
                inscr.SchoolCalendar.EndInscrPeriod.HasValue &&
                today > inscr.SchoolCalendar.EndInscrPeriod.Value)
            {
                //prazo da inscrição passou e propina não foi paga, inscrição cancelada por incumprimento
                inscr.StateInscrCourse = InscrCourseState.CanceladaPorIncumprimento;
                changes++;
                continue;
            }

            // 3. Ativa + ano letivo terminou -> AguardaRenovacao
            if (inscr.StateInscrCourse == InscrCourseState.Ativa &&
                inscr.SchoolCalendar.EndDate.HasValue &&
                today > inscr.SchoolCalendar.EndDate.Value)
            {
                //ano letivo termina, inscrição fica no estado a aguardar renovação
                inscr.StateInscrCourse = InscrCourseState.AguardaRenovacao;
                changes++;
                continue;
            }

            // 4. AguardaRenovacao + passou o período de renovação do calendário seguinte -> Suspensa
            if (inscr.StateInscrCourse == InscrCourseState.AguardaRenovacao &&
                inscr.SchoolCalendar.EndDate.HasValue)
            {
                // procura o proximo calendario escolar (SchoolCalendar) com base na inscrição que acabou
                var nextCalendar = allCalendars
                    .FirstOrDefault(sc =>
                        sc.StartDate.HasValue &&
                        sc.StartDate.Value > inscr.SchoolCalendar.EndDate.Value);

                // verifica se o periodo de inscrições pra o proximo calendario
                //escolar já passou, e se sim, altera o estado da matricula geral
                //para suspensa
                if (nextCalendar != null &&
                    nextCalendar.EndInscrPeriod.HasValue &&
                    today > nextCalendar.EndInscrPeriod.Value)
                {
                    if(inscr.Enrollment.StateEnrollment == EnrollmentState.Ativa)
                    {
                        //altera estado para suspensa, se ainda não estiver suspensa
                        inscr.Enrollment.StateEnrollment = EnrollmentState.Suspensa;
                        //numero de registos alterados, para guardar no final
                        changes++;
                    }
                }

            }
        }

        if (changes > 0)
        {
            await _context.SaveChangesAsync();
        }

        return changes;
    }

    private bool InscrCourseExists(int? id)
    {
        return _context.InscrCourse.Any(e => e.InscrCourseId == id);
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
    {
        return ex.InnerException is Microsoft.Data.SqlClient.SqlException sql
            && (sql.Number == 2601 || sql.Number == 2627);
    }
}
