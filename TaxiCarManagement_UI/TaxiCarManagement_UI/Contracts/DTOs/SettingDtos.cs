namespace TaxiCarManagement_UI.Contracts.DTOs
{
    /// <summary>GET /settings لا يعيد Id، لذا نحتفظ به في الصفحة من آخر قراءة/تحديث</summary>
    public record SettingDto(
        string CompanyName,
        string Description,
        string CompanyLogoPath,
        string TaxiLicenseNotation);
}