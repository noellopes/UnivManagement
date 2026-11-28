using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AcademicManagement
{

    /// <summary>
    /// País de residência — tabela de referência.
    /// </summary>
    public class Country
    {
 
        public int CountryId { get; set; }

        /* Nome completo do país */
        [Required(ErrorMessage = "O {0} é obrigatório.")]
        [StringLength(60, ErrorMessage = "O {0} não pode ter mais de {1} caracteres.")]
        [Display(Name = "País")]
        public required string Name { get; set; }

        /* Código (PT, BR, ES) */
        [Required(ErrorMessage = "O {0} é obrigatório.")]
        [StringLength(2, MinimumLength = 2, ErrorMessage = "O {0} deve ter exatamente {1} caracteres.")]
        [Display(Name = "Código ISO")]
        public required string IsoCode { get; set; }


        /* Navigation — um país tem muitas cidades */
        public ICollection<City> Cities { get; set; } = new List<City>();
    }
}
