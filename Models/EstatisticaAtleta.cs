using Newtonsoft.Json;

namespace ApcefFutebolLivre.Models
{
    public class EstatisticaAtleta
    {
        [JsonProperty("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonProperty("tipo")]
        public string Tipo { get; set; } = "estatistica";

        [JsonProperty("atletaId")]
        public string AtletaId { get; set; } = string.Empty;

        [JsonProperty("nome")]
        public string Nome { get; set; } = string.Empty;

        [JsonProperty("posicao")]
        public string Posicao { get; set; } = string.Empty;

        [JsonProperty("numeroCamisa")]
        public int NumeroCamisa { get; set; }

        [JsonProperty("gols")]
        public int Gols { get; set; }

        [JsonProperty("assistencias")]
        public int Assistencias { get; set; }

        [JsonProperty("partidasJogadas")]
        public int PartidasJogadas { get; set; }

        [JsonIgnore]
        public int ParticipacoesDiretas => Gols + Assistencias;
    }
}