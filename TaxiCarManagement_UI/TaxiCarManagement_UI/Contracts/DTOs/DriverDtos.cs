namespace TaxiCarManagement_UI.Contracts.DTOs
{
    public record DriverDto(Guid Id,
        string? DriverImagePath,
        string FullName,
        string IdentityNumber,
        DateTime DateOfBirth,
        string Gender,
        string FullAddress,
        string PhoneNumber,
        string? PhoneNumber2,
        string? PhoneNumber3,
        string LicenseNumber,
        DateTime LicenseExpireDate,
        string CurrentJob);

    public record GetAllDriversResponse(IReadOnlyList<DriverDto> Drivers, int PageCount);
    public record DriverLookupDto(Guid Id, string FullName);
    public record DriverBalanceDto(Guid Id, string DriverName, decimal Balance, DateTime LastTransactionAt);
}
