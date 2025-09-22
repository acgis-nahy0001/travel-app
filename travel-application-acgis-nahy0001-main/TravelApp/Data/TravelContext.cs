using Microsoft.EntityFrameworkCore;
 

namespace TravelApp.Data
{
    public class TravelContext : DbContext
    {
        public TravelContext(DbContextOptions<TravelContext> options) : base(options)
        {
        }

        public DbSet<Traveler> Travelers { get; set; }
        public DbSet<Destination> Destinations { get; set; }
        public DbSet<TripPlan> TripPlans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TripPlan>()
                .HasOne(tp => tp.Traveler)
                .WithMany(t => t.TripPlans)
                .HasForeignKey(tp => tp.TravelerId);

            modelBuilder.Entity<TripPlan>()
                .HasOne(tp => tp.Destination)
                .WithMany(d => d.TripPlans)
                .HasForeignKey(tp => tp.DestinationId);
        }
    }
}
