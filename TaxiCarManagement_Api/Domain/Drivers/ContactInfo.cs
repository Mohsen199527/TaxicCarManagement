
using TaxiCarManagement_Api.Domain;

namespace TaxiCarManagement_Api.ValueObject;

public record ContactInfo
{
    public ContactInfo(string phoneNo, string relativePhoneNo)
    {
        if (string.IsNullOrWhiteSpace(phoneNo))
            throw new DomainException("حقل رقم الهاتف فارغ");

        if (string.IsNullOrWhiteSpace(relativePhoneNo))
            throw new DomainException("حقل رقم الهاتف اقرب شخص فارغ");

        PhoneNo = phoneNo;
        RelativePhoneNo = relativePhoneNo;
    }

    public string PhoneNo { get; }
    public string RelativePhoneNo { get; }
}