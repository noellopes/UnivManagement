using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AcademicManagement
{
    public class City
    {

        public int CityId { get; set; }

        [Required(ErrorMessage = "A {0} é obrigatória.")]
        [StringLength(60, ErrorMessage = "A {0} não pode ter mais de {1} caracteres.")]
        [Display(Name = "Cidade")]
        public required string Name { get; set; }

        // Chave Estrangeira
        [Display(Name = "País")]
        public int CountryId { get; set; }

        public Country? Country { get; set; }
    }
}
