using UnivManagement.Models;

namespace UnivManagement.ViewModels {
    // Data shown on the main page of the Requests and Administrative Services module
    public class ServiceRequestDashboardViewModel {
        public int TotalRequests { get; set; }

        public int OpenRequests { get; set; }

        public int ClosedRequests => TotalRequests - OpenRequests;

        // Open requests with nobody in charge
        public int UnassignedRequests { get; set; }

        // Average days between the creation and the closing of a request; null if none is closed
        public double? AverageDaysToClose { get; set; }

        public List<ServiceRequestCount> RequestsByStatus { get; set; } = new();

        public List<ServiceRequestCount> RequestsByType { get; set; } = new();

        public List<ServiceRequest> LatestRequests { get; set; } = new();

        public int PercentOfTotal(int count) {
            return TotalRequests == 0 ? 0 : count * 100 / TotalRequests;
        }

        // The id of the type with this name, or null if it does not exist
        public int? TypeId(string name) {
            return RequestsByType.FirstOrDefault(t => t.Name == name)?.Id;
        }
    }

    // A status or a type, with the number of requests that have it
    public class ServiceRequestCount {
        public int Id { get; set; }

        public required string Name { get; set; }

        public string Color { get; set; } = "secondary";

        public int Count { get; set; }
    }
}
