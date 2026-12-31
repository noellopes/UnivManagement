using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AccommodationManagement
{
    public class Allocation : IValidatableObject
    {
        public int AllocationId { get; set; }

        [Display(Name = "Application")]
        public int AccommodationApplicationId { get; set; }
        public AccommodationApplication? AccommodationApplication { get; set; }

        [Display(Name = "Room")]
        public int ResidenceRoomId { get; set; }
        public ResidenceRoom? ResidenceRoom { get; set; }

        /// <summary>Funcionario that confirmed the allocation. Empty until it is confirmed.</summary>
        [Display(Name = "Confirmed by")]
        public int? ConfirmedById { get; set; }
        public Funcionario? ConfirmedBy { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Proposal date")]
        public DateTime ProposalDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Confirmation date")]
        public DateTime? ConfirmationDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Check-in date")]
        public DateTime? CheckInDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Check-out date")]
        public DateTime? CheckOutDate { get; set; }

        [Display(Name = "State")]
        public int AllocationStateId { get; set; }
        public AllocationState? AllocationState { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (CheckInDate != null && CheckOutDate != null && CheckOutDate < CheckInDate)
            {
                yield return new ValidationResult(
                    "The check-out date cannot be before the check-in date.",
                    new[] { nameof(CheckOutDate) });
            }
        }
    }
}
