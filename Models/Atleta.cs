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
        public string Posicao { get; set; } = "Meia";

        [JsonProperty("numeroCamisa")]
        public int NumeroCamisa { get; set; } = 10;

        [JsonProperty("ativo")]
        public bool Ativo { get; set; } = true;
    }
}
