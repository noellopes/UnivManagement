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

            var carteira = await context.CarteirasDigitais.FindAsync(id);
            if (carteira is null) return NotFound();

            await CarregarClientesAsync(carteira.ClienteId);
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
    }
}