using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UnivManagement.Models
{
    public class CarteiraDigital
    {
        public int CarteiraDigitalId { get; set; }

        [Required(ErrorMessage = "O saldo é obrigatório.")]
        [Range(0, 999999.99, ErrorMessage = "O saldo tem de estar entre {1} e {2}.")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Saldo { get; set; } = 0;

        [Required(ErrorMessage = "A moeda é obrigatória.")]
        [StringLength(10, ErrorMessage = "A moeda não pode exceder {1} carateres.")]
        public string Moeda { get; set; } = "EUR";

        public bool Ativo { get; set; } = true;

        [Required(ErrorMessage = "O cliente é obrigatório.")]
        [Display(Name = "Cliente")]
        public int? ClienteId { get; set; }
    }
}