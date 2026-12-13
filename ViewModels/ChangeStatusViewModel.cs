using System.ComponentModel.DataAnnotations;

namespace UnivManagement.ViewModels {
    // What the form that changes the status of a request sends
    public class ChangeStatusViewModel {
        public int ServiceRequestId { get; set; }

        public int NewStatusId { get; set; }

        // Until there is a login, the employee who makes the change is chosen from a list
        [Display(Name = "Done by")]
        [Required(ErrorMessage = "Please choose who is making the change.")]
        public int? FuncionarioId { get; set; }

        [StringLength(500, ErrorMessage = "The {0} cannot exceed {1} characters.")]
        public string? Note { get; set; }
    }
}
