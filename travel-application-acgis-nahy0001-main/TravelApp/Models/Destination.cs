using TravelApp.Data;

namespace TravelApp.Models;


    public class Destination
    {
        public int DestinationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ExperienceType { get; set; } = string.Empty;
        public double CostEstimate { get; set; }
        public List<TripPlan> TripPlans { get; set; } = new();
    }

