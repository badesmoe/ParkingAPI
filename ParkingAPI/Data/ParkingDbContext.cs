using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using ParkingAPI.Models;

namespace ParkingAPI.Data
{
    public class ParkingDbContext : DbContext
    {
        public ParkingDbContext(DbContextOptions<ParkingDbContext> options) : base(options)
        {
        }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Parking> Parkings { get; set; }
        public DbSet<User> User { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Color>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(100);
                e.HasIndex(x => x.Name).IsUnique();
            });

            modelBuilder.Entity<ChassisType>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(100);
                e.HasIndex(x => x.Name).IsUnique();
            });

            modelBuilder.Entity<Make>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(100);
                e.HasIndex(x => x.Name).IsUnique();
            });

            modelBuilder.Entity<Model>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(100);
                e.HasIndex(x => new { x.MakeId, x.Name }).IsUnique();
            });

            modelBuilder.Entity<Variant>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(100);
                e.HasIndex(x => new { x.ModelId, x.Name }).IsUnique();
            });

            modelBuilder.Entity<Car>(e =>
            {
                e.Property(c => c.LicensePlate).HasMaxLength(20);
                e.HasIndex(c => c.LicensePlate).IsUnique();
            });
        }
    }
}