
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Models;
using UnivManagement.Models.AcademicManagement;
using UnivManagement.Data;

public class NotasController : Controller
{
    private readonly UniversityDbContext _context;

    public NotasController(UniversityDbContext context)
    {
        _context = context;
    }

    // GET: Notas
    public async Task<IActionResult> Index(int? ucId)
    {
        if (ucId == null || ucId == 0)
        {
            ViewBag.UcId = 0;
            ViewBag.ListaUcs = ListaDasUcs();
            return View(new List<Nota>());
        }

        if (!UcExiste(ucId.Value))
        {
            return RedirectToAction(nameof(Index));
        }

        var avaliacoesDaUc = _context.AvaliacoesUC
            .Where(a => a.UcId == ucId)
            .Select(a => a.AvaliacaoUCId)
            .ToList();

        var inscricoesDaUc = _context.InscrUC
            .Where(i => i.UcId == ucId)
            .Select(i => i.InscrUCId)
            .ToList();

        var notas = await _context.Notas
            .Include(n => n.InscrUC)
            .Where(n => avaliacoesDaUc.Contains(n.AvaliacaoUCId) || inscricoesDaUc.Contains(n.InscrUcId))
            .ToListAsync();

        ViewBag.UcId = ucId.Value;
        ViewBag.NomeUc = NomeDaUc(ucId.Value);
        ViewBag.NomesAlunos = notas.ToDictionary(
            n => n.NotaId,
            n => NomeDoAluno(n.InscrUC));
        ViewBag.TiposAvaliacao = notas.ToDictionary(
            n => n.NotaId,
            n => TipoDaAvaliacao(n.AvaliacaoUCId));

        var epocaIds = _context.AvaliacoesUC
            .Where(a => a.UcId == ucId)
            .OrderBy(a => a.Data)
            .Select(a => a.AvaliacaoUCId)
            .ToList();

        var grupos = new List<GrupoNotas>();

        foreach (var epocaId in epocaIds)
        {
            grupos.Add(new GrupoNotas
            {
                Titulo = TipoDaAvaliacao(epocaId),
                Notas = notas.Where(n => n.AvaliacaoUCId == epocaId).ToList()
            });
        }

        ViewBag.Grupos = grupos;

        return View(notas);
    }

    // GET: Notas/IndexAluno
    public async Task<IActionResult> IndexAluno(int? ucId)
    {
        if (ucId == null || ucId == 0)
        {
            ViewBag.UcId = 0;
            ViewBag.ListaUcs = ListaDasUcs();
            return View(new List<Nota>());
        }

        if (!UcExiste(ucId.Value))
        {
            return RedirectToAction(nameof(IndexAluno));
        }

        var avaliacoesDaUc = _context.AvaliacoesUC
            .Where(a => a.UcId == ucId)
            .Select(a => a.AvaliacaoUCId)
            .ToList();

        var inscricoesDaUc = _context.InscrUC
            .Where(i => i.UcId == ucId)
            .Select(i => i.InscrUCId)
            .ToList();

        var notas = await _context.Notas
            .Include(n => n.InscrUC)
            .Where(n => avaliacoesDaUc.Contains(n.AvaliacaoUCId) || inscricoesDaUc.Contains(n.InscrUcId))
            .ToListAsync();

        ViewBag.UcId = ucId.Value;
        ViewBag.NomeUc = NomeDaUc(ucId.Value);
        ViewBag.NomesAlunos = notas.ToDictionary(
            n => n.NotaId,
            n => NomeDoAluno(n.InscrUC));
        ViewBag.TiposAvaliacao = notas.ToDictionary(
            n => n.NotaId,
            n => TipoDaAvaliacao(n.AvaliacaoUCId));

        return View(notas);
    }

    // GET: Notas/Details/5
    public async Task<IActionResult> Details(int? id, int? ucId)
    {
        if (ucId == null || ucId == 0 || !UcExiste(ucId.Value))
        {
            return RedirectToAction(nameof(Index));
        }

        if (id == null)
        {
            return NotFound();
        }

        var nota = await _context.Notas
            .Include(n => n.InscrUC)
            .FirstOrDefaultAsync(n => n.NotaId == id);

        if (nota == null)
        {
            return NotFound();
        }

        ViewBag.UcId = ucId.Value;
        ViewBag.NomeUc = NomeDaUc(ucId.Value);
        ViewBag.NomeAluno = NomeDoAluno(nota.InscrUC);
        ViewBag.TipoAvaliacao = TipoDaAvaliacao(nota.AvaliacaoUCId);
        return View(nota);
    }

    // GET: Notas/Create
    public IActionResult Create(int? ucId)
    {
        if (ucId == null || ucId == 0 || !UcExiste(ucId.Value))
        {
            return RedirectToAction(nameof(Index));
        }

        PreencherListas(ucId.Value);
        return View();
    }

    // POST: Notas/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Valor")] Nota novaNota, int TipoAvaliacaoId, int StudentId, int? ucId)
    {
        if (ucId == null || ucId == 0 || !UcExiste(ucId.Value))
        {
            return RedirectToAction(nameof(Index));
        }

        var ucEscolhida = ucId.Value;

        // Aprovado quando a nota e 9,5 ou mais
        novaNota.Aprovado = novaNota.Valor >= 9.5f;

        novaNota.Data = DateTime.Today;
        ModelState.Remove("Data");
        ModelState.Remove("AvaliacaoUCId");
        ModelState.Remove("InscrUcId");
        ModelState.Remove("ucId");

        // A data da nota nao pode ser antes do dia de hoje
        if (novaNota.Data.Date < DateTime.Today)
        {
            ModelState.AddModelError("Data", "A data da nota não pode ser anterior à data de hoje.");
        }

        LigarAvaliacaoEInscricao(novaNota, TipoAvaliacaoId, StudentId, ucEscolhida);

        // Verificar se o aluno ja tem nota nesta avaliacao
        if (novaNota.AvaliacaoUCId != 0 && novaNota.InscrUcId != 0 &&
            _context.Notas.Any(n => n.AvaliacaoUCId == novaNota.AvaliacaoUCId && n.InscrUcId == novaNota.InscrUcId))
        {
            ModelState.AddModelError("StudentId", "Este aluno já tem uma nota nesta avaliação.");
        }

        if (ModelState.IsValid)
        {
            _context.Notas.Add(novaNota);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { ucId = ucEscolhida });
        }

        PreencherListas(ucEscolhida, TipoAvaliacaoId, StudentId);
        return View(novaNota);
    }

    // GET: Notas/Edit/5
    public async Task<IActionResult> Edit(int? id, int? ucId)
    {
        if (ucId == null || ucId == 0 || !UcExiste(ucId.Value))
        {
            return RedirectToAction(nameof(Index));
        }

        if (id == null)
        {
            return NotFound();
        }

        var nota = await _context.Notas
            .Include(n => n.InscrUC)
            .FirstOrDefaultAsync(n => n.NotaId == id);

        if (nota == null)
        {
            return NotFound();
        }

        var tipoId = TipoAvaliacaoIdDaAvaliacao(nota.AvaliacaoUCId);
        var alunoId = StudentIdDaInscricao(nota.InscrUC);

        PreencherListas(ucId.Value, tipoId, alunoId);
        return View(nota);
    }

    // POST: Notas/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("NotaId,Data,Valor")] Nota notaEditada, int TipoAvaliacaoId, int StudentId, int? ucId)
    {
        if (ucId == null || ucId == 0 || !UcExiste(ucId.Value))
        {
            return RedirectToAction(nameof(Index));
        }

        if (id != notaEditada.NotaId)
        {
            return NotFound();
        }

        var ucEscolhida = ucId.Value;

        // Aprovado quando a nota e 9,5 ou mais
        notaEditada.Aprovado = notaEditada.Valor >= 9.5f;

        ModelState.Remove("AvaliacaoUCId");
        ModelState.Remove("InscrUcId");
        ModelState.Remove("ucId");

        LigarAvaliacaoEInscricao(notaEditada, TipoAvaliacaoId, StudentId, ucEscolhida);

        // Verificar se o aluno ja tem outra nota nesta avaliacao
        if (notaEditada.AvaliacaoUCId != 0 && notaEditada.InscrUcId != 0 &&
            _context.Notas.Any(n => n.AvaliacaoUCId == notaEditada.AvaliacaoUCId && n.InscrUcId == notaEditada.InscrUcId && n.NotaId != notaEditada.NotaId))
        {
            ModelState.AddModelError("StudentId", "Este aluno já tem uma nota nesta avaliação.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Notas.Update(notaEditada);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NotaExiste(notaEditada.NotaId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Index), new { ucId = ucEscolhida });
        }

        PreencherListas(ucEscolhida, TipoAvaliacaoId, StudentId);
        return View(notaEditada);
    }

    // GET: Notas/Delete/5
    public async Task<IActionResult> Delete(int? id, int? ucId)
    {
        if (ucId == null || ucId == 0 || !UcExiste(ucId.Value))
        {
            return RedirectToAction(nameof(Index));
        }

        if (id == null)
        {
            return NotFound();
        }

        var nota = await _context.Notas
            .Include(n => n.InscrUC)
            .FirstOrDefaultAsync(n => n.NotaId == id);

        if (nota == null)
        {
            return NotFound();
        }

        ViewBag.UcId = ucId.Value;
        ViewBag.NomeUc = NomeDaUc(ucId.Value);
        ViewBag.NomeAluno = NomeDoAluno(nota.InscrUC);
        ViewBag.TipoAvaliacao = TipoDaAvaliacao(nota.AvaliacaoUCId);
        return View(nota);
    }

    // POST: Notas/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, int? ucId)
    {
        var nota = await _context.Notas.FindAsync(id);

        if (nota != null)
        {
            _context.Notas.Remove(nota);
            await _context.SaveChangesAsync();
        }

        if (ucId == null || ucId == 0)
        {
            return RedirectToAction(nameof(Index));
        }

        return RedirectToAction(nameof(Index), new { ucId = ucId });
    }

    private bool NotaExiste(int id)
    {
        return _context.Notas.Any(n => n.NotaId == id);
    }

    // Liga o tipo e o aluno a uma avaliacao e a uma inscricao desta UC
    private void LigarAvaliacaoEInscricao(Nota nota, int tipoAvaliacaoId, int studentId, int ucId)
    {
        if (tipoAvaliacaoId == 0)
        {
            ModelState.Remove("TipoAvaliacaoId");
            ModelState.AddModelError("TipoAvaliacaoId", "Por favor, escolha o Tipo de avaliação.");
        }

        if (studentId == 0)
        {
            ModelState.Remove("StudentId");
            ModelState.AddModelError("StudentId", "Por favor, escolha o Aluno.");
        }

        if (tipoAvaliacaoId == 0 || studentId == 0)
        {
            return;
        }

        var avaliacaoUCId = _context.AvaliacoesUC
            .Where(a => a.TipoAvaliacaoId == tipoAvaliacaoId && a.UcId == ucId)
            .Select(a => a.AvaliacaoUCId)
            .FirstOrDefault();

        if (avaliacaoUCId == 0)
        {
            ModelState.AddModelError("TipoAvaliacaoId", "Por favor, escolha o Tipo de avaliação.");
            return;
        }

        var inscricoesCurso = _context.InscrCourse
            .Where(c => c.StudentId == studentId)
            .Select(c => c.InscrCourseId)
            .ToList();

        var inscricao = _context.InscrUC.FirstOrDefault(i => i.UcId == ucId && inscricoesCurso.Contains(i.InscrCourseId));
        if (inscricao == null)
        {
            ModelState.AddModelError("StudentId", "Este aluno não está inscrito nesta UC.");
            return;
        }

        nota.AvaliacaoUCId = avaliacaoUCId;
        nota.InscrUcId = inscricao.InscrUCId;
    }

    private int StudentIdDaInscricao(InscrUC? inscricao)
    {
        if (inscricao == null)
        {
            return 0;
        }

        var inscricaoCurso = _context.InscrCourse.FirstOrDefault(c => c.InscrCourseId == inscricao.InscrCourseId);
        if (inscricaoCurso == null)
        {
            return 0;
        }

        return inscricaoCurso.StudentId;
    }

    private string NomeDoAluno(InscrUC? inscricao)
    {
        if (inscricao == null)
        {
            return "";
        }

        var inscricaoCurso = _context.InscrCourse.FirstOrDefault(c => c.InscrCourseId == inscricao.InscrCourseId);
        var aluno = inscricaoCurso == null ? null : _context.Student.FirstOrDefault(s => s.StudentId == inscricaoCurso.StudentId);

        if (aluno != null)
        {
            return aluno.Name;
        }

        return "Inscrição " + inscricao.InscrUCId;
    }

    // Listas do tipo de avaliacao e dos alunos desta UC
    private void PreencherListas(int ucId, int tipoEscolhido = 0, int alunoEscolhido = 0)
    {
        var tipoIds = _context.AvaliacoesUC
            .Where(a => a.UcId == ucId)
            .Select(a => a.TipoAvaliacaoId)
            .Distinct()
            .ToList();

        var tipos = new List<OpcaoNota>();
        foreach (var tipo in _context.TiposAvaliacao.OrderBy(t => t.TipoProva).ToList())
        {
            if (!tipoIds.Contains(tipo.TipoAvaliacaoId))
            {
                continue;
            }

            tipos.Add(new OpcaoNota
            {
                Id = tipo.TipoAvaliacaoId,
                Texto = tipo.TipoProva
            });
        }

        var alunos = new List<OpcaoNota>();
        var jaVistos = new List<int>();
        var inscricoes = _context.InscrUC.Where(i => i.UcId == ucId).ToList();

        foreach (var inscricao in inscricoes)
        {
            var alunoId = StudentIdDaInscricao(inscricao);
            if (alunoId == 0 || jaVistos.Contains(alunoId))
            {
                continue;
            }

            jaVistos.Add(alunoId);

            var aluno = _context.Student.FirstOrDefault(s => s.StudentId == alunoId);
            if (aluno != null)
            {
                alunos.Add(new OpcaoNota
                {
                    Id = aluno.StudentId,
                    Texto = aluno.Name
                });
            }
        }

        alunos = alunos.OrderBy(a => a.Texto).ToList();

        ViewBag.ListaTipos = tipos;
        ViewBag.ListaAlunos = alunos;
        ViewBag.TipoAvaliacaoId = tipoEscolhido;
        ViewBag.StudentId = alunoEscolhido;
        ViewBag.UcId = ucId;
        ViewBag.NomeUc = NomeDaUc(ucId);
    }

    private List<OpcaoNota> ListaDasUcs()
    {
        return _context.UC
            .OrderBy(u => u.Name)
            .Select(u => new OpcaoNota
            {
                Id = u.UcId,
                Texto = u.Name
            })
            .ToList();
    }

    private bool UcExiste(int ucId)
    {
        return _context.UC.Any(u => u.UcId == ucId);
    }

    private string NomeDaUc(int ucId)
    {
        var nome = _context.UC.Where(u => u.UcId == ucId).Select(u => u.Name).FirstOrDefault();
        if (string.IsNullOrEmpty(nome))
        {
            return "UC " + ucId;
        }

        return nome;
    }


    // Nome da UC da nota, pela inscricao ou pela avaliacao
    private string NomeDaUcDaNota(Nota nota)
    {
        if (nota.InscrUC != null)
        {
            return NomeDaUc(nota.InscrUC.UcId);
        }

        var ucId = _context.AvaliacoesUC
            .Where(a => a.AvaliacaoUCId == nota.AvaliacaoUCId)
            .Select(a => a.UcId)
            .FirstOrDefault();

        if (ucId == 0)
        {
            return "";
        }

        return NomeDaUc(ucId);
    }

    private int TipoAvaliacaoIdDaAvaliacao(int avaliacaoUCId)
    {
        return _context.AvaliacoesUC
            .Where(a => a.AvaliacaoUCId == avaliacaoUCId)
            .Select(a => a.TipoAvaliacaoId)
            .FirstOrDefault();
    }

    private string TipoDaAvaliacao(int avaliacaoUCId)
    {
        var tipoId = TipoAvaliacaoIdDaAvaliacao(avaliacaoUCId);
        if (tipoId == 0)
        {
            return "";
        }

        var tipo = _context.TiposAvaliacao.FirstOrDefault(t => t.TipoAvaliacaoId == tipoId);
        if (tipo != null)
        {
            return tipo.TipoProva;
        }

        return "";
    }
}

public class OpcaoNota
{
    public int Id { get; set; }
    public string Texto { get; set; } = "";
}

public class GrupoNotas
{
    public string Titulo { get; set; } = "";
    public List<Nota> Notas { get; set; } = new List<Nota>();
}
