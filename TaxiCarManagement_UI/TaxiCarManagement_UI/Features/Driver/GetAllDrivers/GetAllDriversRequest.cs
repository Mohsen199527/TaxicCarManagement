

public record Request(
    string? Keyword,
    DriverState? DriverState,
    LicenseExpireOptions? LicenseFilter,
    int PageNo = 1,
    int RowsPerPage = 10);