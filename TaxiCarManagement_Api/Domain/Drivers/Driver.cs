using TaxiCarManagement_Api.ValueObject;

namespace TaxiCarManagement_Api.Domain
{
    public class Driver : AggregateRoot
    {
        public DriverImage? Image { get; set; }
        public PersonalInfo? PersonalInfo { get; private set; }
        public AddressInfo? AddressInfo { get; private set; }
        public DocumentInfo? OfficialDocuments { get; private set; }
        public ContactInfo? ContactInfo { get; private set; }

        public DriverState DriverState { get; private set; } = DriverState.Pending;

        public bool IsApproved { get; private set; }

        public Guid? ReviewBy { get; private set; }
        public DateTime? ReviewAt { get; private set; }
        public decimal OpeningBalance { get; private set; }
        public decimal Balance { get; private set; }
        public DateTime LastTransaction { get; private set; }

        public DriverImageProcessingStatus ImageProcessingStatus { get; set; } = DriverImageProcessingStatus.None;
        public string? FailureReason { get; private set; }

        private readonly List<Guid> _ownerTaxiCarIds = [];
        private readonly List<Guid> _sharedTaxiCarIds = [];

        public IReadOnlyList<Guid> OwnerTaxiCarIds =>
            _ownerTaxiCarIds.AsReadOnly();

        public IReadOnlyList<Guid> SharedTaxiCarIds =>
            _sharedTaxiCarIds.AsReadOnly();

        public static Driver Create(
            PersonalInfo personalInfo,
            AddressInfo addressInfo,
            DocumentInfo officialDocuments,
            ContactInfo contactInfo,
            decimal openingBalance)
        {
            ArgumentNullException.ThrowIfNull(personalInfo);
            ArgumentNullException.ThrowIfNull(addressInfo);
            ArgumentNullException.ThrowIfNull(officialDocuments);
            ArgumentNullException.ThrowIfNull(contactInfo);

            return new Driver
            {
                Id = Guid.NewGuid(),
                CreateDate = DateTime.UtcNow,
                PersonalInfo = personalInfo,
                AddressInfo = addressInfo,
                OfficialDocuments = officialDocuments,
                ContactInfo = contactInfo,
                DriverState = DriverState.Pending,
                OpeningBalance = openingBalance,
                Balance = openingBalance,
            };
        }

        #region Information Updates

        public void UpdatePersonalInfo(PersonalInfo personalInfo)
        {
            ArgumentNullException.ThrowIfNull(personalInfo);
            PersonalInfo = personalInfo;
        }

        public void UpdateAddressInfo(AddressInfo addressInfo)
        {
            ArgumentNullException.ThrowIfNull(addressInfo);
            AddressInfo = addressInfo;
        }

        public void UpdateContactInfo(ContactInfo contactInfo)
        {
            ArgumentNullException.ThrowIfNull(contactInfo);
            ContactInfo = contactInfo;
        }

        public void UpdateOfficialDocuments(DocumentInfo officialDocuments)
        {
            ArgumentNullException.ThrowIfNull(officialDocuments);
            OfficialDocuments = officialDocuments;
        }

        public decimal AdjustBalance(decimal newBalance)
        {
            var difference = newBalance - Balance;
            if (difference == 0)
                throw new DomainException("لا يوجد فرق بين القيمة الحالية و الجديدة");

            OpeningBalance = newBalance;
            Balance += difference;

            return difference;
        }

        public void StartImageProcessing()
        {
            if (ImageProcessingStatus == DriverImageProcessingStatus.Processing)
                throw new DomainException("تحت المعالجة مسبقا");

            ImageProcessingStatus = DriverImageProcessingStatus.Processing;
            FailureReason = string.Empty;
        }

        public void FailImageProcessing(string failureReason)
        {
            if (ImageProcessingStatus != DriverImageProcessingStatus.Processing)
                throw new DomainException("السائق ليس له حالة معالجة");

            if (string.IsNullOrWhiteSpace(failureReason))
                FailureReason = $"فشل بسبب غير معلوم بتاريخ {DateTime.UtcNow}GMT";
            else
                FailureReason = failureReason;

            ImageProcessingStatus = DriverImageProcessingStatus.Failed;
        }

        public void CompleteImageProcessing()
        {
            if (ImageProcessingStatus != DriverImageProcessingStatus.Processing)
                throw new DomainException("السائق ليس له حالة معالجة");

            ImageProcessingStatus = DriverImageProcessingStatus.Completed;
        }

        public void SetImage(DriverImage image)
        {
            ArgumentNullException.ThrowIfNull(image);
            Image = image;
        }

        public void Debit(decimal amount, DateTime transDate)
        {
            if (amount <= 0)
                throw new DomainException("قيمة المدين يجب أن تكون أكبر من صفر");

            Balance += amount;

            LastTransaction = transDate;
        }

        public void Credit(decimal amount, DateTime transDate)
        {
            if (amount <= 0)
                throw new DomainException("قيمة الدائن يجب أن تكون أكبر من صفر");

            Balance -= amount;

            LastTransaction = transDate;
        }

        #endregion

        #region Review

        public void Approve(Guid reviewerId, DateTime reviewAt)
        {
            Review(reviewerId, reviewAt, approved: true);
        }

        public void Reject(Guid reviewerId, DateTime reviewAt)
        {
            Review(reviewerId, reviewAt, approved: false);
        }

        private void Review(
            Guid reviewerId,
            DateTime reviewAt,
            bool approved)
        {
            if (reviewerId == Guid.Empty)
                throw new DomainException("المستخدم غير صالح");

            if (DriverState != DriverState.Rejected && DriverState != DriverState.Pending)
                throw new DomainException("تم الإجراء المسبق على هذا السائق");

            if (reviewAt == default)
                throw new DomainException("التاريخ غير صالح");

            ReviewBy = reviewerId;
            ReviewAt = reviewAt;
            IsApproved = approved;

            DriverState = approved
                ? DriverState.Active
                : DriverState.Rejected;
        }

        #endregion

        #region Driver State

        public void Activate()
        {
            if (DriverState != DriverState.Inactive)
                throw new DomainException(
                    "لا يمكن تفعيل السائق في حالته الحالية");

            DriverState = DriverState.Active;
        }

        public void Deactivate()
        {
            if (DriverState != DriverState.Active)
                throw new DomainException(
                    "لا يمكن إيقاف السائق في حالته الحالية");

            DriverState = DriverState.Inactive;
        }

        private void EnsureActive()
        {
            if (DriverState != DriverState.Active)
                throw new DomainException("السائق غير مفعل");
        }

        #endregion

        #region Taxi Cars

        public void AddTaxiCar(Guid id)
        {
            ValidateTaxiCarId(id);
            EnsureActive();
            EnsureTaxiCarNotAssigned(id);

            _ownerTaxiCarIds.Add(id);
        }

        public void RemoveTaxiCar(Guid id)
        {
            ValidateTaxiCarId(id);
            EnsureActive();

            if (!_ownerTaxiCarIds.Remove(id))
                throw new DomainException("السيارة غير موجودة لدى السائق");
        }

        public void ShareTaxiCar(Guid id)
        {
            ValidateTaxiCarId(id);
            EnsureActive();
            EnsureTaxiCarNotAssigned(id);

            _sharedTaxiCarIds.Add(id);
        }

        public void RemoveSharedTaxiCar(Guid id)
        {
            ValidateTaxiCarId(id);
            EnsureActive();

            if (!_sharedTaxiCarIds.Remove(id))
                throw new DomainException("السيارة غير موجودة لدى السائق");
        }

        private void EnsureTaxiCarNotAssigned(Guid id)
        {
            if (_ownerTaxiCarIds.Contains(id) ||
                _sharedTaxiCarIds.Contains(id))
            {
                throw new DomainException(
                    "السيارة موجودة لدى السائق مسبقا");
            }
        }

        private static void ValidateTaxiCarId(Guid id)
        {
            if (id == Guid.Empty)
                throw new DomainException("معرف السيارة غير صحيح");
        }

        #endregion
    }
}