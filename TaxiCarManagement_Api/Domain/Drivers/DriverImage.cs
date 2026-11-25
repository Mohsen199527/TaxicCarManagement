
using TaxiCarManagement_Api.Domain;

namespace TaxiCarManagement_Api.ValueObject;

public record DriverImage
{
    public DriverImage(string profile, string avatar, byte[] imageHash)
    {
        if (string.IsNullOrWhiteSpace(profile))
            throw new DomainException("مسار صورة الشخصية غير موجودة");

        if (string.IsNullOrWhiteSpace(avatar))
            throw new DomainException("مسار ايقونة السائق غير موجودة");

        Profile = profile;
        Avatar = avatar;
        ImageHash = imageHash;
    }

    public string Profile { get; }
    public string Avatar { get; }
    public byte[] ImageHash { get; }
}