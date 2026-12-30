using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UnivManagement.Models.AccommodationManagement
{
    public class Residence
    {
        public int ResidenceId { get; set; }

        [Required(ErrorMessage = "Please enter the residence {0}")]
        [StringLength(100, ErrorMessage = "The residence {0} cannot exceed {1} characters.")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Please enter the residence {0}")]
        [StringLength(200, ErrorMessage = "The residence {0} cannot exceed {1} characters.")]
        public required string Address { get; set; }

        [Display(Name = "Residence type")]
        public int ResidenceTypeId { get; set; }
        public ResidenceType? ResidenceType { get; set; }

        [Display(Name = "State")]
        public int ResidenceStateId { get; set; }
        public ResidenceState? ResidenceState { get; set; }

        public ICollection<ResidenceRoom>? Rooms { get; set; }

        /// <summary>
        /// Sum of the capacity of its rooms (calculated, not stored).
        /// The Rooms collection must be loaded with Include(r => r.Rooms).
        /// </summary>
        [NotMapped]
        [Display(Name = "Total capacity")]
        public int TotalCapacity => Rooms?.Sum(room => room.Capacity) ?? 0;
    }
}
