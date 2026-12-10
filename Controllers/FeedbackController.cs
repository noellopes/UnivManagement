using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;

namespace UnivManagement.Controllers
{
    public class FeedbackController : Controller
    {
        private readonly UniversityDbContext _context;

        public FeedbackController(UniversityDbContext context)
        {
            _context = context;
        }

        // GET: Feedback
        public IActionResult Index()
        {
            return RedirectToAction(nameof(IndexDocente));
        }

        // GET: Feedback/IndexDocente
        public async Task<IActionResult> IndexDocente(int? submissaoTrabalhoId)
        {
            var query = _context.Feedback
                .Include(f => f.Docente)
                .Include(f => f.SubmissaoTrabalho)
                    .ThenInclude(s => s!.Trabalho)
                .Include(f => f.SubmissaoTrabalho)
                    .ThenInclude(s => s!.GrupoTrabalho)
                .AsQueryable();

            if (submissaoTrabalhoId.HasValue)
            {
                query = query.Where(f => f.SubmissaoTrabalhoId == submissaoTrabalhoId.Value);
                ViewBag.SubmissaoFiltradaId = submissaoTrabalhoId.Value;
            }

            var feedbacks = await query.ToListAsync();
            return View(feedbacks);
        }

        // GET: Feedback/IndexAluno
        public async Task<IActionResult> IndexAluno()
        {
            var feedbacks = await _context.Feedback
                .Include(f => f.Docente)
                .Include(f => f.SubmissaoTrabalho)
                    .ThenInclude(s => s!.Trabalho)
                .ToListAsync();

            return View(feedbacks);
        }

        // GET: Feedback/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feedback = await _context.Feedback
                .Include(f => f.Docente)
                .Include(f => f.SubmissaoTrabalho)
                    .ThenInclude(s => s!.Trabalho)
                .Include(f => f.SubmissaoTrabalho)
                    .ThenInclude(s => s!.GrupoTrabalho)
                .FirstOrDefaultAsync(m => m.FeedbackId == id);

            if (feedback == null)
            {
                return NotFound();
            }

            return View(feedback);
        }

        // GET: Feedback/DetailsAluno/5
        public async Task<IActionResult> DetailsAluno(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feedback = await _context.Feedback
                .Include(f => f.Docente)
                .Include(f => f.SubmissaoTrabalho)
                    .ThenInclude(s => s!.Trabalho)
                .FirstOrDefaultAsync(m => m.FeedbackId == id);

            if (feedback == null)
            {
                return NotFound();
            }

            return View(feedback);
        }

        // GET: Feedback/Create
        public async Task<IActionResult> Create(int? submissaoTrabalhoId)
        {
            await CarregarContextoSubmissaoAsync(submissaoTrabalhoId);
            PreencherListas(submissaoEscolhida: submissaoTrabalhoId);

            var model = new Feedback
            {
                SubmissaoTrabalhoId = submissaoTrabalhoId ?? 0,
                DataFeedback = DateTime.Today,
                Descricao = string.Empty
            };

            return View(model);
        }

        // POST: Feedback/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FeedbackId,SubmissaoTrabalhoId,DocenteId,DataFeedback,Descricao,Nota")] Feedback feedback)
        {
            // 1. Verificar se a submissão existe na base de dados
            var submissaoExiste = await _context.Set<SubmissaoTrabalho>()
                .AnyAsync(s => s.SubmissaoTrabalhoId == feedback.SubmissaoTrabalhoId);

            if (!submissaoExiste)
            {
                ModelState.AddModelError("SubmissaoTrabalhoId", "A submissão selecionada não existe.");
            }

            // 2. Verificar se o docente existe na base de dados
            var docenteExiste = await _context.Set<Docente>()
                .AnyAsync(d => d.DocenteId == feedback.DocenteId);

            if (!docenteExiste)
            {
                ModelState.AddModelError("DocenteId", "O docente selecionado não é válido.");
            }

            // 3. Evitar avaliações duplicadas do mesmo docente para a mesma submissão
            if (submissaoExiste && docenteExiste)
            {
                var jaAvaliado = await _context.Feedback.AnyAsync(f =>
                    f.SubmissaoTrabalhoId == feedback.SubmissaoTrabalhoId &&
                    f.DocenteId == feedback.DocenteId);

                if (jaAvaliado)
                {
                    ModelState.AddModelError(string.Empty, "Este docente já atribuiu feedback a esta submissão. Pode editar o registo existente na lista.");
                }
            }

            // 4. Garantir data do servidor
            feedback.DataFeedback = DateTime.Today;

            if (ModelState.IsValid)
            {
                _context.Add(feedback);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(IndexDocente));
            }

            await CarregarContextoSubmissaoAsync(feedback.SubmissaoTrabalhoId > 0 ? feedback.SubmissaoTrabalhoId : null);
            PreencherListas(feedback.DocenteId, feedback.SubmissaoTrabalhoId);
            return View(feedback);
        }

        // GET: Feedback/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feedback = await _context.Feedback.FindAsync(id);
            if (feedback == null)
            {
                return NotFound();
            }

            await CarregarContextoSubmissaoAsync(feedback.SubmissaoTrabalhoId);
            PreencherListas(feedback.DocenteId, feedback.SubmissaoTrabalhoId);
            return View(feedback);
        }

        // POST: Feedback/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FeedbackId,SubmissaoTrabalhoId,DocenteId,DataFeedback,Descricao,Nota")] Feedback feedback)
        {
            if (id != feedback.FeedbackId)
            {
                return NotFound();
            }

            var submissaoExiste = await _context.Set<SubmissaoTrabalho>()
                .AnyAsync(s => s.SubmissaoTrabalhoId == feedback.SubmissaoTrabalhoId);
            if (!submissaoExiste)
            {
                ModelState.AddModelError("SubmissaoTrabalhoId", "A submissão selecionada não existe.");
            }

            var docenteExiste = await _context.Set<Docente>()
                .AnyAsync(d => d.DocenteId == feedback.DocenteId);
            if (!docenteExiste)
            {
                ModelState.AddModelError("DocenteId", "O docente selecionado não é válido.");
            }

            if (submissaoExiste && docenteExiste)
            {
                var duplicado = await _context.Feedback.AnyAsync(f =>
                    f.FeedbackId != feedback.FeedbackId &&
                    f.SubmissaoTrabalhoId == feedback.SubmissaoTrabalhoId &&
                    f.DocenteId == feedback.DocenteId);

                if (duplicado)
                {
                    ModelState.AddModelError(string.Empty, "Já existe outro feedback deste docente para esta submissão.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(feedback);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FeedbackExists(feedback.FeedbackId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(IndexDocente));
            }

            await CarregarContextoSubmissaoAsync(feedback.SubmissaoTrabalhoId);
            PreencherListas(feedback.DocenteId, feedback.SubmissaoTrabalhoId);
            return View(feedback);
        }

        // GET: Feedback/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feedback = await _context.Feedback
                .Include(f => f.Docente)
                .Include(f => f.SubmissaoTrabalho)
                    .ThenInclude(s => s!.Trabalho)
                .FirstOrDefaultAsync(m => m.FeedbackId == id);

            if (feedback == null)
            {
                return NotFound();
            }

            return View(feedback);
        }

        // POST: Feedback/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var feedback = await _context.Feedback.FindAsync(id);
            if (feedback != null)
            {
                _context.Feedback.Remove(feedback);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(IndexDocente));
        }

        private bool FeedbackExists(int id)
        {
            return _context.Feedback.Any(e => e.FeedbackId == id);
        }

        private async Task CarregarContextoSubmissaoAsync(int? submissaoTrabalhoId)
        {
            if (!submissaoTrabalhoId.HasValue || submissaoTrabalhoId.Value <= 0)
            {
                return;
            }

            var submissao = await _context.Set<SubmissaoTrabalho>()
                .Include(s => s.Trabalho)
                .Include(s => s.GrupoTrabalho)
                .FirstOrDefaultAsync(s => s.SubmissaoTrabalhoId == submissaoTrabalhoId.Value);

            if (submissao != null)
            {
                ViewBag.SubmissaoSelecionada = submissao;

                var feedbackExistente = await _context.Feedback
                    .Include(f => f.Docente)
                    .FirstOrDefaultAsync(f => f.SubmissaoTrabalhoId == submissao.SubmissaoTrabalhoId);

                ViewBag.FeedbackExistente = feedbackExistente;
            }
        }

        private void PreencherListas(int? docenteEscolhido = null, int? submissaoEscolhida = null)
        {
            ViewBag.Docentes = new SelectList(_context.Set<Docente>(), "DocenteId", "Nome", docenteEscolhido);

            var submissoes = _context.Set<SubmissaoTrabalho>()
                .Include(s => s.Trabalho)
                .Include(s => s.GrupoTrabalho)
                .Select(s => new
                {
                    s.SubmissaoTrabalhoId,
                    Texto = (s.Trabalho != null ? s.Trabalho.Titulo : s.CaminhoFicheiro)
                            + " — Aluno: " + s.StudentId
                            + (s.GrupoTrabalho != null ? " (" + s.GrupoTrabalho.Nome + ")" : "")
                })
                .ToList();

            ViewBag.Submissoes = new SelectList(submissoes, "SubmissaoTrabalhoId", "Texto", submissaoEscolhida);
        }
    }
}