using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AccommodationManagement
{
    public class ResidenceType
    {
        public int ResidenceTypeId { get; set; }

        [Required(ErrorMessage = "Please enter the residence type {0}")]
        [StringLength(50, ErrorMessage = "The residence type {0} cannot exceed {1} characters.")]
        public required string Name { get; set; }

        [Display(Name = "Gender code")]
        [StringLength(1, ErrorMessage = "The {0} must have a single character.")]
        [RegularExpression("^[MF]$", ErrorMessage = "The {0} must be M (male), F (female) or empty (mixed).")]
        public string? GenderCode { get; set; }
    }

    /// <summary>
    /// Fixed ids of the rows created with HasData in UniversityDbContext.
    /// Use these constants instead of "magic numbers" when comparing states.
    /// </summary>
    public static class ResidenceTypeIds
    {
        public const int Female = 1;
        public const int Male = 2;
        public const int Mixed = 3;
    }
}
