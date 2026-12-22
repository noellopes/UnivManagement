using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models
{
    public class ServicoFuncionario
    {
        public int ServicoFuncionarioId { get; set; }

        [Required(ErrorMessage = "Por favor, insira o {0}.")]
        [StringLength(200, ErrorMessage = "O campo {0} não pode exceder {1} carateres.")]
        public required string Nome { get; set; }

        public bool Ativo { get; set; } = true;

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        // Propriedade de navegação inversa:
        public ICollection<Funcionario>? Funcionarios { get; set; }
    }
}
