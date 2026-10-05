namespace TaxiCarManagement_UI.Contracts.DTOs
{
    public record SettingDto(
        string CompanyName,
        string Description,
        string CompanyLogoPath,
        string TaxiLicenseNotation);
}