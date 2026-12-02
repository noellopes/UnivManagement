using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Models;
using UnivManagement.Data;
using UnivManagement.Models.AcademicManagement;

public class SubmissaoTrabalhoController : Controller
{
    private readonly UniversityDbContext _context;

    public SubmissaoTrabalhoController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: SubmissaoTrabalho
    public async Task<IActionResult> Index()
    {
        var submissoes = await _context.SubmissoesTrabalho
            .Include(s => s.Trabalho)
            .Include(s => s.Student)
            .Include(s => s.GrupoTrabalho)
            .ToListAsync();

        return View(submissoes);
    }

    // GET: SubmissaoTrabalho/IndexDocente
    public async Task<IActionResult> IndexDocente(
        int? ucId,
        int? trabalhoId)
    {
        // Consultar as submissões realizadas
        var submissoes = _context.SubmissoesTrabalho
            .Include(s => s.Trabalho)
                .ThenInclude(t => t!.UC)
            .Include(s => s.Student)
            .Include(s => s.GrupoTrabalho)
            .AsQueryable();

        // Filtrar por Unidade Curricular
        if (ucId.HasValue)
        {
            submissoes = submissoes.Where(s =>
                s.Trabalho != null &&
                s.Trabalho.UcId == ucId.Value);
        }

        // Filtrar por Trabalho
        if (trabalhoId.HasValue)
        {
            submissoes = submissoes.Where(s =>
                s.TrabalhoId == trabalhoId.Value);
        }

        // Preparar lista de UCs
        ViewBag.UnidadesCurriculares = new SelectList(
            await _context.UC
                .OrderBy(u => u.Name)
                .ToListAsync(),
            "UcId",
            "Name",
            ucId
        );

        // Preparar lista de trabalhos
        var trabalhosQuery = _context.Trabalhos.AsQueryable();

        if (ucId.HasValue)
        {
            trabalhosQuery = trabalhosQuery.Where(t =>
                t.UcId == ucId.Value);
        }

        ViewBag.TrabalhosFiltro = new SelectList(
            await trabalhosQuery
                .OrderBy(t => t.Titulo)
                .ToListAsync(),
            "TrabalhoId",
            "Titulo",
            trabalhoId
        );

        ViewBag.UcId = ucId;
        ViewBag.TrabalhoId = trabalhoId;

        return View(await submissoes
            .OrderByDescending(s => s.DataEntrega)
            .ToListAsync());
    }

    // GET: SubmissaoTrabalho/IndexAluno
    public async Task<IActionResult> IndexAluno(
        int? studentId,
        int? ucId,
        string estado = "Todos")
    {
        // Se ainda não foi escolhido um aluno,
        // apresentar a seleção temporária para testes
        if (!studentId.HasValue)
        {
            ViewBag.AlunosTeste = new SelectList(
                await _context.Student
                    .OrderBy(a => a.StudentId)
                    .ToListAsync(),
                "StudentId",
                "StudentId"
            );

            ViewBag.Trabalhos = new List<Trabalho>();
            ViewBag.StudentId = null;
            ViewBag.UcId = null;
            ViewBag.Estado = "Todos";

            ViewBag.UnidadesCurriculares = new SelectList(
                new List<UC>(),
                "UcId",
                "Name"
            );

            return View(new List<SubmissaoTrabalho>());
        }

        // Verificar se o aluno escolhido existe
        bool alunoExiste = await _context.Student
            .AnyAsync(a => a.StudentId == studentId.Value);

        if (!alunoExiste)
        {
            return NotFound();
        }

        // Encontrar as inscrições ativas do aluno no curso
        var inscricoesCurso = _context.Set<InscrCourse>()
            .Where(i => i.StudentId == studentId.Value
                     && i.StateInscr == "ONGOING");

        // Encontrar as UCs em que o aluno está inscrito
        var ucIds = _context.Set<InscrUC>()
            .Where(i => i.StateInscr == "ONGOING"
                     && inscricoesCurso.Any(c =>
                         c.InscrCourseId == i.InscrCourseId
                         && c.AcademicYearId == i.AcademicYearId))
            .Select(i => i.UcId)
            .Distinct();

        // Procurar trabalhos dessas UCs
        var trabalhosQuery = _context.Trabalhos
            .Include(t => t.UC)
            .Where(t => ucIds.Contains(t.UcId));

        // Preparar lista de UCs para o filtro
        var unidadesCurriculares = await _context.UC
            .Where(u => ucIds.Contains(u.UcId))
            .OrderBy(u => u.Name)
            .ToListAsync();

        ViewBag.UnidadesCurriculares = new SelectList(
            unidadesCurriculares,
            "UcId",
            "Name",
            ucId
        );

        // Filtrar por Unidade Curricular
        if (ucId.HasValue)
        {
            trabalhosQuery = trabalhosQuery
                .Where(t => t.UcId == ucId.Value);
        }

        var trabalhos = await trabalhosQuery
            .OrderBy(t => t.DataLimite)
            .ToListAsync();

        // Obter submissões realizadas pelo aluno
        var submissoes = await _context.SubmissoesTrabalho
            .Include(s => s.Trabalho)
            .Include(s => s.Student)
            .Include(s => s.GrupoTrabalho)
            .Where(s => s.StudentId == studentId.Value)
            .ToListAsync();

        // Identificar os trabalhos já submetidos
        var trabalhosSubmetidos = submissoes
            .Select(s => s.TrabalhoId)
            .ToHashSet();

        // Filtrar por estado de entrega
        if (estado == "PorEntregar")
        {
            trabalhos = trabalhos
                .Where(t => !trabalhosSubmetidos.Contains(t.TrabalhoId))
                .ToList();
        }
        else if (estado == "Submetidos")
        {
            trabalhos = trabalhos
                .Where(t => trabalhosSubmetidos.Contains(t.TrabalhoId))
                .ToList();
        }

        // Enviar os dados para a View
        ViewBag.Trabalhos = trabalhos;
        ViewBag.StudentId = studentId.Value;
        ViewBag.UcId = ucId;
        ViewBag.Estado = estado;

        return View(submissoes);
    }

    // GET: SubmissaoTrabalho/DetailsDocente/5
    public async Task<IActionResult> DetailsDocente(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var submissao = await _context.SubmissoesTrabalho
            .Include(s => s.Trabalho)
            .Include(s => s.Student)
            .Include(s => s.GrupoTrabalho)
            .FirstOrDefaultAsync(s =>
                s.SubmissaoTrabalhoId == id);

        if (submissao == null)
        {
            return NotFound();
        }

        return View(submissao);
    }

    // GET: SubmissaoTrabalho/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var submissao = await _context.SubmissoesTrabalho
            .Include(s => s.Trabalho)
            .Include(s => s.Student)
            .Include(s => s.GrupoTrabalho)
            .FirstOrDefaultAsync(s =>
                s.SubmissaoTrabalhoId == id);

        if (submissao == null)
        {
            return NotFound();
        }

        return View(submissao);
    }

    // GET: SubmissaoTrabalho/Create
    public async Task<IActionResult> Create(
        int? trabalhoId,
        int? studentId)
    {
        if (!trabalhoId.HasValue || !studentId.HasValue)
        {
            return BadRequest(
                "É necessário indicar o trabalho e o aluno.");
        }

        var trabalho = await _context.Trabalhos
            .Include(t => t.UC)
            .FirstOrDefaultAsync(t =>
                t.TrabalhoId == trabalhoId.Value);

        if (trabalho == null)
        {
            return NotFound();
        }

        // Confirmar que o aluno existe
        bool alunoExiste = await _context.Student
            .AnyAsync(a => a.StudentId == studentId.Value);

        if (!alunoExiste)
        {
            return NotFound();
        }

        // Confirmar inscrição do aluno na UC
        bool inscritoNaUc = await (
            from inscricaoCurso in _context.Set<InscrCourse>()
            join inscricaoUc in _context.Set<InscrUC>()
                on inscricaoCurso.InscrCourseId
                equals inscricaoUc.InscrCourseId
            where inscricaoCurso.StudentId == studentId.Value
                && inscricaoCurso.AcademicYearId
                    == inscricaoUc.AcademicYearId
                && inscricaoCurso.StateInscr == "ONGOING"
                && inscricaoUc.StateInscr == "ONGOING"
                && inscricaoUc.UcId == trabalho.UcId
            select inscricaoUc.InscrUCId
        ).AnyAsync();

        if (!inscritoNaUc)
        {
            return BadRequest(
                "O aluno não está inscrito na UC deste trabalho.");
        }

        // Impedir submissão duplicada
        bool jaSubmetido = await _context.SubmissoesTrabalho
            .AnyAsync(s =>
                s.TrabalhoId == trabalhoId.Value &&
                s.StudentId == studentId.Value);

        if (jaSubmetido)
        {
            return RedirectToAction(
                nameof(IndexAluno),
                new { studentId = studentId.Value }
            );
        }

        ViewBag.TrabalhoTitulo = trabalho.Titulo;
        ViewBag.UcNome = trabalho.UC?.Name;

        var submissao = new SubmissaoTrabalho
        {
            TrabalhoId = trabalho.TrabalhoId,
            StudentId = studentId.Value,
            GrupoTrabalhoId = null,
            DataEntrega = DateTime.Now,
            CaminhoFicheiro = null
        };

        return View(submissao);
    }

    // POST: SubmissaoTrabalho/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("TrabalhoId,StudentId")]
        SubmissaoTrabalho submissao)
    {
        var trabalho = await _context.Trabalhos
            .Include(t => t.UC)
            .FirstOrDefaultAsync(t =>
                t.TrabalhoId == submissao.TrabalhoId);

        if (trabalho == null)
        {
            return NotFound();
        }

        // Confirmar que o aluno existe
        bool alunoExiste = await _context.Student
            .AnyAsync(a =>
                a.StudentId == submissao.StudentId);

        if (!alunoExiste)
        {
            return NotFound();
        }

        // Confirmar inscrição na UC
        bool inscritoNaUc = await (
            from inscricaoCurso in _context.Set<InscrCourse>()
            join inscricaoUc in _context.Set<InscrUC>()
                on inscricaoCurso.InscrCourseId
                equals inscricaoUc.InscrCourseId
            where inscricaoCurso.StudentId == submissao.StudentId
                && inscricaoCurso.AcademicYearId
                    == inscricaoUc.AcademicYearId
                && inscricaoCurso.StateInscr == "ONGOING"
                && inscricaoUc.StateInscr == "ONGOING"
                && inscricaoUc.UcId == trabalho.UcId
            select inscricaoUc.InscrUCId
        ).AnyAsync();

        if (!inscritoNaUc)
        {
            return BadRequest(
                "O aluno não está inscrito na UC deste trabalho.");
        }

        // Impedir submissão duplicada
        bool jaSubmetido = await _context.SubmissoesTrabalho
            .AnyAsync(s =>
                s.TrabalhoId == submissao.TrabalhoId &&
                s.StudentId == submissao.StudentId);

        if (jaSubmetido)
        {
            ModelState.AddModelError(
                "",
                "Este trabalho já foi submetido por este aluno."
            );
        }

        // Definir os dados automaticamente
        submissao.DataEntrega = DateTime.Now;
        submissao.CaminhoFicheiro = null;
        submissao.GrupoTrabalhoId = null;

        if (ModelState.IsValid)
        {
            _context.SubmissoesTrabalho.Add(submissao);
            await _context.SaveChangesAsync();

            return RedirectToAction(
                nameof(IndexAluno),
                new { studentId = submissao.StudentId }
            );
        }

        ViewBag.TrabalhoTitulo = trabalho.Titulo;
        ViewBag.UcNome = trabalho.UC?.Name;

        return View(submissao);
    }

    // GET: SubmissaoTrabalho/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var submissao = await _context.SubmissoesTrabalho
            .FindAsync(id);

        if (submissao == null)
        {
            return NotFound();
        }

        PreencherListas(
            submissao.TrabalhoId,
            submissao.StudentId,
            submissao.GrupoTrabalhoId
        );

        return View(submissao);
    }

    // POST: SubmissaoTrabalho/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("SubmissaoTrabalhoId,TrabalhoId,StudentId,GrupoTrabalhoId,DataEntrega,CaminhoFicheiro")]
        SubmissaoTrabalho submissao)
    {
        if (id != submissao.SubmissaoTrabalhoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.SubmissoesTrabalho.Update(submissao);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SubmissaoTrabalhoExists(
                    submissao.SubmissaoTrabalhoId))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(
                nameof(IndexAluno),
                new { studentId = submissao.StudentId }
            );
        }

        PreencherListas(
            submissao.TrabalhoId,
            submissao.StudentId,
            submissao.GrupoTrabalhoId
        );

        return View(submissao);
    }

    // GET: SubmissaoTrabalho/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var submissao = await _context.SubmissoesTrabalho
            .Include(s => s.Trabalho)
            .Include(s => s.Student)
            .Include(s => s.GrupoTrabalho)
            .FirstOrDefaultAsync(s =>
                s.SubmissaoTrabalhoId == id);

        if (submissao == null)
        {
            return NotFound();
        }

        return View(submissao);
    }

    // POST: SubmissaoTrabalho/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var submissao = await _context.SubmissoesTrabalho
            .FindAsync(id);

        if (submissao != null)
        {
            _context.SubmissoesTrabalho.Remove(submissao);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(IndexAluno));
    }

    // Preencher as listas dos formulários
    private void PreencherListas(
        int? trabalhoId = null,
        int? studentId = null,
        int? grupoTrabalhoId = null)
    {
        ViewBag.Trabalhos = new SelectList(
            _context.Trabalhos,
            "TrabalhoId",
            "Titulo",
            trabalhoId
        );

        ViewBag.Alunos = new SelectList(
            _context.Student,
            "StudentId",
            "StudentId",
            studentId
        );

        ViewBag.Grupos = new SelectList(
            _context.Set<GrupoTrabalho>(),
            "GrupoTrabalhoId",
            "Nome",
            grupoTrabalhoId
        );
    }

    // Verificar se uma submissão existe
    private bool SubmissaoTrabalhoExists(int id)
    {
        return _context.SubmissoesTrabalho
            .Any(s => s.SubmissaoTrabalhoId == id);
    }
}
