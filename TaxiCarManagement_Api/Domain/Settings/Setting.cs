namespace TaxiCarManagement_Api.Domain
{
    public class Setting : AggregateRoot
    {
        public Guid Id { get; set; }
        public string? CompanyName { get; set; }
        public string? Description { get; set; }
        public string? CompanyLogoPath { get; set; }
        public string? TaxiLicenseNotation { get; set; }

        public static Setting Create(
            string? companyName,
            string? description,
            string? companyLogoPath,
            string? taxiLicenseNotation)
        => new Setting()
        {
            Id = Guid.NewGuid(),
            CreateDate = DateTime.UtcNow,
            CompanyName = companyName,
            Description = description,
            CompanyLogoPath = companyLogoPath,
            TaxiLicenseNotation = taxiLicenseNotation
        };
    }
}