using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace UnivManagement.Models.AccommodationManagement
{
    public class MonthlyPayment
    {
        public int MonthlyPaymentId { get; set; }

        [Display(Name = "Contract")]
        public int ContractId { get; set; }
        public Contract? Contract { get; set; }

        /// <summary>Always the first day of the month the payment refers to.</summary>
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Reference month")]
        public DateTime ReferenceMonth { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Due date")]
        public DateTime DueDate { get; set; }

        [Range(0.01, 100000.0, ErrorMessage = "The {0} must be greater than zero.")]
        [Precision(10, 2)]
        [ModelBinder(typeof(InvariantDecimalModelBinder))]
        public decimal Amount { get; set; }

        [Range(0.0, 100000.0, ErrorMessage = "The {0} cannot be negative.")]
        [Precision(10, 2)]
        [ModelBinder(typeof(InvariantDecimalModelBinder))]
        [Display(Name = "Deposit")]
        public decimal DepositAmount { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Paid date")]
        public DateTime? PaidDate { get; set; }

        [Display(Name = "State")]
        public int PaymentStateId { get; set; }
        public PaymentState? PaymentState { get; set; }
    }
}

