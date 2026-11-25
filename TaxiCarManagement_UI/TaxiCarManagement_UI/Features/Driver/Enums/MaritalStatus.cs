public enum MaritalStatus
{
    Single,
    Married,
    Divorced,
    Widowed
}

public static class MaritalStatusExt
{
    public static string ToArabicLabel(this MaritalStatus status) => status switch
    {
        MaritalStatus.Single => "أعزب",
        MaritalStatus.Married => "متزوج",
        MaritalStatus.Divorced => "مطلق",
        MaritalStatus.Widowed => "أرمل",
        _ => status.ToString(),
    };
}
