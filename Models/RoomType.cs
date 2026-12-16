using System.ComponentModel.DataAnnotations;
namespace UnivManagement.Models
{
    public enum TipoEquipamento
    {
        [Display(Name = "Geral (sem equipamento específico)")]
        Geral = 0,

        [Display(Name = "Informática (com computadores)")]
        Informatica = 1,

        [Display(Name = "Saúde (laboratório)")]
        Saude = 2,

        [Display(Name = "Sala de Artes")]
        Artes = 3
    }

    public class RoomType
    {

        public int RoomTypeId { get; set; }

        [Required(ErrorMessage = "Por favor, indique a {0}.")]
        [Display(Name = "Designação")]
        [StringLength(50, ErrorMessage = "A {0} não pode exceder {1} caracteres.")]
        public required string Designacao { get; set; }

        [Required(ErrorMessage = "Por favor, selecione o {0}.")]
        [Display(Name = "Tipo de Equipamento")]
        public TipoEquipamento TipoEquipamento { get; set; } = TipoEquipamento.Geral;

    }
}
