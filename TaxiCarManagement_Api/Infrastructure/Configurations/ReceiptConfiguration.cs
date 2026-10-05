using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Domain;

namespace TaxiCarManagement_Api.Infrastructure.Configurations
{
    public class ReceiptConfiguration : IEntityTypeConfiguration<Receipt>
    {
        public void Configure(EntityTypeBuilder<Receipt> entity)
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Amount).HasColumnType("decimal(18,2)");
            entity.Property(r => r.Description).HasMaxLength(500);
            entity.HasOne(r => r.Driver)
                  .WithMany()
                  .HasForeignKey(r => r.DriverId);
        }
    }
}
