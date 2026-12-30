using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Models.AcademicManagement;

namespace UnivManagement.Models.AccommodationManagement
{
    public class Contract : IValidatableObject
    {
        public int ContractId { get; set; }

        [Display(Name = "Allocation")]
        public int AllocationId { get; set; }
        public Allocation? Allocation { get; set; }

        [Display(Name = "School calendar")]
        public int SchoolCalendarId { get; set; }
        public SchoolCalendar? SchoolCalendar { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Start date")]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "End date")]
        public DateTime EndDate { get; set; }

        [Range(0.01, 100000.0, ErrorMessage = "The {0} must be greater than zero.")]
        [Precision(10, 2)]
        [ModelBinder(typeof(InvariantDecimalModelBinder))]
        [Display(Name = "Monthly fee")]
        public decimal MonthlyFee { get; set; }

        [Range(0.0, 100000.0, ErrorMessage = "The {0} cannot be negative.")]
        [Precision(10, 2)]
        [ModelBinder(typeof(InvariantDecimalModelBinder))]
        [Display(Name = "Deposit")]
        public decimal DepositAmount { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Signed date")]
        public DateTime? SignedDate { get; set; }

        [Display(Name = "State")]
        public int ContractStateId { get; set; }
        public ContractState? ContractState { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndDate < StartDate)
            {
                yield return new ValidationResult(
                    "The end date cannot be before the start date.",
                    new[] { nameof(EndDate) });
            }
        }
    }
}
