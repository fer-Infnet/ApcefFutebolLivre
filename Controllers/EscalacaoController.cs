using ApcefFutebolLivre.Models;
using ApcefFutebolLivre.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApcefFutebolLivre.Controllers
{
    public class EscalacaoController : Controller
    {
        private readonly CosmosDbService _cosmosService;

        public EscalacaoController(CosmosDbService cosmosService)
        {
            _cosmosService = cosmosService;
        }

        // GET: /Escalacao?data=2026-11-30&esquema=4-3-3&apenasConfirmados=true
        public async Task<IActionResult> Index(string? data, string? esquema, bool apenasConfirmados = false)
        {
            string dataSelecionada = string.IsNullOrWhiteSpace(data)
                ? DateTime.Now.ToString("yyyy-MM-dd")
                : data;

            string esquemaSelecionado = string.IsNullOrWhiteSpace(esquema)
                ? "2-4-2"
                : esquema;

            var atletasAtivos = (await _cosmosService.GetAtletasAsync())
                .Where(a => a.Ativo)
                .OrderBy(a => a.Nome)
                .ToList();

            var presencasConfirmadas = (await _cosmosService.GetPresencasPorDataAsync(dataSelecionada))
                .Where(p => p.Confirmado)
                .ToList();

            var idsConfirmados = presencasConfirmadas.Select(p => p.AtletaId).ToHashSet();

            // Se o usuário marcou "Apenas Confirmados" e houver confirmados na data, filtra; senão mostra todos os ativos
            var atletasDisponiveis = (apenasConfirmados && idsConfirmados.Any())
                ? atletasAtivos.Where(a => idsConfirmados.Contains(a.Id)).ToList()
                : atletasAtivos;

            ViewBag.DataSelecionada = dataSelecionada;
            ViewBag.DataFormatada = DateTime.TryParse(dataSelecionada, out var dt)
                ? dt.ToString("dd/MM/yyyy")
                : dataSelecionada;
            ViewBag.Esquema = esquemaSelecionado;
            ViewBag.ApenasConfirmados = apenasConfirmados;
            ViewBag.TotalConfirmadosNaData = idsConfirmados.Count;
            ViewBag.IdsConfirmados = idsConfirmados;

            return View(atletasDisponiveis);
        }
    }
}
