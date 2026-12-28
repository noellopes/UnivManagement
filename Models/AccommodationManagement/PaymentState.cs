using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AccommodationManagement
{
    public class PaymentState
    {
        public int PaymentStateId { get; set; }

        [Required(ErrorMessage = "Please enter the payment state {0}")]
        [StringLength(50, ErrorMessage = "The payment state {0} cannot exceed {1} characters.")]
        public required string Name { get; set; }
    }

    /// <summary>
    /// Fixed ids of the rows created with HasData in UniversityDbContext.
    /// Use these constants instead of "magic numbers" when comparing states.
    /// </summary>
    public static class PaymentStateIds
    {
        public const int Pending = 1;
        public const int Paid = 2;
        public const int Overdue = 3;
        public const int Cancelled = 4;
    }
}
