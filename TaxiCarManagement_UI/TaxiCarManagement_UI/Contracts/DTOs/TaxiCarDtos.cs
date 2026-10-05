namespace TaxiCarManagement_UI.Contracts.DTOs
{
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
