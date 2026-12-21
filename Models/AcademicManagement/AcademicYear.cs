using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AcademicManagement;

/// <summary>
/// Academic year model class from Academic Management domain.
/// Represents a consecutive academic year interval, e.g. 2024/2025.
/// </summary>
public class AcademicYear {
    public int AcademicYearId { get; set; }

    /* START YEAR: */
    [Required(ErrorMessage = "O {0} é obrigatório.")]
    [Range(2000, 9999, ErrorMessage = "O {0} deve estar entre {1} e {2}.")]
    [Display(Name = "Início")]
    public int StartYear { get; set; }

    /* END YEAR: */
    [Required(ErrorMessage = "O {0} é obrigatório. | The {0} is required.")]
    [Range(2000, 9999, ErrorMessage = "O {0} deve estar entre {1} e {2}.")]
    [Display(Name = "Fim")]
    public int EndYear { get; set; }
}