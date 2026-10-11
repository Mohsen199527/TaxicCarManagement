using TaxiCarManagement_Api.ValueObject;

namespace TaxiCarManagement_Api.Domain
{
    public class Driver
        : AggregateRoot
    {
        public PersonalInfo? PersonalInfo { get; private set; }
        public AddressInfo? AddressInfo { get; private set; }
        public DocumentInfo? OfficialDocuments { get; private set; }
        public ContactInfo? ContactInfo { get; private set; }
        public DriverState DriverState { get; private set; }
        public bool IsApproved { get; private set; }
        public Guid? ReviewBy { get; private set; }
        public DateTime? ReviewAt { get; private set; }

        public List<Guid> TaxiCarIds { get; private set; } = [];

        public static Driver Create(
            PersonalInfo personalInfo,
            AddressInfo addressInfo,
            DocumentInfo officialDocuments,
            ContactInfo contactInfo,
            List<Guid>? taxiCarIds = null,
            DriverState driverState = DriverState.Pending)
        => new Driver
        {
            Id = Guid.NewGuid(),
            CreateDate = DateTime.UtcNow,
            PersonalInfo = personalInfo,
            AddressInfo = addressInfo,
            ContactInfo = contactInfo,
            OfficialDocuments = officialDocuments,
            DriverState = driverState,
            TaxiCarIds = taxiCarIds ?? new List<Guid>()
        };

        public void UpdatePersonalInfo(PersonalInfo newPersonalInfo)
        {
            PersonalInfo = newPersonalInfo;
        }

        public void UpdateAddressInfo(AddressInfo addressInfo)
        {
            AddressInfo = addressInfo;
        }

        public void UpdateContactInfo(ContactInfo contactInfo)
        {
            ContactInfo = contactInfo;
        }

        public void UpdateOfficialDocuments(DocumentInfo officialDocuments)
        {
            OfficialDocuments = officialDocuments;
        }

        public void Approved(Guid reviewerId, DateTime reviewAt)
        {
            if (reviewerId == Guid.Empty)
                throw new DomainException("المستخدم غير صالح");

            if (DriverState != DriverState.Pending)
                throw new DomainException("تم الاجراء المسبق على هذا السائق");

            ReviewAt = reviewAt;
            ReviewBy = reviewerId;
            IsApproved = true;
            DriverState = DriverState.Active;
        }

        public void Reject(Guid reviewerId, DateTime reviewAt)
        {
            if (reviewerId == Guid.Empty)
                throw new DomainException("المستخدم غير صالح");

            if (DriverState != DriverState.Pending)
                throw new DomainException("تم الاجراء المسبق على هذا السائق");

            ReviewAt = reviewAt;
            ReviewBy = reviewerId;
            IsApproved = false;
        }

        public void Active()
        {
            if (!IsApproved)
                throw new DomainException("السائق غير موثق");

            DriverState = DriverState.Active;
        }

        public void Inactive()
        {
            if (!IsApproved)
                throw new DomainException("السائق غير موثق");

            DriverState = DriverState.Inactive;
        }
    }
}
