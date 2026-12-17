using System.ComponentModel.DataAnnotations;

namespace ApcefFutebolLivre.Models
{
    public class MeuPerfilViewModel
    {
        public string UsuarioId { get; set; } = string.Empty;
        public string? AtletaId { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [Display(Name = "Nome / Apelido em Campo")]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "Login de Acesso")]
        public string Login { get; set; } = string.Empty;

        public string Perfil { get; set; } = "Atleta";

        [Range(16, 85, ErrorMessage = "Informe uma idade válida entre 16 e 85 anos.")]
        [Display(Name = "Idade")]
        public int? Idade { get; set; }

        [Display(Name = "Posição Principal")]
        public string? Posicao { get; set; }

        [Display(Name = "URL da Foto (opcional)")]
        [Url(ErrorMessage = "Informe uma URL válida (ex: https://...).")]
        public string? FotoUrl { get; set; }

        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "A nova senha deve ter no mínimo 6 caracteres.")]
        [Display(Name = "Nova Senha (deixe em branco para manter a atual)")]
        public string? NovaSenha { get; set; }
    }
}
