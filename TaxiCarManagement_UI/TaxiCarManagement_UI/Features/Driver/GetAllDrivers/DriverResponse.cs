using TaxiCarManagement_UI.Features.Driver.GetAllDrivers;

public record DriverResponse(
    Guid Id,

    // Personal information
    string? DriverImagePath,
    string FullName,
    string SureName,
    string MotherName,
    string POB,
    DateOnly DOB,
    string Nationality,
    string CurrentJob,

    // Documents
    string IdentityNumber,
    string LicenseNumber,
    DateOnly LicenseExpireDate,
    string PassportNo,
    DateOnly PassportExpireDate,
    string PlaceOfIssue,
    string RegistrationNo,
    string NationalNo,

    // Address
    string FullAddress,

    // Contact
    string PhoneNumber,
    string? RelativePhoneNumber,

    // State
    DriverState DriverState,
    bool IsApproved,
    Guid? ReviewBy,
    DateTime? ReviewAt,

    // Financial
    decimal OpeningBalance,
    decimal Balance,

    // Audit
    DateTime CreateDate,
    DateTime? UpdateDate,

    // Taxi cars
    IEnumerable<TaxiCarResponse> TaxiCars
);

public record TaxiCarResponse(
    string PlateNumber,
    string Car,
    int ReleaseYear,
    string ReferenceNumber,
    DateOnly TechnicalInspectionExpireDate,
    DateOnly InsuranceExpireDate,
    string SerialNumber,
    string VIN,
    string EngineCapacity,
    bool IsOwner
);

public static class DriverModelExt
{

public static DriverModel ToModel(this DriverResponse response)
    => new()
    {
        Id = response.Id,

        // Personal information
        DriverImagePath = response.DriverImagePath,
        FullName = response.FullName,
        SureName = response.SureName,
        MotherName = response.MotherName,
        POB = response.POB,
        DOB = response.DOB,
        Nationality = response.Nationality,
        CurrentJob = response.CurrentJob,

        // Address
        FullAddress = response.FullAddress,

        // Documents
        IdentityNumber = response.IdentityNumber,
        LicenseNumber = response.LicenseNumber,
        LicenseExpireDate = response.LicenseExpireDate,
        PassportNo = response.PassportNo,
        PassportExpireDate = response.PassportExpireDate,
        PlaceOfIssue = response.PlaceOfIssue,
        RegistrationNo = response.RegistrationNo,
        NationalNo = response.NationalNo,

        // Contact
        PhoneNumber = response.PhoneNumber,
        RelativePhoneNumber = response.RelativePhoneNumber,

        // State
        DriverState = response.DriverState,
        IsApproved = response.IsApproved,
        ReviewBy = response.ReviewBy,
        ReviewAt = response.ReviewAt,

        // Financial
        OpeningBalance = response.OpeningBalance,
        Balance = response.Balance,

        // Audit
        CreateDate = response.CreateDate,
        UpdateDate = response.UpdateDate,

        // Taxi cars
        TaxiCars = response.TaxiCars
            .Select(car => car.ToModel())
            .ToList()
    };

public static TaxiCarModel ToModel(this TaxiCarResponse response)
    => new()
    {
        PlateNumber = response.PlateNumber,
        Car = response.Car,
        ReleaseYear = response.ReleaseYear,
        ReferenceNumber = response.ReferenceNumber,
        TechnicalInspectionExpireDate = response.TechnicalInspectionExpireDate,
        InsuranceExpireDate = response.InsuranceExpireDate,
        SerialNumber = response.SerialNumber,
        VIN = response.VIN,
        EngineCapacity = response.EngineCapacity,
        IsOwner = response.IsOwner
    };

}
