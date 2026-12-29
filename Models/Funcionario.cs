using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace UnivManagement.Models
{

  
    public class Funcionario
    {
        public int FuncionarioId { get; set; }

        [Range(1000, 9999)]
        [Display(Name = "Nº Funcionário")]
        public int NumFuncionario { get; set; }

        [Required(ErrorMessage = "Por favor, insira o {0}.")]
        [StringLength(200, ErrorMessage = "O campo {0} não pode exceder {1} carateres.")]
        public required string Nome { get; set; }

        [Required(ErrorMessage = "Por favor, insira o {0}.")]
        [StringLength(9, MinimumLength = 9, ErrorMessage = "O {0} deve ter exatamente {1} dígitos.")]
        public required string Nif { get; set; }

       

        [Required(ErrorMessage = "Por favor, insira o {0}.")]
        [EmailAddress(ErrorMessage = "Insira um endereço de {0} válido.")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Por favor, insira o {0}.")]
        [Phone(ErrorMessage = "Insira um {0} válido.")]
        public required string Telefone { get; set; }

        public bool Ativo { get; set; } = true;

        [Required(ErrorMessage = "Por favor, insira a {0}.")]
        [StringLength(100, ErrorMessage = "O campo {0} não pode exceder {1} carateres.")]
        public required string Morada { get; set; }

        [Required(ErrorMessage = "Por favor, insira o {0}.")]
        [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "Use o formato 0000-000.")]
        [Display(Name = "Código Postal")]
        public required string CodigoPostal { get; set; }

        [Required(ErrorMessage = "Por favor, insira a {0}.")]
        [StringLength(70, ErrorMessage = "O campo {0} não pode exceder {1} carateres.")]
        public required string Localidade { get; set; }

        public int ServicoFuncionarioId { get; set; }
        public ServicoFuncionario? Servico { get; set; }

    }
}
