using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models
{
    public class EstadoReserva
    {
        [Key]
        public int EstadoReservaId { get; set; }

        [Required(ErrorMessage = "Por favor, insira o {0}.")]
        [StringLength(100, ErrorMessage = "O campo {0} não pode exceder {1} carateres.")]
        [Display(Name = "Estado de Reserva")]
        public required string Nome { get; set; }
    }
}
