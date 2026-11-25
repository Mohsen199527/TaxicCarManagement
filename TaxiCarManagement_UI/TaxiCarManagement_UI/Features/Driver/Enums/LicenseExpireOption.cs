public enum LicenseExpireOptions
{
    Valid = 1,
    Expired = 2,
    ExpiringWithin30Days = 3
}

public static class LicenseExpireOptionsExt
{
    public static string ToArabicLabel(this LicenseExpireOptions status) => status switch
    {
        LicenseExpireOptions.Expired => "منتهية",
        LicenseExpireOptions.ExpiringWithin30Days => " تنتهي خلال 30 يوماً",
        LicenseExpireOptions.Valid => "سارية",
        _ => status.ToString(),
    };
}