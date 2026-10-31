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
