using ApcefFutebolLivre.Models;
using ApcefFutebolLivre.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ApcefFutebolLivre.Controllers
{
    public class HomeController : Controller
    {
        private readonly CosmosDbService _cosmosDbService;

        public HomeController(CosmosDbService cosmosDbService)
        {
            _cosmosDbService = cosmosDbService;
        }

        public async Task<IActionResult> Index()
        {
            var atletas = await _cosmosDbService.GetAtletasAsync();
            var estatisticas = await _cosmosDbService.GetEstatisticasAsync();

            var atletasAtivos = atletas.Where(a => a.Ativo).ToList();
            var artilheiro = estatisticas
                .OrderByDescending(e => e.Gols)
                .ThenByDescending(e => e.Assistencias)
                .FirstOrDefault();
            var liderAssistencias = estatisticas
                .OrderByDescending(e => e.Assistencias)
                .ThenByDescending(e => e.Gols)
                .FirstOrDefault();

            string ObterNome(string? atletaId) =>
                atletas.FirstOrDefault(a => a.Id == atletaId)?.Nome ?? "Atleta";

            ViewBag.TotalAtivos = atletasAtivos.Count;
            ViewBag.TotalGoleiros = atletasAtivos.Count(a => a.Posicao == "Goleiro");
            ViewBag.ArtilheiroNome = artilheiro != null && artilheiro.Gols > 0
                ? $"{ObterNome(artilheiro.AtletaId)} ({artilheiro.Gols} gols)"
                : "Aguardando 1º gol";
            ViewBag.GarcomNome = liderAssistencias != null && liderAssistencias.Assistencias > 0
                ? $"{ObterNome(liderAssistencias.AtletaId)} ({liderAssistencias.Assistencias} ass.)"
                : "Aguardando 1ª ass.";
            ViewBag.TotalGolsTemporada = estatisticas.Sum(e => e.Gols);

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
