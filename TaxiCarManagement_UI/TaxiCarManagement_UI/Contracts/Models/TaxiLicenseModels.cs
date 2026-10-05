namespace TaxiCarManagement_UI.Contracts.Models
{
    public record CreateTaxiLicenseModel(
        Guid TaxiCarId,
        DateTime ExpireAt,
        decimal Paid,
        decimal FeeTotal,
        string Description);
}