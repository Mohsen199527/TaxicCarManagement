using TaxiCarManagement_UI.Features.Driver;

namespace TaxiCarManagement_UI.Contracts.DTOs
{
    /// <summary>سطر قائمة السائقين — يقابل GetAllDrivers.DriverDto في الـ API</summary>
    public record DriverDto(
        Guid Id,
        string? DriverImagePath,
        string FullName,
        string IdentityNumber,
        DateTime DateOfBirth,
        string Nationality,
        string FullAddress,
        string PhoneNumber,
        string? RelativePhoneNumber,
        string LicenseNumber,
        DateTime LicenseExpireDate,
        string CurrentJob,
        string DriverState);

    public record GetAllDriversResponse(IReadOnlyList<DriverDto> Drivers, int PageCount);

    /// <summary>أمر إنشاء سائق — يطابق CreateDriver.CreateDriverCommand في الـ API</summary>
    public record CreateDriverRequest(
        string? DriverImagePath,
        string FullName,
        string SureName,
        string MotherName,
        string PlaceOfBirth,
        DateTime DateOfBirth,
        MaritalStatus MaritalStatus,
        string CurrentJob,
        string Address,
        string Locality,
        string NearestLandMark,
        string IdentityNumber,
        string LicenseNumber,
        DateTime LicenseExpireDate,
        string PassportNo,
        DateTime PassportExpireDate,
        string PlaceOfIssue,
        string RegistrationNo,
        string NationalNo,
        string PhoneNumber,
        string RelativePhoneNumber);

    /// <summary>أمر تحديث سائق — يطابق UpdateDriver.UpdateDriverCommand في الـ API</summary>
    public record UpdateDriverRequest(
        Guid Id,
        string? DriverImagePath,
        string FullName,
        string SureName,
        string MotherName,
        string PlaceOfBirth,
        DateTime DateOfBirth,
        MaritalStatus MaritalStatus,
        string CurrentJob,
        string Address,
        string Locality,
        string NearestLandMark,
        string IdentityNumber,
        string LicenseNumber,
        DateTime LicenseExpireDate,
        string PassportNo,
        DateTime PassportExpireDate,
        string PlaceOfIssue,
        string RegistrationNo,
        string NationalNo,
        string PhoneNumber,
        string RelativePhoneNumber);

    public record DriverLookupDto(Guid Id, string DriverName);

    public record DriverBalanceDto(Guid Id, string DriverName, decimal Balance, DateTime LastTransactionAt);

    /// <summary>تفاصيل السائق الكاملة — يقابل GetDriverById.Response في الـ API (كل حقول الكيان الجذري)</summary>
    public record DriverDetailDto(
        Guid Id,
        string? DriverImagePath,
        // PersonalInfo
        string FullName,
        string SureName,
        string MotherName,
        string PlaceOfBirth,
        DateTime DateOfBirth,
        string Nationality,
        MaritalStatus MaritalStatus,
        string CurrentJob,
        // AddressInfo
        string Address,
        string Locality,
        string NearestLandMark,
        // DocumentInfo
        string IdentityNumber,
        string LicenseNumber,
        DateTime LicenseExpireDate,
        string PassportNo,
        DateTime PassportExpireDate,
        string PlaceOfIssue,
        string RegistrationNo,
        string NationalNo,
        // ContactInfo
        string PhoneNumber,
        string RelativePhoneNumber,
        // State
        DriverState DriverState,
        IReadOnlyList<Guid> TaxiCarIds)
    {
        public string FullNameWithSureName => $"{FullName} {SureName} {MotherName}";
    }
}
