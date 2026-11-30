using ApcefFutebolLivre.Models;
using ApcefFutebolLivre.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApcefFutebolLivre.Controllers
{
    public class PresencaController : Controller
    {
        private readonly CosmosDbService _cosmosService;

        public PresencaController(CosmosDbService cosmosService)
        {
            _cosmosService = cosmosService;
        }

        // GET: /Presenca?data=2026-12-05
        public async Task<IActionResult> Index(string? data)
        {
            // Se não informar data, assume a data atual
            string dataSelecionada = string.IsNullOrWhiteSpace(data)
                ? DateTime.Now.ToString("yyyy-MM-dd")
                : data;

            var atletasAtivos = (await _cosmosService.GetAtletasAsync())
                .Where(a => a.Ativo)
                .OrderBy(a => a.Nome)
                .ToList();

            var presencasSalvas = await _cosmosService.GetPresencasPorDataAsync(dataSelecionada);

            // Monta a lista unificada de presença para todos os atletas ativos
            var listaChamada = new List<Presenca>();

            foreach (var atleta in atletasAtivos)
            {
                var registroExistente = presencasSalvas.FirstOrDefault(p => p.AtletaId == atleta.Id);

                if (registroExistente != null)
                {
                    // Atualiza dados básicos caso o atleta tenha mudado camisa/posição
                    registroExistente.AtletaNome = atleta.Nome;
                    registroExistente.Posicao = atleta.Posicao;
                    registroExistente.NumeroCamisa = atleta.NumeroCamisa;
                    listaChamada.Add(registroExistente);
                }
                else
                {
                    listaChamada.Add(new Presenca
                    {
                        Id = $"{dataSelecionada}_{atleta.Id}",
                        AtletaId = atleta.Id,
                        AtletaNome = atleta.Nome,
                        Posicao = atleta.Posicao,
                        NumeroCamisa = atleta.NumeroCamisa,
                        DataPartida = dataSelecionada,
                        Confirmado = false
                    });
                }
            }

            ViewBag.DataSelecionada = dataSelecionada;
            ViewBag.DataFormatada = DateTime.TryParse(dataSelecionada, out var dt)
                ? dt.ToString("dd/MM/yyyy")
                : dataSelecionada;
            ViewBag.TotalConfirmados = listaChamada.Count(p => p.Confirmado);
            ViewBag.TotalElenco = listaChamada.Count;

            return View(listaChamada);
        }

        // POST: /Presenca/AlternarPresenca
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AlternarPresenca(Presenca presenca)
        {
            presenca.Confirmado = !presenca.Confirmado;

            if (string.IsNullOrWhiteSpace(presenca.Id))
            {
                presenca.Id = $"{presenca.DataPartida}_{presenca.AtletaId}";
            }

            await _cosmosService.SavePresencaAsync(presenca);

            return RedirectToAction(nameof(Index), new { data = presenca.DataPartida });
        }

        // POST: /Presenca/ConfirmarTodos
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarTodos(string dataPartida, bool confirmar)
        {
            var atletasAtivos = (await _cosmosService.GetAtletasAsync())
                .Where(a => a.Ativo)
                .ToList();

            foreach (var atleta in atletasAtivos)
            {
                var presenca = new Presenca
                {
                    Id = $"{dataPartida}_{atleta.Id}",
                    AtletaId = atleta.Id,
                    AtletaNome = atleta.Nome,
                    Posicao = atleta.Posicao,
                    NumeroCamisa = atleta.NumeroCamisa,
                    DataPartida = dataPartida,
                    Confirmado = confirmar
                };

                await _cosmosService.SavePresencaAsync(presenca);
            }

            TempData["Sucesso"] = confirmar
                ? "Todos os atletas ativos foram confirmados!"
                : "Lista de presença zerada para esta data.";

            return RedirectToAction(nameof(Index), new { data = dataPartida });
        }
    }
}