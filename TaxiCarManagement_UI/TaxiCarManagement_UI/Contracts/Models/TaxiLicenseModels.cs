namespace TaxiCarManagement_UI.Contracts.Models
{
    /// <summary>يطابق CreateTaxiLicense.CreateTaxiLicenseCommand في الـ API حرفيًا (DriverId + TaxiCarId + ExpireAt + Paid + FeeTotal + Description)</summary>
    public record CreateTaxiLicenseModel(
        Guid DriverId,
        Guid TaxiCarId,
        DateTime ExpireAt,
        decimal Paid,
        decimal FeeTotal,
        string Description);
}