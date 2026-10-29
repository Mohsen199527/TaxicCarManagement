using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Domain;

namespace TaxiCarManagement_Api.Infrastructure.Configurations
{
    public class TaxiCarConfiguration : IEntityTypeConfiguration<TaxiCar>
    {
        public void Configure(EntityTypeBuilder<TaxiCar> entity)
        {
            entity.HasKey(tc => tc.Id);
            entity.Property(tc => tc.ReferenceNumber).HasMaxLength(100);
            entity.Property(tc => tc.SerialNumber).HasMaxLength(100);
            entity.Property(tc => tc.TechnicalInspection).HasColumnType("Date");
            entity.Property(tc => tc.InsuranceExpireDate).HasColumnType("Date");
            entity.Property(tc => tc.VIN).HasMaxLength(100);
            entity.Property(tc => tc.PlateNumber).HasMaxLength(20);
            entity.HasOne(tc => tc.Car)
                  .WithMany()
                  .HasForeignKey(tc => tc.CarId);
            // Consider value converters for OldOwners and DriverIds if needed
        }
    }
}
