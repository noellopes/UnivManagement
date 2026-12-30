using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using UnivManagement.Data;
using UnivManagement.Models;
using UnivManagement.ViewModels;

namespace UnivManagement.Controllers
{
    public class DocentesController : Controller
    {
        private readonly UniversityDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DocentesController(
            UniversityDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private IActionResult DocenteNotFound()
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            return View("NotFound");
        }

        // GET: Docentes
        [Authorize(Roles = "Administrador,Docente")]
        public async Task<IActionResult> Index(
            string? searchString,
            int page = 1,
            int pageSize = 10,
            string? successMessage = null)
        {
            if (successMessage != null)
            {
                ViewBag.SuccessMessage = successMessage;
                TempData["MensagemSucesso"] = successMessage;
            }

            ViewData["CurrentFilter"] = searchString;

            var query = _context.Docentes
                .Include(d => d.Departamento)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                string termo = searchString.Trim().ToLower();
                query = query.Where(d =>
                    (d.Nome != null && d.Nome.ToLower().Contains(termo)) ||
                    d.NumDocente.ToString().Contains(termo));
            }

            query = query.OrderBy(d => d.NumDocente);

            var model = await QueryOptions<Docente>.CreateAsync(query, page, pageSize);
            return View(model);
        }

        // GET: Docentes/Details/5
        [Authorize(Roles = "Administrador,Docente")]
        public async Task<IActionResult> Details(int? id, string? successMessage = null)
        {
            if (id == null)
                return DocenteNotFound();

            var docente = await _context.Docentes
                .Include(d => d.Departamento)
                .FirstOrDefaultAsync(m => m.DocenteId == id);

            if (docente == null)
                return DocenteNotFound();

            if (successMessage != null)
            {
                ViewBag.SuccessMessage = successMessage;
            }

            return View(docente);
        }

        // GET: Docentes/Dashboard
        [Authorize(Roles = "Docente")]
        public async Task<IActionResult> Dashboard()
        {
            var utilizador = await _userManager.GetUserAsync(User);
            if (utilizador == null || string.IsNullOrEmpty(utilizador.Email))
                return Challenge();

            var docente = await _context.Docentes
                .Include(d => d.Departamento)
                .FirstOrDefaultAsync(d =>
                    d.Email != null &&
                    d.Email.ToLower() == utilizador.Email.ToLower());

            if (docente == null || !docente.Ativo)
                return View("NotFound");

            return View(docente);
        }

        // GET: Docentes/Create
        [Authorize(Roles = "Administrador")]
        public IActionResult Create()
        {
            PopularDepartamentosDropDown();
            return View();
        }

        // POST: Docentes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create(
            [Bind("DocenteId,NumDocente,Nome,Nif,Email,Telefone,Ativo,DataAdmissao,DepartamentoId")]
            Docente docente,
            string? MoradaRua,
            string? CodigoPostal,
            string? Localidade)
        {
            ViewData["MoradaRua"] = MoradaRua;
            ViewData["CodigoPostal"] = CodigoPostal;
            ViewData["Localidade"] = Localidade;

            docente.Morada = ConstruirMorada(MoradaRua, CodigoPostal, Localidade);
            ModelState.Remove(nameof(Docente.Morada));
            ValidarMorada(MoradaRua, CodigoPostal, Localidade, docente.Morada);

            if (ModelState.IsValid)
            {
                _context.Docentes.Add(docente);
                await _context.SaveChangesAsync();

                return RedirectToAction(
                    nameof(Details),
                    new { id = docente.DocenteId, successMessage = "Docente criado com sucesso." });
            }

            PopularDepartamentosDropDown(docente.DepartamentoId);
            return View(docente);
        }

        // GET: Docentes/Edit/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return DocenteNotFound();

            var docente = await _context.Docentes
                .Include(d => d.Departamento)
                .FirstOrDefaultAsync(m => m.DocenteId == id);

            if (docente == null)
                return DocenteNotFound();

            string moradaAtual = docente.Morada ?? string.Empty;
            var partes = Regex.Match(moradaAtual, @"^(.*),\s*(\d{4}-\d{3})\s+(.+)$");

            if (partes.Success)
            {
                ViewData["MoradaRua"] = partes.Groups[1].Value;
                ViewData["CodigoPostal"] = partes.Groups[2].Value;
                ViewData["Localidade"] = partes.Groups[3].Value;
            }
            else
            {
                ViewData["MoradaRua"] = moradaAtual;
                ViewData["CodigoPostal"] = string.Empty;
                ViewData["Localidade"] = string.Empty;
            }

            PopularDepartamentosDropDown(docente.DepartamentoId);
            return View(docente);
        }

        // POST: Docentes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("DocenteId,NumDocente,Nome,Nif,Email,Telefone,Ativo,DataAdmissao,DepartamentoId")]
            Docente dados,
            string? MoradaRua,
            string? CodigoPostal,
            string? Localidade)
        {
            if (id != dados.DocenteId)
                return DocenteNotFound();

            ViewData["MoradaRua"] = MoradaRua;
            ViewData["CodigoPostal"] = CodigoPostal;
            ViewData["Localidade"] = Localidade;

            string moradaCompleta = ConstruirMorada(MoradaRua, CodigoPostal, Localidade);
            dados.Morada = moradaCompleta;
            ModelState.Remove(nameof(Docente.Morada));
            ValidarMorada(MoradaRua, CodigoPostal, Localidade, moradaCompleta);

            if (!ModelState.IsValid)
            {
                PopularDepartamentosDropDown(dados.DepartamentoId);
                return View(dados);
            }

            var docente = await _context.Docentes.FirstOrDefaultAsync(d => d.DocenteId == id);
            if (docente == null)
                return DocenteNotFound();

            docente.NumDocente = dados.NumDocente;
            docente.Nome = dados.Nome;
            docente.Nif = dados.Nif;
            docente.Email = dados.Email;
            docente.Telefone = dados.Telefone;
            docente.Ativo = dados.Ativo;
            docente.DataAdmissao = dados.DataAdmissao;
            docente.DepartamentoId = dados.DepartamentoId;
            docente.Morada = moradaCompleta;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DocenteExists(dados.DocenteId))
                    return DocenteNotFound();
                throw;
            }

            return RedirectToAction(
                nameof(Details),
                new { id = docente.DocenteId, successMessage = "Docente atualizado com sucesso." });
        }

        // GET: Docentes/Delete/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return DocenteNotFound();

            var docente = await _context.Docentes
                .Include(d => d.Departamento)
                .FirstOrDefaultAsync(m => m.DocenteId == id);

            if (docente == null)
                return RedirectToAction(
                    nameof(Index),
                    new { successMessage = "O docente já tinha sido eliminado." });

            return View(docente);
        }

        // POST: Docentes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var docente = await _context.Docentes.FirstOrDefaultAsync(d => d.DocenteId == id);
            if (docente == null)
                return DocenteNotFound();

            try
            {
                _context.Docentes.Remove(docente);
                await _context.SaveChangesAsync();

                return RedirectToAction(
                    nameof(Index),
                    new { successMessage = "Docente eliminado com sucesso." });
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Não é possível eliminar este docente porque existem registos associados.");
                return View("Delete", docente);
            }
        }

        private static string ConstruirMorada(
            string? moradaRua,
            string? codigoPostal,
            string? localidade)
        {
            string codigoPostalLocalidade = string.Join(" ",
                new[] { codigoPostal?.Trim(), localidade?.Trim() }
                .Where(x => !string.IsNullOrWhiteSpace(x)));

            return string.Join(", ",
                new[] { moradaRua?.Trim(), codigoPostalLocalidade }
                .Where(x => !string.IsNullOrWhiteSpace(x)));
        }

        private void ValidarMorada(
            string? moradaRua,
            string? codigoPostal,
            string? localidade,
            string moradaCompleta)
        {
            if (string.IsNullOrWhiteSpace(moradaRua) ||
                string.IsNullOrWhiteSpace(codigoPostal) ||
                string.IsNullOrWhiteSpace(localidade))
            {
                ModelState.AddModelError(string.Empty, "Preencha todos os campos da morada.");
            }
            else if (!Regex.IsMatch(codigoPostal.Trim(), @"^\d{4}-\d{3}$"))
            {
                ModelState.AddModelError(string.Empty, "O código postal deve ter o formato 0000-000.");
            }

            if (moradaCompleta.Length > 100)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "A morada completa não pode exceder 100 caracteres.");
            }
        }

        private void PopularDepartamentosDropDown(int? departamentoSelecionado = null)
        {
            ViewData["DepartamentoId"] = new SelectList(
                _context.Departamentos,
                "DepartamentoId",
                "Nome",
                departamentoSelecionado);
        }

        private bool DocenteExists(int id)
        {
            return _context.Docentes.Any(e => e.DocenteId == id);
        }
    }
}