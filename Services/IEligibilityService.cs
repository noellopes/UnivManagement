using UnivManagement.Models;

namespace UnivManagement.Services
{
    public interface IEligibilityService
    {
        // True if the student can ask for the service
        Task<bool> IsEligibleAsync(ServiceRequestCatalogItem item, int? studentId);
    }
}
