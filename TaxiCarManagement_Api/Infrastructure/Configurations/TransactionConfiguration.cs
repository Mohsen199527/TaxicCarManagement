using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Domain;

namespace TaxiCarManagement_Api.Infrastructure.Configurations
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> entity)
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Debitor).HasColumnType("decimal(18,2)");
            entity.Property(t => t.Creditor).HasColumnType("decimal(18,2)");

            entity.Property(e => e.TransactionType)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            entity.HasOne(t => t.Driver)
                  .WithMany()
                  .HasForeignKey(t => t.DriverId);
        }
    }
}
