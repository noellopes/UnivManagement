using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AcademicManagement
{
    /// <summary>
    /// Predefined country phone code reference data, selected by a Student.
    /// </summary>
    public class CountryPhoneCode
    {

            public int CountryPhoneCodeId { get; set; }

            [Required(ErrorMessage = "O {0} é obrigatório.")]
            [StringLength(60, ErrorMessage = "O {0} não pode ter mais de {1} caracteres.")]
            [Display(Name = "País")]
            public required string Name { get; set; }

            [Required(ErrorMessage = "O {0} é obrigatório.")]
            [StringLength(6, ErrorMessage = "O {0} não pode ter mais de {1} caracteres.")]
            [RegularExpression(@"^\+[0-9]{1,4}$", ErrorMessage = "O {0} deve começar por '+' e conter no máximo 4 dígitos.")]
            [Display(Name = "Indicativo")]
            public required string Code { get; set; }

            [Required(ErrorMessage = "A {0} é obrigatória.")]
            [StringLength(16, ErrorMessage = "A {0} não pode ter mais de {1} caracteres.")]
            [Display(Name = "Bandeira")]
            public required string Flag { get; set; }

        }
}
