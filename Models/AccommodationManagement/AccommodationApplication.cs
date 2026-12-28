using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UnivManagement.Models.AcademicManagement;

namespace UnivManagement.Models.AccommodationManagement
{
    public class AccommodationApplication
    {
        public int AccommodationApplicationId { get; set; }

        [Display(Name = "Student")]
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        [Display(Name = "Academic year")]
        public int AcademicYearId { get; set; }
        public AcademicYear? AcademicYear { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Submission date")]
        public DateTime SubmissionDate { get; set; }

        /// <summary>Distance from the student's home to the campus (km). Optional, filled in manually for now.</summary>
        [Range(0.0, 1000.0, ErrorMessage = "The {0} must be between {1} and {2} km.")]
        [Precision(7, 2)]
        [ModelBinder(typeof(InvariantDecimalModelBinder))]
        [Display(Name = "Distance to campus (km)")]
        public decimal? DistanceToCampus { get; set; }

        /// <summary>Filled in manually for now (later it will come from Group 7 - scholarships).</summary>
        [Display(Name = "Has scholarship")]
        public bool HasScholarship { get; set; }

        [Display(Name = "State")]
        public int ApplicationStateId { get; set; }
        public ApplicationState? ApplicationState { get; set; }
    }
}
