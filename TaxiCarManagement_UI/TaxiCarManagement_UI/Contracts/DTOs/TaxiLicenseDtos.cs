namespace TaxiCarManagement_UI.Contracts.DTOs
{
    public record TaxiLicenseDto(
        string Car,
        string ReferenceNumber,
        string SerialNumber,
        string PlateNumber,
        string OwnerName,
        LicenseState LicenseState,
        HandOverState HandOverState);

    public record TaxiLicenseResponse(IReadOnlyList<TaxiLicenseDto> Drivers, int PageCount);

    public enum LicenseState
    {
        Expired = 1,
        Canceled = 2,
        Activate = 3,
    }

    public enum HandOverState
    {
        HandOver = 1,
        NotHandOver = 2,
    }
}
