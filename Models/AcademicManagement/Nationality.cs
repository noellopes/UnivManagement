using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AcademicManagement
{
    /// <summary>
    /// Predefined nationality reference data, selected by a Student.
    /// </summary>
    public class Nationality
    {
        public int NationalityId { get; set; }

        [Required(ErrorMessage = "A {0} é obrigatória.")]
        [StringLength(60, ErrorMessage = "A {0} não pode ter mais de {1} caracteres.")]
        [Display(Name = "Nacionalidade")]
        public required string Name { get; set; }
    }
}
