namespace TaxiCarManagement_UI.Contracts.DTOs
{
    /// <summary>يطابق GetSetting.Response في الـ API (يتضمن Id اللازم للتحديث)</summary>
    public record SettingDto(
        Guid Id,
        string CompanyName,
        string Description,
        string CompanyLogoPath,
        string TaxiLicenseNotation);
}