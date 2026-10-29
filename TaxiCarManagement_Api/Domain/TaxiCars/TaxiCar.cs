
namespace TaxiCarManagement_Api.Domain;

public class TaxiCar : AggregateRoot
{
    public Guid CarId { get; private set; }

    public string? ReferenceNumber { get; private set; }
    public string? SerialNumber { get; private set; }
    public string? VIN { get; private set; }
    public string? PlateNumber { get; private set; }

    public DateOnly TechnicalInspection { get; private set; }
    public DateOnly InsuranceExpireDate { get; private set; }

    public Guid OwnerId { get; private set; }

    public Car? Car { get; private set; }


    public static TaxiCar Create(
        Guid ownerId,
        Guid carId,
        string referenceNumber,
        string serialNumber,
        string vin,
        string plateNumber,
        DateOnly technicalInspection,
        DateOnly insuranceExpireDate)
    {
        ValidateIdentity(
            carId,
            referenceNumber,
            serialNumber,
            vin,
            plateNumber);
        ValidateTechnicalInspection(technicalInspection);
        ValidateInsuranceExpireDate(insuranceExpireDate);

        if (ownerId == Guid.Empty)
            throw new DomainException("معرف مالك السيارة غير صالح");

        return new TaxiCar
        {
            Id = Guid.NewGuid(),
            CreateDate = DateTime.UtcNow,
            OwnerId = ownerId,
            CarId = carId,
            ReferenceNumber = referenceNumber.Trim(),
            SerialNumber = serialNumber.Trim(),
            VIN = vin.Trim(),
            PlateNumber = plateNumber.Trim(),
            TechnicalInspection = technicalInspection,
            InsuranceExpireDate = insuranceExpireDate
        };
    }

    public void UpdateDetails(
        Guid carId,
        string referenceNumber,
        string serialNumber,
        string vin,
        string plateNumber)
    {
        ValidateIdentity(
            carId,
            referenceNumber,
            serialNumber,
            vin,
            plateNumber);

        CarId = carId;
        ReferenceNumber = referenceNumber.Trim();
        SerialNumber = serialNumber.Trim();
        VIN = vin.Trim();
        PlateNumber = plateNumber.Trim();
    }

    public void ChangeOwner(Guid newOwnerId)
    {
        if (newOwnerId == Guid.Empty)
            throw new DomainException("معرف المالك الجديد غير صالح");

        if (OwnerId == newOwnerId)
            return;

        OwnerId = newOwnerId;
    }

    public void RenewTechnicalInspection(DateOnly expireDate)
    {
        ValidateTechnicalInspection(expireDate);
        TechnicalInspection = expireDate;
    }

    public void RenewInsuranceExpireDate(DateOnly expireDate)
    {
        ValidateInsuranceExpireDate(expireDate);
        InsuranceExpireDate = expireDate;
    }

    private static void ValidateIdentity(
        Guid carId,
        string referenceNumber,
        string serialNumber,
        string vin,
        string plateNumber)
    {
        if (carId == Guid.Empty)
            throw new DomainException("معرف السيارة غير صالح");

        if (string.IsNullOrWhiteSpace(referenceNumber))
            throw new DomainException("رقم الإشارة مطلوب");

        if (string.IsNullOrWhiteSpace(serialNumber))
            throw new DomainException("الرقم التسلسلي مطلوب");

        if (string.IsNullOrWhiteSpace(vin))
            throw new DomainException("رقم الهيكل مطلوب");

        if (string.IsNullOrWhiteSpace(plateNumber))
            throw new DomainException("رقم اللوحة مطلوب");
    }

    private static void ValidateTechnicalInspection(DateOnly date)
    {
        if (date == default)
            throw new DomainException("تاريخ الفحص الفني غير صالح");

        if (date <= DateOnly.FromDateTime(DateTime.Today))
            throw new DomainException(
                "يجب أن يكون تاريخ انتهاء الفحص الفني بعد تاريخ اليوم");
    }

    private static void ValidateInsuranceExpireDate(DateOnly date)
    {
        if (date == default)
            throw new DomainException("تاريخ انتهاء التأمين غير صالح");

        if (date <= DateOnly.FromDateTime(DateTime.Today))
            throw new DomainException(
                "يجب أن يكون تاريخ انتهاء التأمين بعد تاريخ اليوم");
    }
}
