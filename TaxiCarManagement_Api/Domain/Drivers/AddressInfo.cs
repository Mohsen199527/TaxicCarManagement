
using TaxiCarManagement_Api.Domain;

namespace TaxiCarManagement_Api.ValueObject;

public record AddressInfo
{
    public AddressInfo(
        string address,
        string locality,
        string nearestLandMark)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new DomainException("حقل العنوان فارغ");

        if (string.IsNullOrWhiteSpace(locality))
            throw new DomainException("حقل المحلة فارغ");

        if (string.IsNullOrWhiteSpace(nearestLandMark))
            throw new DomainException("حقل اقرب نقطة دالة فارغ");

        Address = address;
        Locality = locality;
        NearestLandMark = nearestLandMark;
    }

    public string Address { get; }
    public string Locality { get; }
    public string NearestLandMark { get; }
}
