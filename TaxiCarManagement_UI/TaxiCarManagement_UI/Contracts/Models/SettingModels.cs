namespace TaxiCarManagement_UI.Contracts.Models
{
    public record CreateSettingModel(string CompanyName, string Description, string CompanyLogoPath, string TaxiLicenseNotation);
    public record UpdateSettingModel(Guid Id, string CompanyName, string Description, string CompanyLogoPath, string TaxiLicenseNotation);
}