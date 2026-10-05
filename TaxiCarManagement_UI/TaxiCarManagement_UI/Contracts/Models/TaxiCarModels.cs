namespace TaxiCarManagement_UI.Contracts.Models
{
    public class AssignTaxiCarModel
    {
        public Guid OwnerId { get; set; }
        public Guid CarId { get; set; }
        public string ReferenceNumber { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string EngineNumber { get; set; } = string.Empty;
        public string VIN { get; set; } = string.Empty;
        public string PlateNumber { get; set; } = string.Empty;
        public DateTime? LastTaxiLicenseDate { get; set; }
        public DateTime? TechnicalInspection { get; set; }
        public DateTime? InsuranceExpireDate { get; set; }
    }

    public record AssignDriverModel(DateTime UpdateTime);
}
