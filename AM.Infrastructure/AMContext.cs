using ApplicationCore.Domain;
using Microsoft.EntityFrameworkCore;

namespace AM.Infrastructure

{
    public class AMContext:DbContext
    {
        //Entities
        public DbSet<Flight> Flights { get; set; }
        public DbSet<Passenger> Passengers { get; set; }
        public DbSet<Staff> Staff { get; set; }
        public DbSet<Traveller> Travellers { get; set; }
        public DbSet<Plane> Plane { get; set; }
        
        //Data Base Connection
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=../AM.Infrastructure/AirportManagement.db");
            base.OnConfiguring(optionsBuilder);        }
    }

}