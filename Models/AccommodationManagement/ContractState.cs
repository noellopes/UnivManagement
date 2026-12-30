using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AccommodationManagement
{
    public class ContractState
    {
        public int ContractStateId { get; set; }

        [Required(ErrorMessage = "Please enter the contract state {0}")]
        [StringLength(50, ErrorMessage = "The contract state {0} cannot exceed {1} characters.")]
        public required string Name { get; set; }
    }

    /// <summary>
    /// Fixed ids of the rows created with HasData in UniversityDbContext.
    /// Use these constants instead of "magic numbers" when comparing states.
    /// </summary>
    public static class ContractStateIds
    {
        public const int PendingSignature = 1;
        public const int Active = 2;
        public const int Terminated = 3;
        public const int Cancelled = 4;
    }
}
