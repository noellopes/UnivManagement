using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace UnivManagement.Models
{
    // A status a request can move to from another status (for example from Submitted to In progress)
    [PrimaryKey(nameof(FromStatusId), nameof(ToStatusId))]
    public class ServiceRequestStatusTransition
    {
        [Display(Name = "From")]
        [Required(ErrorMessage = "The {0} is required.")]
        public int FromStatusId { get; set; }

        [Display(Name = "From")]
        public ServiceRequestStatus? From { get; set; }

        [Display(Name = "Next status")]
        [Required(ErrorMessage = "The {0} is required.")]
        public int ToStatusId { get; set; }

        [Display(Name = "Next status")]
        public ServiceRequestStatus? To { get; set; }
    }
}
