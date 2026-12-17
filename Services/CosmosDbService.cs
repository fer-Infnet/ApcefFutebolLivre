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
                new QueryDefinition("SELECT * FROM c WHERE (NOT IS_DEFINED(c.tipo) OR c.tipo = 'atleta') AND NOT IS_DEFINED(c.SenhaHash) ORDER BY c.nome"));
            var results = new List<Atleta>();
            while (query.HasMoreResults)
            {
                var response = await query.ReadNextAsync();
                results.AddRange(response.ToList());
            }
            return results;
        }

        public async Task<Atleta?> GetAtletaByIdAsync(string id)
        {
            try
            {
                var response = await _atletasContainer.ReadItemAsync<Atleta>(id, new PartitionKey(id));
                return response.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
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

        // --- USUÁRIOS E PERMISSÕES (Armazenados no contêiner Atletas com prefixo 'usr_' para manter custo zero) ---
        public async Task<Usuario?> ObterUsuarioPorLoginAsync(string login)
        {
            var query = new QueryDefinition("SELECT * FROM c WHERE IS_DEFINED(c.SenhaHash) AND LOWER(c.Login) = @login")
                .WithParameter("@login", login.Trim().ToLower());

            using var iterator = _atletasContainer.GetItemQueryIterator<Usuario>(query);
            if (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync();
                return response.FirstOrDefault();
            }
            return null;
        }

        public async Task<Usuario?> ObterUsuarioPorIdAsync(string id)
        {
            try
            {
                var response = await _atletasContainer.ReadItemAsync<Usuario>(id, new PartitionKey(id));
                return response.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        public async Task<List<Usuario>> ListarUsuariosAsync()
        {
            var query = new QueryDefinition("SELECT * FROM c WHERE IS_DEFINED(c.SenhaHash) ORDER BY c.Nome");
            var lista = new List<Usuario>();
            using var iterator = _atletasContainer.GetItemQueryIterator<Usuario>(query);
            while (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync();
                lista.AddRange(response);
            }
            return lista;
        }

        public async Task SalvarUsuarioAsync(Usuario usuario)
        {
            if (!usuario.Id.StartsWith("usr_"))
            {
                usuario.Id = $"usr_{usuario.Id}";
            }
            usuario.Login = usuario.Login.Trim().ToLower();
            await _atletasContainer.UpsertItemAsync(usuario, new PartitionKey(usuario.Id));
        }

        public async Task ExcluirUsuarioAsync(string id)
        {
            await _atletasContainer.DeleteItemAsync<Usuario>(id, new PartitionKey(id));
        }
    }
}