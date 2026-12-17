using Newtonsoft.Json;

namespace ApcefFutebolLivre.Models
{
    public class Atleta
    {
        [JsonProperty("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonProperty("nome")]
        public string Nome { get; set; } = string.Empty;

        [JsonProperty("posicao")]
        public string Posicao { get; set; } = string.Empty;

        [JsonProperty("numeroCamisa")]
        public int NumeroCamisa { get; set; }

        [JsonProperty("ativo")]
        public bool Ativo { get; set; } = true;

        [JsonProperty("idade")]
        public int? Idade { get; set; }

        [JsonProperty("fotoUrl")]
        public string? FotoUrl { get; set; }
    }
}
