namespace TaxiCarManagement_UI.Contracts.DTOs
{
    /// <summary>نفس TaxiLicenseDto في GetAllTaxiLicenses.cs بالـ API (كل الحقول، بدون ReferenceNumber/SerialNumber)</summary>
    public record TaxiLicenseDto(
        Guid Id,
        string DriverName,
        string Car,
        string PlateNumber,
        decimal Total,
        decimal Paid,
        DateTime ExpiredAt,
        DateTime CreateDate,
        LicenseState LicenseState,
        HandOverState HandOverState)
    {
        public decimal Remaining => Total - Paid;
    }

    /// <summary>استجابة GET /taxi-licenses — كل التصاريح من الأحدث إلى الأقدم</summary>
    public record TaxiLicenseResponse(IReadOnlyList<TaxiLicenseDto> Licenses, int PageCount);

    /// <summary>سجل سيارة السائق المرتبطة — يقابل GetDriverAssignedTaxiCars.Response في الـ API</summary>
    // public record DriverAssignedTaxiCarDto(
    //     Guid TaxiCarId,
    //      string PlateNumber,
    //       string Car,
    //        bool IsShared);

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
