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
    public async Task<IActionResult> IndexDocente()
    {
        var submissoes = await _context.SubmissoesTrabalho
            .Include(s => s.Trabalho)
            .Include(s => s.Student)
            .Include(s => s.GrupoTrabalho)
            .ToListAsync();

        return View(submissoes);
    }

    // GET: SubmissaoTrabalho/IndexAluno
    public async Task<IActionResult> IndexAluno(
        int? studentId,
        int? ucId,
        string estado = "Todos")
    {
        // Nesta fase, o aluno é selecionado para testes.
        // Mais tarde será identificado através do login.
        if (!studentId.HasValue)
        {
            ViewBag.Erro = "É necessário selecionar um aluno para consultar os trabalhos.";
            ViewBag.Trabalhos = new List<Trabalho>();
            ViewBag.StudentId = null;
            ViewBag.UcId = ucId;
            ViewBag.Estado = estado;
            ViewBag.UnidadesCurriculares = new SelectList(
                new List<UC>(), "UcId", "Name");

            return View(new List<SubmissaoTrabalho>());
        }

        // Verificar se o aluno existe
        bool alunoExiste = await _context.Student
            .AnyAsync(a => a.StudentId == studentId.Value);

        if (!alunoExiste)
        {
            return NotFound();
        }

        // Inscrições ativas do aluno no curso
        var inscricoesCurso = _context.Set<InscrCourse>()
            .Where(i => i.StudentId == studentId.Value
                     && i.StateInscr == "ONGOING");

        // UCs em que o aluno está inscrito
        var ucIds = _context.Set<InscrUC>()
            .Where(i => i.StateInscr == "ONGOING"
                     && inscricoesCurso.Any(c =>
                         c.InscrCourseId == i.InscrCourseId
                         && c.AcademicYearId == i.AcademicYearId))
            .Select(i => i.UcId)
            .Distinct();

        // Trabalhos disponíveis nessas UCs
        var trabalhosQuery = _context.Trabalhos
            .Include(t => t.UC)
            .Where(t => ucIds.Contains(t.UcId));

        // Lista de UCs para o filtro
        var unidadesCurriculares = await _context.UC
            .Where(u => ucIds.Contains(u.UcId))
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

        // Submissões realizadas pelo aluno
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

        // Filtrar pelo estado de entrega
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

        // Enviar os dados necessários à View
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
            .FirstOrDefaultAsync(s => s.SubmissaoTrabalhoId == id);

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
            .FirstOrDefaultAsync(s => s.SubmissaoTrabalhoId == id);

        if (submissao == null)
        {
            return NotFound();
        }

        return View(submissao);
    }

    // GET: SubmissaoTrabalho/Create
    public IActionResult Create()
    {
        PreencherListas();
        return View();
    }

    // POST: SubmissaoTrabalho/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("SubmissaoTrabalhoId,TrabalhoId,StudentId,GrupoTrabalhoId,DataEntrega,CaminhoFicheiro")]
        SubmissaoTrabalho submissao)
    {
        if (ModelState.IsValid)
        {
            _context.SubmissoesTrabalho.Add(submissao);
            await _context.SaveChangesAsync();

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

    // GET: SubmissaoTrabalho/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var submissao = await _context.SubmissoesTrabalho.FindAsync(id);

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
                if (!SubmissaoTrabalhoExists(submissao.SubmissaoTrabalhoId))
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
            .FirstOrDefaultAsync(s => s.SubmissaoTrabalhoId == id);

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
        var submissao = await _context.SubmissoesTrabalho.FindAsync(id);

        if (submissao != null)
        {
            _context.SubmissoesTrabalho.Remove(submissao);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(IndexAluno));
    }

    // Preenche as listas dos formulários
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

    // Verifica se a submissão existe
    private bool SubmissaoTrabalhoExists(int id)
    {
        return _context.SubmissoesTrabalho
            .Any(s => s.SubmissaoTrabalhoId == id);
    }
}
