using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure.Configurations;

namespace TaxiCarManagement_Api.Infrastructure
{
    public class AppDbContext
        : DbContext
    {
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<TaxiCar> TaxiCars { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<TaxiLicense> TaxiLicenses { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new DriverConfiguration());
            modelBuilder.ApplyConfiguration(new TaxiCarConfiguration());
            modelBuilder.ApplyConfiguration(new CarConfiguration());
            modelBuilder.ApplyConfiguration(new ReceiptConfiguration());
            modelBuilder.ApplyConfiguration(new TransactionConfiguration());
        }
    }
}
