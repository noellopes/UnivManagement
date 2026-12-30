using UnivManagement.Models;

namespace UnivManagement.ViewModels
{
    // A status with one page of its next statuses, and the next status that was just removed (to undo it)
    public class ServiceRequestStatusTransitionsViewModel
    {
        public required ServiceRequestStatus Status { get; set; }

        public required QueryOptions<ServiceRequestStatusTransition> TransitionsQueryOptions { get; set; }

        public ServiceRequestStatus? StatusRemoved { get; set; }
    }
}
