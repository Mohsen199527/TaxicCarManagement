
using TaxiCarManagement_Api.Domain;

namespace TaxiCarManagement_Api.ValueObject;

public record DocumentInfo
{
    public DocumentInfo(
        string personalIdentity,
        string liceneseIdentity,
        DateOnly liceneseExpireAt,
        string passportNo,
        DateOnly passportExpireAt,
        string placeOfIssue,
        string registrationNo,
        string nationalNo)
    {
        if (string.IsNullOrWhiteSpace(personalIdentity))
            throw new DomainException("حقل رقم الهوية الشخصية فارغ");

        if (string.IsNullOrWhiteSpace(liceneseIdentity))
            throw new DomainException("حقل رقم رخصة القيادة فارغ");

        if (DateOnly.MinValue == liceneseExpireAt)
            throw new DomainException("حقل تاريخ انتهاء رخصة القيادة فارغ");

        if (string.IsNullOrWhiteSpace(passportNo))
            throw new DomainException("حقل رقم الجواز فارغ");

        if (DateOnly.MinValue == passportExpireAt)
            throw new DomainException("حقل تاريخ انتهاء الجواز فارغ");

        if (string.IsNullOrWhiteSpace(placeOfIssue))
            throw new DomainException("حقل مكان الإصدار فارغ");

        if (string.IsNullOrWhiteSpace(registrationNo))
            throw new DomainException("حقل رقم التسجيل فارغ");

        if (string.IsNullOrWhiteSpace(nationalNo))
            throw new DomainException("حقل الرقم الوطني فارغ");

        PersonalIdentity = personalIdentity;
        LiceneseIdentity = liceneseIdentity;
        LiceneseExpireAt = liceneseExpireAt;
        PassportNo = passportNo;
        PassportExpireAt = passportExpireAt;
        PlaceOfIssue = placeOfIssue;
        RegistrationNo = registrationNo;
        NationalNo = nationalNo;
    }

    public string PersonalIdentity { get; }
    public string LiceneseIdentity { get; }
    public DateOnly LiceneseExpireAt { get; }
    public string PassportNo { get; }
    public DateOnly PassportExpireAt { get; }
    public string PlaceOfIssue { get; }
    public string RegistrationNo { get; }
    public string NationalNo { get; }
}
