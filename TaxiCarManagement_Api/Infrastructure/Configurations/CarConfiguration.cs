using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Domain;

namespace TaxiCarManagement_Api.Infrastructure.Configurations
{
    public class CarConfiguration : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> entity)
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Company).HasMaxLength(100);
            entity.Property(c => c.Model).HasMaxLength(100);
            entity.Property(c => c.EnginCapacity);
            entity.Property(c => c.ReleaseYear);
        }
    }
}
