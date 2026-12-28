using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models
{
    public class Convidado
    {
        public long ConvidadoId { get; set; }

        [Required(ErrorMessage = "Por favor, insira o {0}.")]
        [StringLength(200, ErrorMessage = "O campo {0} não pode exceder {1} carateres.")]
        public required string Nome { get; set; }

        [Display(Name = "NIF")]
        [RegularExpression(@"^\d{9}$", ErrorMessage = "O {0} deve ter exatamente 9 dígitos.")]
        public string? Nif { get; set; }

        [EmailAddress(ErrorMessage = "Insira um endereço de {0} válido.")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Insira um {0} válido.")]
        public string? Telefone { get; set; }

        public bool Ativo { get; set; } = true;
    }
}