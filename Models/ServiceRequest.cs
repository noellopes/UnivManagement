using System.ComponentModel.DataAnnotations;
using UnivManagement.Models.AcademicManagement;

namespace UnivManagement.Models
{
    public class ServiceRequest
    {
        public int ServiceRequestId { get; set; }

        [Required(ErrorMessage = "The {0} is required.")]
        [StringLength(150, MinimumLength = 5, ErrorMessage = "The {0} must have between {2} and {1} characters.")]
        public required string Title { get; set; }

        // Optional: for many requests (e.g. a certificate) the title is enough
        [StringLength(2000, ErrorMessage = "The {0} cannot exceed {1} characters.")]
        public string? Description { get; set; }

        [Display(Name = "Request type")]
        [Required(ErrorMessage = "The {0} is required.")]
        public int ServiceRequestTypeId { get; set; }

        [Display(Name = "Request type")]
        public ServiceRequestType? Type { get; set; }

        // Set by the server: new requests start with the first status of the list
        [Display(Name = "Status")]
        public int ServiceRequestStatusId { get; set; }

        public ServiceRequestStatus? Status { get; set; }

        // Student, teacher or employee: it decides which types can be asked for
        [Display(Name = "Requester type")]
        public RequesterRole RequesterRole { get; set; }

        // Who asks, when they are in the database. Name and email below are copied from their record,
        // so the request keeps them even if the record changes or is deleted
        [Display(Name = "Student")]
        public int? StudentId { get; set; }

        public Student? Student { get; set; }

        [Display(Name = "Employee")]
        public int? FuncionarioId { get; set; }

        public Funcionario? Funcionario { get; set; }

        [Display(Name = "Requester name")]
        [Required(ErrorMessage = "The {0} is required.")]
        [StringLength(200, ErrorMessage = "The {0} cannot exceed {1} characters.")]
        public required string RequesterName { get; set; }

        [Display(Name = "Requester email")]
        [Required(ErrorMessage = "The {0} is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid {0}.")]
        [StringLength(256, ErrorMessage = "The {0} cannot exceed {1} characters.")]
        public required string RequesterEmail { get; set; }

        [Display(Name = "Assigned to")]
        [StringLength(200, ErrorMessage = "The {0} cannot exceed {1} characters.")]
        public string? AssignedTo { get; set; }

        [Display(Name = "Created at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Last updated")]
        public DateTime? UpdatedAt { get; set; }

        [Display(Name = "Closed at")]
        public DateTime? ClosedAt { get; set; }

        // A request is closed when its status closes it (Resolved, Rejected or Cancelled); it cannot be reopened
        public bool IsClosed()
        {
            return ClosedAt != null || Status?.IsFinal == true;
        }

        // True when the requester is a student or employee chosen from the database
        public bool HasLinkedPerson()
        {
            return StudentId != null || FuncionarioId != null;
        }
    }
}
