using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;

namespace UnivManagement.Controllers
{
    public class CarteirasDigitaisController(UniversityDbContext context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var carteiras = await context.CarteirasDigitais
                .OrderByDescending(c => c.CarteiraDigitalId)
                .ToListAsync();

            await CarregarMapaClientesAsync();
            return View(carteiras);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();

            var carteira = await context.CarteirasDigitais
                .FirstOrDefaultAsync(m => m.CarteiraDigitalId == id);

            if (carteira is null) return NotFound();

            await CarregarMapaClientesAsync();
            return View(carteira);
        }

        public async Task<IActionResult> Create()
        {
            await CarregarClientesAsync();

            var model = new CarteiraDigital
            {
                Saldo = 0,
                Moeda = "EUR",
                Ativo = true
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CarteiraDigital carteira)
        {
            carteira.Moeda = string.IsNullOrWhiteSpace(carteira.Moeda)
                ? "EUR"
                : carteira.Moeda.Trim().ToUpperInvariant();

            carteira.Saldo ??= 0;

            var tipoCliente = (Request.Form["tipoCliente"].ToString() ?? "student").Trim().ToLowerInvariant();

            if (tipoCliente == "convidado")
            {
                var nome = Request.Form["NovoConvidado.Nome"].ToString().Trim();
                var nif = new string(Request.Form["NovoConvidado.Nif"].ToString().Where(char.IsDigit).ToArray());
                var email = Request.Form["NovoConvidado.Email"].ToString().Trim();
                var telefone = Request.Form["NovoConvidado.Telefone"].ToString().Trim();

                if (string.IsNullOrWhiteSpace(nome) || nif.Length != 9 || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(telefone))
                {
                    ModelState.AddModelError(string.Empty, "Para Convidado, preenche Nome, NIF , Email e Telefone.");
                }
                else
                {
                    var existente = await context.Convidado.FirstOrDefaultAsync(c => c.Nif == nif);
                    if (existente is not null)
                    {
                        if (!existente.Ativo)
                        {
                            existente.Ativo = true;
                            await context.SaveChangesAsync();
                        }
                        carteira.ClienteId = (int)existente.ConvidadoId;
                    }
                    else
                    {
                        var novo = new Convidado
                        {
                            Nome = nome,
                            Nif = nif,
                            Email = email,
                            Telefone = telefone,
                            Ativo = true
                        };
                        context.Convidado.Add(novo);
                        await context.SaveChangesAsync();
                        carteira.ClienteId = (int)novo.ConvidadoId;
                    }

                    ModelState.Remove(nameof(CarteiraDigital.ClienteId));
                }
            }

            if (!ModelState.IsValid)
            {
                await CarregarClientesAsync(carteira.ClienteId);
                return View(carteira);
            }

            context.CarteirasDigitais.Add(carteira);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();

            var carteira = await context.CarteirasDigitais.FindAsync(id.Value);
            if (carteira is null) return NotFound();

            var convidado = await context.Convidado.FindAsync((long)carteira.ClienteId);
            ViewBag.NomeCliente = convidado is not null
                ? $"{convidado.Nome} (Convidado - NIF {convidado.Nif})"
                : $"SEM CONVIDADO — ClienteId = {carteira.ClienteId}";

            return View(carteira);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CarteiraDigital carteira)
        {
            if (id != carteira.CarteiraDigitalId) return NotFound();

            carteira.Moeda = string.IsNullOrWhiteSpace(carteira.Moeda)
                ? "EUR"
                : carteira.Moeda.Trim().ToUpperInvariant();

            carteira.Saldo ??= 0;

            if (!ModelState.IsValid)
            {
                await CarregarClientesAsync(carteira.ClienteId);
                return View(carteira);
            }

            try
            {
                context.Update(carteira);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var exists = await context.CarteirasDigitais
                    .AnyAsync(e => e.CarteiraDigitalId == carteira.CarteiraDigitalId);
                if (!exists) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();

            var carteira = await context.CarteirasDigitais
                .FirstOrDefaultAsync(m => m.CarteiraDigitalId == id);

            if (carteira is null) return NotFound();

            await CarregarMapaClientesAsync();
            return View(carteira);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var carteira = await context.CarteirasDigitais.FindAsync(id);
            if (carteira is not null)
            {
                context.CarteirasDigitais.Remove(carteira);
                await context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> ClientesPorTipo(string tipo)
        {
            tipo = (tipo ?? "student").Trim().ToLowerInvariant();

            List<ClienteOpcaoDto> items = tipo switch
            {
                "docente" => await context.Docente
                    .Where(d => d.Ativo)
                    .OrderBy(d => d.Nome)
                    .Select(d => new ClienteOpcaoDto(
                        d.DocenteId,
                        d.Nome))
                    .ToListAsync(),

                "funcionario" => await context.Funcionario
                    .OrderBy(f => f.Nome)
                    .Select(f => new ClienteOpcaoDto(
                        f.FuncionarioId,
                        f.Servico != null ? $"{f.Nome} — {f.Servico.Nome}" : $"{f.Nome} — Sem departamento"))
                    .ToListAsync(),

                "convidado" => await context.Convidado
                     .Where(c => c.Ativo)
                     .OrderBy(c => c.Nome)
                     .Select(c => new ClienteOpcaoDto(
                            (int)c.ConvidadoId,
                        $"CONV-{c.ConvidadoId} - {c.Nome} ({c.Nif})"))
                     .ToListAsync(),

                _ => await context.Student
                    .OrderBy(s => s.NumStudent)
                    .Select(s => new ClienteOpcaoDto(
                        s.StudentId,
                        $"{s.NumStudent} - {s.Name}"))
                    .ToListAsync()
            };

            return Json(items);

            [HttpPost]
            [ValidateAntiForgeryToken]
             async Task<IActionResult> CriarConvidadoRapido([Bind("Nome,Nif,Email,Telefone")] Convidado model)
            {
                var nome = (model.Nome ?? "").Trim();
                var nif = (model.Nif ?? "").Trim();
                var email = (model.Email ?? "").Trim();
                var telefone = (model.Telefone ?? "").Trim();

                if (string.IsNullOrWhiteSpace(nome) || nif.Length != 9 || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(telefone))
                    return BadRequest(new { message = "Preenche Nome, NIF , Email e Telefone." });

                var existente = await context.Convidado.FirstOrDefaultAsync(c => c.Nif == nif);
                if (existente is not null)
                {
                    if (!existente.Ativo)
                    {
                        existente.Ativo = true;
                        await context.SaveChangesAsync();
                    }
                    return Json(new ClienteOpcaoDto((int)existente.ConvidadoId, $"CONV-{existente.ConvidadoId} - {existente.Nome} ({existente.Nif})"));
                }

                var novo = new Convidado
                {
                    Nome = nome,
                    Nif = nif,
                    Email = email,
                    Telefone = telefone,
                    Ativo = true
                };

                context.Convidado.Add(novo);
                await context.SaveChangesAsync();

                return Json(new ClienteOpcaoDto((int)novo.ConvidadoId, $"CONV-{novo.ConvidadoId} - {novo.Nome} ({novo.Nif})"));
            }
        }

        private async Task CarregarClientesAsync(object? selecionado = null)
        {
            var clientes = await ObterClientesOrdenadosAsync();
            ViewBag.Clientes = new SelectList(clientes, "Id", "Texto", selecionado);
        }

        private async Task CarregarMapaClientesAsync()
        {
            var clientes = await ObterClientesOrdenadosAsync();
            ViewBag.ClientesMap = clientes.ToDictionary(c => c.Id, c => c.Texto);
        }

        private async Task<List<ClienteOption>> ObterClientesOrdenadosAsync()
        {
            return await context.Student
                .OrderBy(s => s.NumStudent)
                .Select(s => new ClienteOption(
                    s.StudentId,
                    $"{s.NumStudent} - {s.Name}"))
                .ToListAsync();
        }

        private sealed record ClienteOption(int Id, string Texto);
        private sealed record ClienteOpcaoDto(int Id, string Texto);
    }
}