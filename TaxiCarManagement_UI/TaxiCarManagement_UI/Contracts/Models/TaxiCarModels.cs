namespace TaxiCarManagement_UI.Contracts.Models
{
    public class AssignTaxiCarModel
    {
        public Guid OwnerId { get; set; }
        public Guid CarId { get; set; }
        public string ReferenceNumber { get; set; }
        public string SerialNumber { get; set; }
        public string EngineNumber { get; set; }
        public string VIN { get; set; }
        public string PlateNumber { get; set; }
        public DateTime? TechnicalInspection { get; set; }
        public DateTime? InsuranceExpireDate { get; set; }
    }

    public record AssignDriverModel(DateTime UpdateTime);

    // PUT /taxi-car-owner-transfer
    public class TransferTaxiCarOwnerModel
    {
        public Guid TaxiCarId { get; set; }
        public Guid CurrentOwnerId { get; set; }
        public Guid NewOwnerId { get; set; }
    }

    // POST /renew-taxicar-technical-inspection & POST /renew-taxicar-insurance
    public class RenewTaxiCarDocumentModel
    {
        public Guid TaxiCarId { get; set; }
        public DateOnly NewExpireDate { get; set; }   // يطابق Command(TaxiCarId, DateOnly NewExpireDate) في الـ API
    }
}
