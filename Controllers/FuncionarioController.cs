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
    public async Task<IActionResult> Index(int page = 1, string? successMessage = null, string? searchNome = "", int? searchServicoId = null)
    {
        if (successMessage != null)
        {
            ViewBag.SuccessMessage = successMessage;
        }

        var funcionarios = _context.Funcionario.Include(f => f.Servico).AsQueryable();

        // O mesmo campo pesquisa por nome ou por número
        if (!string.IsNullOrWhiteSpace(searchNome))
        {
            var termo = searchNome.Trim();
            bool eNumero = int.TryParse(termo, out int numero);

            funcionarios = funcionarios.Where(f =>
                f.Nome.Contains(termo) || (eNumero && f.NumFuncionario == numero));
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
    public async Task<IActionResult> Create()
    {
        var servicos = _context.ServicoFuncionario.ToList();
        ViewData["ServicoFuncionarioId"] = new SelectList(servicos, "ServicoFuncionarioId", "Nome");

        ViewData["NumFuncionario"] = await ProximoNumeroAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nome,Nif,Email,Telefone,Ativo,CodigoPostal,Localidade,Morada,ServicoFuncionarioId")] Funcionario funcionario)
    {
        var numero = await ProximoNumeroAsync();
        ModelState.Remove(nameof(Funcionario.NumFuncionario));

        if (numero == null)
            ModelState.AddModelError("", "Não há números de funcionário disponíveis.");
        else
            funcionario.NumFuncionario = numero.Value;

        ViewData["NumFuncionario"] = numero;
        await ValidarDuplicadosAsync(funcionario);

        if (ModelState.IsValid)
        {
            // 1. Criar o utilizador (o email é o nome de utilizador)
            var user = new IdentityUser { UserName = funcionario.Email, Email = funcionario.Email };
            var result = await _userManager.CreateAsync(user, PASSWORD_PADRAO);

            if (result.Succeeded)
            {
                try
                {
                    // 2. Atribuir o papel ao utilizador
                    result = await _userManager.AddToRoleAsync(user, "ClienteCantina");

                    if (result.Succeeded)
                    {
                        // 3. Gravar o funcionário
                        _context.Add(funcionario);
                        await _context.SaveChangesAsync();

                        return RedirectToAction(nameof(Details),
                            new { funcionarioid = funcionario.FuncionarioId, successMessage = "Funcionário criado com sucesso." });
                    }

                    await _userManager.DeleteAsync(user);   // o papel falhou
                }
                catch
                {
                    await _userManager.DeleteAsync(user);   // evita utilizador sem funcionário
                    throw;
                }
            }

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
    public async Task<IActionResult> Edit(int id, [Bind("FuncionarioId,Nome,Nif,Email,Telefone,Ativo,NumFuncionario,CodigoPostal,Localidade,Morada,ServicoFuncionarioId")] Funcionario funcionario)
    {
        if (id != funcionario.FuncionarioId)
        {
            return View("NotFound");
        }

        await ValidarDuplicadosAsync(funcionario);

        // Se o email mudou, atualiza também o utilizador
        if (ModelState.IsValid)
        {
            // Email antes da edição
            var emailAntigo = await _context.Funcionario
                .Where(f => f.FuncionarioId == id)
                .Select(f => f.Email)
                .FirstOrDefaultAsync();

            if (emailAntigo != null && emailAntigo != funcionario.Email)
            {
                // Procura o utilizador pelo email antigo
                var user = await _userManager.FindByNameAsync(emailAntigo);
                if (user != null)
                {
                    // O email é também o nome de utilizador
                    user.UserName = funcionario.Email;
                    user.Email = funcionario.Email;

                    // Se falhar, mostra o erro e não grava o funcionário
                    var resultado = await _userManager.UpdateAsync(user);
                    foreach (var erro in resultado.Errors)
                        ModelState.AddModelError(string.Empty, erro.Description);
                }
            }
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(funcionario);

                //ignorar a coluna NumFuncionario na base de dados quando gravo uma edição
                _context.Entry(funcionario).Property(f => f.NumFuncionario).IsModified = false;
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

        // Elimina o funcionário
        _context.Funcionario.Remove(funcionario);
        await _context.SaveChangesAsync();

        // Elimina o utilizador (o nome de utilizador é o email)
        var user = await _userManager.FindByNameAsync(funcionario.Email);
        if (user != null)
        {
            var papeis = await _userManager.GetRolesAsync(user);

            // Mantém o utilizador se tiver outros papéis (ex.: administrador)
            if (papeis.All(p => p == "ClienteCantina"))
            {
                await _userManager.DeleteAsync(user);
            }
        }

        return RedirectToAction(nameof(Index), new { successMessage = "Funcionário eliminado com sucesso." });
    }

    private bool FuncionarioExists(int? funcionarioid)
    {
        return _context.Funcionario.Any(e => e.FuncionarioId == funcionarioid);
    }

    private async Task<int?> ProximoNumeroAsync()
    {
        var usados = (await _context.Funcionario.Select(f => f.NumFuncionario).ToListAsync()).ToHashSet();
        int maior = usados.Where(n => n >= 1000).DefaultIfEmpty(999).Max();
        if (maior < 9999) return maior + 1;

        for (int n = 1000; n <= 9999; n++)
            if (!usados.Contains(n)) return n;

        return null;
    }

    private async Task ValidarDuplicadosAsync(Funcionario f)
    {
        var outros = _context.Funcionario.Where(o => o.FuncionarioId != f.FuncionarioId);

        if (await outros.AnyAsync(o => o.Nif == f.Nif))
            ModelState.AddModelError("Nif", "Já existe um funcionário com este NIF.");
        if (await outros.AnyAsync(o => o.Telefone == f.Telefone))
            ModelState.AddModelError("Telefone", "Já existe um funcionário com este telefone.");
        if (await outros.AnyAsync(o => o.Email == f.Email))
            ModelState.AddModelError("Email", "Já existe um funcionário com este email.");
    }
}