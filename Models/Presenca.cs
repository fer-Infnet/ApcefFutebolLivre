using Newtonsoft.Json;

namespace ApcefFutebolLivre.Models
{
    public class Presenca
    {
        [JsonProperty("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonProperty("atletaId")]
        public string AtletaId { get; set; } = string.Empty;

        [JsonProperty("atletaNome")]
        public string AtletaNome { get; set; } = string.Empty;

        [JsonProperty("posicao")]
        public string Posicao { get; set; } = string.Empty;

        [JsonProperty("numeroCamisa")]
        public int NumeroCamisa { get; set; } = 10;

        [JsonProperty("dataPartida")]
        public string DataPartida { get; set; } = string.Empty;

        [JsonProperty("confirmado")]
        public bool Confirmado { get; set; }
    }
}
