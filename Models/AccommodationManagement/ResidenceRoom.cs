using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AccommodationManagement
{
    public class ResidenceRoom
    {
        public int ResidenceRoomId { get; set; }

        [Display(Name = "Residence")]
        public int ResidenceId { get; set; }
        public Residence? Residence { get; set; }

        [Required(ErrorMessage = "Please enter the room {0}")]
        [StringLength(10, ErrorMessage = "The room {0} cannot exceed {1} characters.")]
        public required string Number { get; set; }

        [Range(-2, 30, ErrorMessage = "The {0} must be between {1} and {2}.")]
        public int Floor { get; set; }

        [Range(1, 10, ErrorMessage = "The {0} must be between {1} and {2}.")]
        public int Capacity { get; set; } = 1;
    }
}
