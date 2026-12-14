using System.Data.Entity;
using CarRentalApp.Models;

namespace CarRentalApp
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("UserDbConnection")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Rental> Rentals { get; set; }

    }
}
