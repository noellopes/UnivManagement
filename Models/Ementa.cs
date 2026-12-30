using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models
{
    public class Ementa
    {
        public int EmentaId { get; set; }

        [Required(ErrorMessage = "Por favor, indique a {0}.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime Data { get; set; }

        [Display(Name = "Período")]
        [Required(ErrorMessage = "Por favor, escolha o período.")]
        public int PeriodoRefeicaoId { get; set; }

        [Display(Name = "Período")]
        public PeriodoRefeicao? PeriodoRefeicao { get; set; }
    }
}