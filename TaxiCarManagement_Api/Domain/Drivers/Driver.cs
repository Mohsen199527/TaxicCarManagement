using TaxiCarManagement_Api.ValueObject;

namespace TaxiCarManagement_Api.Domain
{
    public class Driver
        : AggregateRoot
    {
        public required PersonalInfo PersonalInfo { get; set; }
        public required AddressInfo AddressInfo { get; set; }
        public required DocumentInfo OfficialDocuments { get; set; }
        public required ContactInfo ContactInfo { get; set; }
        public DriverState DriverState { get; set; }
        public bool IsApproved { get; set; }
        public Guid ApprovedBy { get; set; }

        public List<Guid> TaxiCarIds { get; set; } = [];

        public static Driver Create(
            PersonalInfo personalInfo,
            AddressInfo addressInfo,
            DocumentInfo officialDocuments,
            ContactInfo contactInfo,
            List<Guid>? taxiCarIds = null)
        => new Driver
        {
            Id = Guid.NewGuid(),
            CreateDate = DateTime.UtcNow,
            PersonalInfo = personalInfo,
            AddressInfo = addressInfo,
            ContactInfo = contactInfo,
            OfficialDocuments = officialDocuments,
            DriverState = DriverState.Pending,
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

        public void Approved()  
        {
            IsApproved = true;
            DriverState = DriverState.Active;
        }

        public void NoApproved()
        {
            IsApproved = false;
            DriverState = DriverState.Inactive;
        }

        public void Active()
            => DriverState = DriverState.Active;

        public void Inactive()
            => DriverState = DriverState.Inactive;
    }
}
