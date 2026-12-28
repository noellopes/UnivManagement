using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AccommodationManagement
{
    public class ApplicationState
    {
        public int ApplicationStateId { get; set; }

        [Required(ErrorMessage = "Please enter the application state {0}")]
        [StringLength(50, ErrorMessage = "The application state {0} cannot exceed {1} characters.")]
        public required string Name { get; set; }
    }

    /// <summary>
    /// Fixed ids of the rows created with HasData in UniversityDbContext.
    /// Use these constants instead of "magic numbers" when comparing states.
    /// </summary>
    public static class ApplicationStateIds
    {
        public const int Submitted = 1;
        public const int WaitingList = 2;
        public const int Proposed = 3;
        public const int Confirmed = 4;
        public const int Cancelled = 5;
    }
}
