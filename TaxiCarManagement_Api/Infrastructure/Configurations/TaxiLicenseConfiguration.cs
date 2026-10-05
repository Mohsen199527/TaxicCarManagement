using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaxiCarManagement_Api.Domain;

namespace TaxiCarManagement_Api.Infrastructure.Configurations
{
    public class TaxiLicenseConfiguration
        : IEntityTypeConfiguration<TaxiLicense>
    {
        public void Configure(EntityTypeBuilder<TaxiLicense> entity)
        {
            entity.HasKey(e => new { e.DriverId, e.TaxiCarId });

            entity.Property(e => e.ExpiredAt)
                  .IsRequired();

            entity.Property(e => e.Paid)
                  .HasColumnType("decimal(18,2)")
                  .IsRequired();

            entity.Property(e => e.Total)
                  .HasColumnType("decimal(18,2)")
                  .IsRequired();

            entity.Property(e => e.LicenseState)
                  .HasConversion<string>()
                  .HasMaxLength(50)
                  .IsRequired();

            entity.Property(e => e.HandOverState)
                  .HasConversion<string>()
                  .HasMaxLength(50)
                  .IsRequired();

            // Relationships

            entity.HasOne(e => e.Driver)
                  .WithMany() // or .WithMany(d => d.Licenses) if you have collection
                  .HasForeignKey(e => e.DriverId);

            entity.HasOne(e => e.TaxiCar)
                  .WithMany() // or .WithMany(c => c.DriverLicenses)
                  .HasForeignKey(e => e.TaxiCarId);
        }
    }
}
