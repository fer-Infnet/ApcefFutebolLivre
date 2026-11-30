using ApcefFutebolLivre.Models;
using ApcefFutebolLivre.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApcefFutebolLivre.Controllers
{
    public class EstatisticasController : Controller
    {
        private readonly CosmosDbService _cosmosService;

        public EstatisticasController(CosmosDbService cosmosService)
        {
            _cosmosService = cosmosService;
        }

        // GET: /Estatisticas
        public async Task<IActionResult> Index(string? ordenarPor)
        {
            var atletasAtivos = (await _cosmosService.GetAtletasAsync())
                .Where(a => a.Ativo)
                .ToList();

            var estatisticasSalvas = await _cosmosService.GetEstatisticasAsync();

            // Une todos os atletas ativos com suas estatísticas salvas
            var listaCompleta = new List<EstatisticaAtleta>();

            foreach (var atleta in atletasAtivos)
            {
                var est = estatisticasSalvas.FirstOrDefault(e => e.AtletaId == atleta.Id);

                if (est != null)
                {
                    est.Nome = atleta.Nome;
                    est.Posicao = atleta.Posicao;
                    est.NumeroCamisa = atleta.NumeroCamisa;
                    listaCompleta.Add(est);
                }
                else
                {
                    listaCompleta.Add(new EstatisticaAtleta
                    {
                        Id = $"est_{atleta.Id}",
                        Tipo = "estatistica",
                        AtletaId = atleta.Id,
                        Nome = atleta.Nome,
                        Posicao = atleta.Posicao,
                        NumeroCamisa = atleta.NumeroCamisa,
                        Gols = 0,
                        Assistencias = 0,
                        PartidasJogadas = 0
                    });
                }
            }

            // Ordenação escolhida pelo usuário
            ordenarPor = string.IsNullOrWhiteSpace(ordenarPor) ? "gols" : ordenarPor.ToLower();

            listaCompleta = ordenarPor switch
            {
                "assistencias" => listaCompleta.OrderByDescending(e => e.Assistencias).ThenByDescending(e => e.Gols).ThenBy(e => e.Nome).ToList(),
                "participacoes" => listaCompleta.OrderByDescending(e => e.ParticipacoesDiretas).ThenByDescending(e => e.Gols).ThenBy(e => e.Nome).ToList(),
                "jogos" => listaCompleta.OrderByDescending(e => e.PartidasJogadas).ThenByDescending(e => e.ParticipacoesDiretas).ThenBy(e => e.Nome).ToList(),
                _ => listaCompleta.OrderByDescending(e => e.Gols).ThenByDescending(e => e.Assistencias).ThenBy(e => e.Nome).ToList()
            };

            ViewBag.OrdenarPor = ordenarPor;
            ViewBag.Artilheiro = listaCompleta.Where(e => e.Gols > 0).OrderByDescending(e => e.Gols).ThenBy(e => e.PartidasJogadas).FirstOrDefault();
            ViewBag.LiderAssistencias = listaCompleta.Where(e => e.Assistencias > 0).OrderByDescending(e => e.Assistencias).ThenBy(e => e.PartidasJogadas).FirstOrDefault();
            ViewBag.TotalGolsTime = listaCompleta.Sum(e => e.Gols);
            ViewBag.TotalAssistenciasTime = listaCompleta.Sum(e => e.Assistencias);

            return View(listaCompleta);
        }

        // POST: /Estatisticas/Incrementar (Botões rápidos +1 Gol / +1 Assist / +1 Jogo)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Incrementar(string atletaId, string campo, string? ordenarPor)
        {
            var atletas = await _cosmosService.GetAtletasAsync();
            var atleta = atletas.FirstOrDefault(a => a.Id == atletaId);

            if (atleta == null)
            {
                return RedirectToAction(nameof(Index), new { ordenarPor });
            }

            var estatisticas = await _cosmosService.GetEstatisticasAsync();
            var est = estatisticas.FirstOrDefault(e => e.AtletaId == atletaId) ?? new EstatisticaAtleta
            {
                Id = $"est_{atleta.Id}",
                Tipo = "estatistica",
                AtletaId = atleta.Id,
                Nome = atleta.Nome,
                Posicao = atleta.Posicao,
                NumeroCamisa = atleta.NumeroCamisa
            };

            est.Nome = atleta.Nome;
            est.Posicao = atleta.Posicao;
            est.NumeroCamisa = atleta.NumeroCamisa;

            switch (campo?.ToLower())
            {
                case "gol":
                    est.Gols++;
                    break;
                case "assistencia":
                    est.Assistencias++;
                    break;
                case "jogo":
                    est.PartidasJogadas++;
                    break;
            }

            await _cosmosService.SaveEstatisticaAsync(est);
            TempData["Sucesso"] = $"Estatística de {atleta.Nome} atualizada!";

            return RedirectToAction(nameof(Index), new { ordenarPor });
        }

        // POST: /Estatisticas/SalvarManual (Edição completa pelo Modal)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SalvarManual(EstatisticaAtleta model, string? ordenarPor)
        {
            if (string.IsNullOrWhiteSpace(model.AtletaId))
            {
                return RedirectToAction(nameof(Index), new { ordenarPor });
            }

            model.Id = $"est_{model.AtletaId}";
            model.Tipo = "estatistica";
            model.Gols = Math.Max(0, model.Gols);
            model.Assistencias = Math.Max(0, model.Assistencias);
            model.PartidasJogadas = Math.Max(0, model.PartidasJogadas);

            await _cosmosService.SaveEstatisticaAsync(model);
            TempData["Sucesso"] = $"Números de {model.Nome} atualizados com sucesso!";

            return RedirectToAction(nameof(Index), new { ordenarPor });
        }
    }
}
