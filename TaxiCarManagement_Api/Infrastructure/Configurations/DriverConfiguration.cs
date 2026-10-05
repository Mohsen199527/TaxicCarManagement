using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Domain;

namespace TaxiCarManagement_Api.Infrastructure.Configurations
{
    public class DriverConfiguration : IEntityTypeConfiguration<Driver>
    {
        public void Configure(EntityTypeBuilder<Driver> entity)
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.FullName).HasMaxLength(200);
            entity.Property(d => d.IdentityNumber).HasMaxLength(50);
            entity.Property(d => d.PhoneNumber).HasMaxLength(20);
            entity.Property(d => d.PhoneNumber2).HasMaxLength(20);
            entity.Property(d => d.PhoneNumber3).HasMaxLength(20);
            entity.Property(d => d.LicenseNumber).HasMaxLength(50);
            entity.Property(d => d.DriverImagePath).HasMaxLength(500);
            entity.Property(d => d.FullAddress).HasMaxLength(500);
            entity.Property(d => d.Gender).HasMaxLength(20);
            entity.Property(d => d.CurrentJob).HasMaxLength(100);
            entity.Property(e => e.DriverState)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();
            // Consider value converter for TaxiCarIds if needed
        }
    }
}
