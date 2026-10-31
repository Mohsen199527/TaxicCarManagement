namespace TaxiCarManagement_UI.Contracts.Models;

public class CreateSettingModel
{
    public string CompanyName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CompanyLogoPath { get; set; } = string.Empty;
    public string TaxiLicenseNotation { get; set; } = string.Empty;
}

public class UpdateSettingModel
{
    public Guid Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CompanyLogoPath { get; set; } = string.Empty;
    public string TaxiLicenseNotation { get; set; } = string.Empty;
}