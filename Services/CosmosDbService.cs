using ApcefFutebolLivre.Models;
using Microsoft.Azure.Cosmos;

namespace ApcefFutebolLivre.Services
{
    public class CosmosDbService
    {
        private readonly Container _atletasContainer;
        private readonly Container _presencasContainer;

        public CosmosDbService(CosmosClient cosmosClient, string databaseName)
        {
            var database = cosmosClient.GetDatabase(databaseName);
            _atletasContainer = database.GetContainer("Atletas");
            _presencasContainer = database.GetContainer("Presencas");
        }

        // --- ATLETAS ---
        public async Task<List<Atleta>> GetAtletasAsync()
        {
            var query = _atletasContainer.GetItemQueryIterator<Atleta>(
                new QueryDefinition("SELECT * FROM c WHERE NOT IS_DEFINED(c.tipo) OR c.tipo = 'atleta' ORDER BY c.nome"));
            var results = new List<Atleta>();
            while (query.HasMoreResults)
            {
                var response = await query.ReadNextAsync();
                results.AddRange(response.ToList());
            }
            return results;
        }

        public async Task AddOrUpdateAtletaAsync(Atleta atleta)
        {
            await _atletasContainer.UpsertItemAsync(atleta, new PartitionKey(atleta.Id));
        }

        public async Task DeleteAtletaAsync(string id)
        {
            await _atletasContainer.DeleteItemAsync<Atleta>(id, new PartitionKey(id));
        }

        // --- PRESENÇAS ---
        public async Task<List<Presenca>> GetPresencasPorDataAsync(string dataPartida)
        {
            var queryDef = new QueryDefinition("SELECT * FROM c WHERE c.dataPartida = @data")
                .WithParameter("@data", dataPartida);

            var query = _presencasContainer.GetItemQueryIterator<Presenca>(queryDef);
            var results = new List<Presenca>();
            while (query.HasMoreResults)
            {
                var response = await query.ReadNextAsync();
                results.AddRange(response.ToList());
            }
            return results;
        }

        public async Task SavePresencaAsync(Presenca presenca)
        {
            await _presencasContainer.UpsertItemAsync(presenca, new PartitionKey(presenca.DataPartida));
        }

        // --- ESTATÍSTICAS (Armazenadas no contêiner Atletas para manter custo zero) ---
        public async Task<List<EstatisticaAtleta>> GetEstatisticasAsync()
        {
            var query = _atletasContainer.GetItemQueryIterator<EstatisticaAtleta>(
                new QueryDefinition("SELECT * FROM c WHERE c.tipo = 'estatistica'"));
            var results = new List<EstatisticaAtleta>();
            while (query.HasMoreResults)
            {
                var response = await query.ReadNextAsync();
                results.AddRange(response.ToList());
            }
            return results;
        }

        public async Task SaveEstatisticaAsync(EstatisticaAtleta estatistica)
        {
            estatistica.Tipo = "estatistica";
            if (string.IsNullOrWhiteSpace(estatistica.Id))
            {
                estatistica.Id = $"est_{estatistica.AtletaId}";
            }
            await _atletasContainer.UpsertItemAsync(estatistica, new PartitionKey(estatistica.Id));
        }
    }
}
