public sealed record DriverFilter
{
    public string? Keyword { get; init; }
    public DriverState? DriverState { get; init; }
    public LicenseExpireOptions? LicenseExpireOption { get; init; }
}