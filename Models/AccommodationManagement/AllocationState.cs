using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AccommodationManagement
{
    public class AllocationState
    {
        public int AllocationStateId { get; set; }

        [Required(ErrorMessage = "Please enter the allocation state {0}")]
        [StringLength(50, ErrorMessage = "The allocation state {0} cannot exceed {1} characters.")]
        public required string Name { get; set; }
    }

    /// <summary>
    /// Fixed ids of the rows created with HasData in UniversityDbContext.
    /// Use these constants instead of "magic numbers" when comparing states.
    /// </summary>
    public static class AllocationStateIds
    {
        public const int Proposed = 1;
        public const int Confirmed = 2;
        public const int Active = 3;
        public const int Cancelled = 4;
        public const int Ended = 5;
    }
}

