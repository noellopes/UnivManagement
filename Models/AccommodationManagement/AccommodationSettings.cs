using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace UnivManagement.Models.AccommodationManagement
{
    /// <summary>
    /// General configuration of the module. The table always has exactly ONE row (id = 1),
    /// created with HasData, so it only has Index and Edit (no Create / Delete).
    /// </summary>
    public class AccommodationSettings
    {
        /// <summary>Id of the single row.</summary>
        public const int SingleRowId = 1;

        public int AccommodationSettingsId { get; set; }

        [Range(0.01, 100000.0, ErrorMessage = "The {0} must be greater than zero.")]
        [Precision(10, 2)]
        [ModelBinder(typeof(InvariantDecimalModelBinder))]
        [Display(Name = "Monthly fee")]
        public decimal MonthlyFee { get; set; }
    }
}
