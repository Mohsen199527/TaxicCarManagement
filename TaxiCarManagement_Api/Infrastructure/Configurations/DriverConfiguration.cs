using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaxiCarManagement_Api.Domain;

namespace TaxiCarManagement_Api.Infrastructure.Configurations
{
    /// <summary>
    /// Maps the Driver aggregate to the "Drivers" table.
    /// Value objects (PersonalInfo, AddressInfo, DocumentInfo, ContactInfo) are
    /// owned types stored as columns in the same table. EF Core materializes them
    /// through their primary constructors, so no public setters are required.
    /// </summary>
    public class DriverConfiguration : IEntityTypeConfiguration<Driver>
    {
        public void Configure(EntityTypeBuilder<Driver> entity)
        {
            entity.ToTable("Drivers");

            entity.HasKey(d => d.Id);

            // ---- PersonalInfo (owned) -------------------------------------
            entity.OwnsOne(d => d.PersonalInfo, p =>
            {
                p.Property(x => x.FullName)
                    .HasColumnName("FullName")
                    .HasMaxLength(200)
                    .IsRequired();

                p.Property(x => x.SureName)
                    .HasColumnName("SureName")
                    .HasMaxLength(200)
                    .IsRequired();

                p.Property(x => x.MotherName)
                    .HasColumnName("MotherName")
                    .HasMaxLength(200)
                    .IsRequired();

                p.Property(x => x.POB)
                    .HasColumnName("PlaceOfBirth")
                    .HasMaxLength(200)
                    .IsRequired();

                p.Property(x => x.DOB)
                    .HasColumnName("DateOfBirth")
                    .IsRequired();

                p.Property(x => x.Nationality)
                    .HasColumnName("Nationality")
                    .HasMaxLength(100)
                    .IsRequired();

                p.Property(x => x.MaritalStatus)
                    .HasColumnName("MaritalStatus")
                    .HasConversion<string>()
                    .HasMaxLength(50)
                    .IsRequired();

                p.Property(x => x.CurrentJob)
                    .HasColumnName("CurrentJob")
                    .HasMaxLength(100)
                    .IsRequired();

                p.Property(x => x.DriverImagePath)
                    .HasColumnName("DriverImagePath")
                    .HasMaxLength(500)
                    .IsRequired();
            });

            // ---- AddressInfo (owned) --------------------------------------
            entity.OwnsOne(d => d.AddressInfo, a =>
            {
                a.Property(x => x.Address)
                    .HasColumnName("Address")
                    .HasMaxLength(500)
                    .IsRequired();

                a.Property(x => x.Locality)
                    .HasColumnName("Locality")
                    .HasMaxLength(200)
                    .IsRequired();

                a.Property(x => x.NearestLandMark)
                    .HasColumnName("NearestLandMark")
                    .HasMaxLength(200)
                    .IsRequired();
            });

            // ---- DocumentInfo / OfficialDocuments (owned) -----------------
            entity.OwnsOne(d => d.OfficialDocuments, o =>
            {
                o.Property(x => x.PersonalIdentity)
                    .HasColumnName("IdentityNumber")
                    .HasMaxLength(50)
                    .IsRequired();

                o.Property(x => x.LiceneseIdentity)
                    .HasColumnName("LicenseNumber")
                    .HasMaxLength(50)
                    .IsRequired();

                o.Property(x => x.LiceneseExpireAt)
                    .HasColumnName("LicenseExpireDate")
                    .IsRequired();

                o.Property(x => x.PassportNo)
                    .HasColumnName("PassportNo")
                    .HasMaxLength(50)
                    .IsRequired();

                o.Property(x => x.PassportExpireAt)
                    .HasColumnName("PassportExpireDate")
                    .IsRequired();

                o.Property(x => x.PlaceOfIssue)
                    .HasColumnName("PlaceOfIssue")
                    .HasMaxLength(200)
                    .IsRequired();

                o.Property(x => x.RegistrationNo)
                    .HasColumnName("RegistrationNo")
                    .HasMaxLength(50)
                    .IsRequired();

                o.Property(x => x.NationalNo)
                    .HasColumnName("NationalNo")
                    .HasMaxLength(50)
                    .IsRequired();
            });

            // ---- ContactInfo (owned) --------------------------------------
            entity.OwnsOne(d => d.ContactInfo, c =>
            {
                c.Property(x => x.PhoneNo)
                    .HasColumnName("PhoneNumber")
                    .HasMaxLength(20)
                    .IsRequired();

                c.Property(x => x.RelativePhoneNo)
                    .HasColumnName("RelativePhoneNumber")
                    .HasMaxLength(20)
                    .IsRequired();
            });

            // ---- Scalar domain properties ---------------------------------
            entity.Property(d => d.DriverState)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(d => d.IsApproved)
                .IsRequired();

            entity.Property(d => d.ApprovedBy);

            entity.Property(d => d.CreateDate)
                .IsRequired();

            entity.Property(d => d.UpdateDate);

            // ---- TaxiCarIds ------------------------------------------------
            // EF Core 9 + SQL Server: native primitive-collection mapping to a
            // JSON column (queryable via JSON_VALUE / OPENJSON). The domain
            // type stays List<Guid>; no value converter is required.
            entity.Property(d => d.TaxiCarIds)
                  .HasColumnType("nvarchar(max)")
                  .IsRequired();

            entity.Metadata
                .FindProperty(nameof(Driver.TaxiCarIds))!
                .SetElementType(typeof(Guid));
        }
    }
}
