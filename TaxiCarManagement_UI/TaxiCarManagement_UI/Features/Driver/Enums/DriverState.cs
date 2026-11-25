public enum DriverState
{
    Pending = 1,
    Active = 2,
    Inactive = 3,
    Rejected = 4,
}

public static class DriverStateExt
{
    public static string ToArabicLabel(this DriverState state) => state switch
    {
        DriverState.Pending => "قيد المراجعة",
        DriverState.Active => "نشط",
        DriverState.Inactive => "غير نشط",
        DriverState.Rejected => "مرفوض",
        _ => state.ToString(),
    };
}