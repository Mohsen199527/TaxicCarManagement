namespace TaxiCarManagement_UI.Contracts.DTOs
{
    // // GET /driver/{driverId}/assigned-taxicars (includes owned + shared cars)
    public record DriverAssignedTaxiCarDto(
        Guid TaxiCarId,
        string PlateNumber,
        string Car,
        bool IsShared);

    // GET /get-taxicar-drivers — drivers linked to a taxi car (owner or shared)
    public record TaxiCarDriverDto(Guid Id, string FullName, string RelationShip);

    // GET /get-all-taxicars — every taxi car with its full information
    public record TaxiCarFullDto(
        Guid TaxiCarId,
        string PlateNumber,
        string ReferenceNumber,
        string SerialNumber,
        string VIN,
        string CarName,
        int ReleaseYear,
        DateTime TechnicalInspection,
        bool IsTechnicalInspectionExpired,
        DateTime InsuranceExpireDate,
        bool IsInsuranceExpired,
        DateTime AssignedAt,
        Guid OwnerId,
        string OwnerName,
        IReadOnlyList<string> SharedWith);

    // GET /taxicar-archive?taxiCarId=... — archive (history) of a taxi car
    public record TaxiCarArchiveDriverDto(Guid Id, string FullName, string RelationShip);

    public record TaxiCarArchiveLicenseDto(
        Guid Id,
        string DriverName,
        DateTime ExpiredAt,
        decimal Paid,
        decimal Total,
        string State,
        string HandOver,
        DateTime IssuedAt);

    public record TaxiCarArchiveDto(
        Guid TaxiCarId,
        string PlateNumber,
        string CarName,
        DateTime AssignedAt,
        IReadOnlyList<TaxiCarArchiveDriverDto> Drivers,
        IReadOnlyList<TaxiCarArchiveLicenseDto> Licenses);

    public record AssignedTaxiCarDto(
        Guid Id,
        string CarName,
        string ReferenceNumber,
        string SerialNumber,
        string PlateNumber,
        string EnginNumber,
        string VIN,
        DateTime LastTaxiLicense,
        DateTime TechnicalInspection,
        DateTime InsuranceExpiry);

}
