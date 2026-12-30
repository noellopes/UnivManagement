using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;
using UnivManagement.ViewModels;

    
[Authorize(Roles = "AdminCantina")]
public class FuncionarioController : Controller
{
    
    private readonly UniversityDbContext _context;
    private const string PASSWORD_PADRAO = "Secret123!";
    private readonly UserManager<IdentityUser> _userManager;

    public FuncionarioController(UniversityDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;

    }

    // GET: FUNCIONARIOS
    public async Task<IActionResult> Index(int page = 1,string? successMessage = null, string? searchNome = "", int? searchServicoId = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        var funcionarios = _context.Funcionario.Include(f => f.Servico).AsQueryable();

        if (!string.IsNullOrEmpty(searchNome))
        {
            funcionarios = funcionarios.Where(f => f.Nome.Contains(searchNome));
        }

        if (searchServicoId != null)
        {
            funcionarios = funcionarios.Where(f => f.ServicoFuncionarioId == searchServicoId);
        }

        ViewBag.Servicos = new SelectList(_context.ServicoFuncionario,
            "ServicoFuncionarioId", "Nome", searchServicoId);
        ViewBag.SearchNome = searchNome;

        var queryOptions = await QueryOptions<Funcionario>.CreateAsync(funcionarios, page);
        return View(queryOptions);
    }

    // GET: FUNCIONARIOS/Details/5
    [HttpGet("/Funcionario/Details/{funcionarioid}")]
    public async Task<IActionResult> Details(int? funcionarioid, string? successMessage = null)
    {
        if (funcionarioid == null)
        {
            return View("NotFound");
        }

        var funcionario = await _context.Funcionario
            .Include(f => f.Servico)
            .FirstOrDefaultAsync(m => m.FuncionarioId == funcionarioid);

        if (funcionario == null)
        {
            return View("NotFound");
        }

        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        return View(funcionario);
    }

    // GET: Funcionarios/Create  <-- ESTAVA EM FALTA!
    public IActionResult Create()
    {
        var servicos = _context.ServicoFuncionario.ToList();
        ViewData["ServicoFuncionarioId"] = new SelectList(servicos, "ServicoFuncionarioId", "Nome");

        return View();
    }

    // POST: Funcionarios/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nome,Nif,Email,Telefone,Ativo,DataAdmissao,Morada,ServicoFuncionarioId")] Funcionario funcionario)
    {
        if (ModelState.IsValid)
        {

            var user = new IdentityUser { UserName = funcionario.Email, Email = funcionario.Email };
            var result = await _userManager.CreateAsync(user, PASSWORD_PADRAO);

            if (result.Succeeded)
            { 

                _context.Add(funcionario);
                await _context.SaveChangesAsync();
                await _userManager.AddToRoleAsync(user, "ClienteCantina");

                return RedirectToAction(
                    nameof(Details),
                    new { funcionarioid = funcionario.FuncionarioId, successMessage = "Funcionário criado com sucesso." }
                );

            }   // fim if (result.Succeeded)

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        var servicos = _context.ServicoFuncionario.ToList();
        ViewData["ServicoFuncionarioId"] = new SelectList(servicos, "ServicoFuncionarioId", "Nome", funcionario.ServicoFuncionarioId);

        return View(funcionario);
    }

    // GET: Funcionarios/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return View("NotFound");
        }

        var funcionario = await _context.Funcionario.FindAsync(id);
        if (funcionario == null)
        {
            return View("NotFound");
        }

        var servicos = _context.ServicoFuncionario.ToList();
        ViewData["ServicoFuncionarioId"] = new SelectList(servicos, "ServicoFuncionarioId", "Nome", funcionario.ServicoFuncionarioId);

        return View(funcionario);
    }

    // POST: Funcionarios/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("FuncionarioId,Nome,Nif,Email,Telefone,Ativo,DataAdmissao,Morada,ServicoFuncionarioId")] Funcionario funcionario)
    {
        if (id != funcionario.FuncionarioId)
        {
            return View("NotFound");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(funcionario);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FuncionarioExists(funcionario.FuncionarioId))
                {
                    return View("NotFound");
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(
                nameof(Details),
                new { funcionarioid = funcionario.FuncionarioId, successMessage = "Os detalhes do funcionário foram atualizados com sucesso." }
            );
        }

        var servicos = _context.ServicoFuncionario.ToList();
        ViewData["ServicoFuncionarioId"] = new SelectList(servicos, "ServicoFuncionarioId", "Nome", funcionario.ServicoFuncionarioId);

        return View(funcionario);
    }

    // GET: FUNCIONARIOS/Delete/5
    [HttpGet("/Funcionario/Delete/{funcionarioid}")]
    public async Task<IActionResult> Delete(int? funcionarioid)
    {
        if (funcionarioid == null)
        {
            return View("NotFound");
        }

        var funcionario = await _context.Funcionario
            .Include(f => f.Servico)
            .FirstOrDefaultAsync(m => m.FuncionarioId == funcionarioid);

        if (funcionario == null)
        {
            // Redireciona para o Index com mensagem de aviso em vez de mostrar erro
            return RedirectToAction(nameof(Index),
                new { successMessage = "O funcionário já tinha sido eliminado por outro utilizador." });
        }

        return View(funcionario);
    }

    // POST: FUNCIONARIOS/Delete/5
    [HttpPost("/Funcionario/Delete/{funcionarioid}"), ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? funcionarioid)
    {
        if (funcionarioid == null)
        {
            return View("NotFound");
        }

        var funcionario = await _context.Funcionario.FindAsync(funcionarioid);

        if (funcionario == null)
        {
            return View("NotFound");
        }

        _context.Funcionario.Remove(funcionario);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { successMessage = "Funcionário eliminado com sucesso." });
        
    }

    private bool FuncionarioExists(int? funcionarioid)
    {
        return _context.Funcionario.Any(e => e.FuncionarioId == funcionarioid);
    }
}