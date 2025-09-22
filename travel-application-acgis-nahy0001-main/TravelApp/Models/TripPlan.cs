using System.ComponentModel.DataAnnotations.Schema;

using TravelApp.Data;
namespace TravelApp.Models;




    public class TripPlan
    {
        public int Id { get; set; }
        public int TravelerId { get; set; }
        public int DestinationId { get; set; }

        public Traveler Traveler { get; set; } = default!;
        public Destination Destination { get; set; } = default!;
    }

