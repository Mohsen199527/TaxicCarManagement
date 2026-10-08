
namespace TaxiCarManagement_Api.ValueObject;

public record DocumentInfo(
        string PersonalIdentity,
        string LiceneseIdentity,
        DateOnly LiceneseExpireAt,
        string PassportNo,
        DateOnly PassportExpireAt,
        string PlaceOfIssue,
        string RegistrationNo,
        string NationalNo);
