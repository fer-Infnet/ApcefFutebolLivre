using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace ApcefFutebolLivre.Models
{
    public class Usuario
    {
        [JsonProperty("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required(ErrorMessage = "O nome é obrigatório")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail ou login é obrigatório")]
        public string Login { get; set; } = string.Empty; // Pode ser e-mail ou CPF/apelido

        public string SenhaHash { get; set; } = string.Empty;

        // Valores possíveis: "Admin", "Coordenador", "Comissao", "Atleta"
        public string Perfil { get; set; } = "Atleta";

        // Vínculo com o documento do Atleta no Cosmos DB (para editar o próprio perfil e marcar presença)
        public string? AtletaId { get; set; }

        public bool Ativo { get; set; } = true;
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    }
}