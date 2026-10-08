namespace TaxiCarManagement_Api.Domain
{
    public class TaxiCar
        : AggregateRoot
    {
        public Guid CarId { get; private set; }
        public string? ReferenceNumber { get; private set; }
        public string? SerialNumber { get; set; }
        public string? EngineNumber { get; set; }
        public string? VIN { get; private set; }
        public string? PlateNumber { get; private set; }
        public DateTime? LastTaxiLicenseDate { get; private set; }
        public DateTime TechnicalInspection { get; private set; }
        public DateTime InsuranceExpireDate { get; private set; }
        public Guid OwnerId { get; private set; }
        public List<Guid> OldOwners { get; private set; } = [];

        public Car? Car { get; set; }

        public List<Guid>? TaxiLicenseIds { get; private set; } = [];
        public List<Guid> DriverIds { get; private set; } = [];

        public static TaxiCar Create(
            Guid ownerId,
            Guid carId,
            string referenceNumber,
            string serialNumber,
            string engineNumber,
            string vin,
            string plateNumber,
            DateTime lastTaxiLicenseDate,
            DateTime technicalInspection,
            DateTime insuranceExpireDate)
        {
            return new TaxiCar
            {
                OwnerId = ownerId,
                CarId = carId,
                ReferenceNumber = referenceNumber,
                SerialNumber = serialNumber,
                EngineNumber = engineNumber,
                VIN = vin,
                PlateNumber = plateNumber,
                LastTaxiLicenseDate = lastTaxiLicenseDate,
                TechnicalInspection = technicalInspection,
                InsuranceExpireDate = insuranceExpireDate
            };
        }

        public void Transfer(Guid newOwnerId)
        {
            OldOwners.Add(OwnerId);
            OwnerId = newOwnerId;
        }

        public void AddDriver(Guid driverId)
            => DriverIds.Add(driverId);

        public void RemoveDriver(Guid driverId)
            => DriverIds.Remove(driverId);

        public void AddOldOwner(Guid oldOwnerId)
            => OldOwners.Add(oldOwnerId);

        public void UpdateTaxiCar(TaxiCar updatedTaxiCar)
        {
            ReferenceNumber = updatedTaxiCar.ReferenceNumber;
            SerialNumber = updatedTaxiCar.SerialNumber;
            EngineNumber = updatedTaxiCar.EngineNumber;
            VIN = updatedTaxiCar.VIN;
            PlateNumber = updatedTaxiCar.PlateNumber;
            LastTaxiLicenseDate = updatedTaxiCar.LastTaxiLicenseDate;
            TechnicalInspection = updatedTaxiCar.TechnicalInspection;
            InsuranceExpireDate = updatedTaxiCar.InsuranceExpireDate;
        }

        public void AddTaxiLicense(Guid taxiLicenseId)
        {
            if (taxiLicenseId == Guid.Empty)
                throw new InvalidOperationException("Empty guid");

            TaxiLicenseIds?.Add(taxiLicenseId);
        }
    }
}
