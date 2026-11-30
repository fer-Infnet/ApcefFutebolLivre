using ApcefFutebolLivre.Models;
using ApcefFutebolLivre.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApcefFutebolLivre.Controllers
{
    public class AtletasController : Controller
    {
        private readonly CosmosDbService _cosmosService;

        public AtletasController(CosmosDbService cosmosService)
        {
            _cosmosService = cosmosService;
        }

        // GET: /Atletas
        public async Task<IActionResult> Index(string? busca, string? posicao)
        {
            var atletas = await _cosmosService.GetAtletasAsync();

            // Filtros opcionais na tela
            if (!string.IsNullOrWhiteSpace(busca))
            {
                atletas = atletas
                    .Where(a => a.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(posicao) && posicao != "Todas")
            {
                atletas = atletas
                    .Where(a => a.Posicao.Equals(posicao, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewBag.Busca = busca;
            ViewBag.Posicao = posicao ?? "Todas";
            ViewBag.TotalAtivos = atletas.Count(a => a.Ativo);

            return View(atletas);
        }

        // POST: /Atletas/Salvar (Cria um novo ou atualiza um existente)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Salvar(Atleta atleta)
        {
            if (string.IsNullOrWhiteSpace(atleta.Nome))
            {
                TempData["Erro"] = "O nome do atleta é obrigatório.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(atleta.Id))
            {
                atleta.Id = Guid.NewGuid().ToString();
            }

            atleta.Nome = atleta.Nome.Trim();
            await _cosmosService.AddOrUpdateAtletaAsync(atleta);

            TempData["Sucesso"] = $"Atleta {atleta.Nome} salvo com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Atletas/AlternarStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AlternarStatus(string id)
        {
            var atletas = await _cosmosService.GetAtletasAsync();
            var atleta = atletas.FirstOrDefault(a => a.Id == id);

            if (atleta != null)
            {
                atleta.Ativo = !atleta.Ativo;
                await _cosmosService.AddOrUpdateAtletaAsync(atleta);
                TempData["Sucesso"] = $"Status de {atleta.Nome} alterado para {(atleta.Ativo ? "Ativo" : "Inativo")}.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Atletas/Excluir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(string id)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                await _cosmosService.DeleteAtletaAsync(id);
                TempData["Sucesso"] = "Atleta removido do elenco.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}