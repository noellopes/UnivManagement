using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AccommodationManagement
{
    public class ResidenceState
    {
        public int ResidenceStateId { get; set; }

        [Required(ErrorMessage = "Please enter the residence state {0}")]
        [StringLength(50, ErrorMessage = "The residence state {0} cannot exceed {1} characters.")]
        public required string Name { get; set; }
    }

    /// <summary>
    /// Fixed ids of the rows created with HasData in UniversityDbContext.
    /// Use these constants instead of "magic numbers" when comparing states.
    /// </summary>
    public static class ResidenceStateIds
    {
        public const int Active = 1;
        public const int Inactive = 2;
    }
}
