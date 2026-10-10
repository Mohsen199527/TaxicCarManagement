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
        public Guid? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }

        public List<Guid> TaxiCarIds { get; set; } = [];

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

        public void Approved(Guid approverId, DateTime approvedAt)
        {
            if (approverId == Guid.Empty)
                throw new DomainException("approver id is empty");

            ApprovedAt = approvedAt;
            ApprovedBy = approverId;
            IsApproved = true;
            DriverState = DriverState.Active;
        }

        public void NoApproved(Guid approverId, DateTime approvedAt)
        {
            if (approverId == Guid.Empty)
                throw new DomainException("approver id is empty");

            ApprovedAt = approvedAt;
            ApprovedBy = approverId;
            IsApproved = false;
            DriverState = DriverState.Inactive;
        }

        public void Active()
            => DriverState = DriverState.Active;

        public void Inactive()
            => DriverState = DriverState.Inactive;
    }
}
