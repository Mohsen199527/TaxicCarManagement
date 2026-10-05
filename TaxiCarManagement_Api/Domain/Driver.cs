namespace TaxiCarManagement_Api.Domain
{
    public class Driver
        : AggregateRoot
    {
        public string? DriverImagePath { get; set; }
        public string? FullName { get; set; }
        public string? IdentityNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? FullAddress { get; set; }
        public string? PhoneNumber { get; set; }
        public string? PhoneNumber2 { get; set; }
        public string? PhoneNumber3 { get; set; }
        public string? LicenseNumber { get; set; }
        public DateTime LicenseExpireDate { get; set; }
        public string? CurrentJob { get; set; }
        public DriverState DriverState { get; set; }

        public List<Guid> TaxiCarIds { get; set; } = [];

        public static Driver Create(
            string? driverImagePath,
            string? fullName,
            string? identityNumber,
            DateTime dateOfBirth,
            string? gender,
            string? fullAddress,
            string? phoneNumber,
            string? phoneNumber2,
            string? phoneNumber3,
            string? licenseNumber,
            DateTime licenseExpireDate,
            string? currentJob,
            DriverState driverState,
            List<Guid>? taxiCarIds = null)
        => new Driver
        {
            Id = Guid.NewGuid(),
            CreateDate = DateTime.UtcNow,
            DriverImagePath = driverImagePath,
            FullName = fullName,
            IdentityNumber = identityNumber,
            DateOfBirth = dateOfBirth,
            Gender = gender,
            FullAddress = fullAddress,
            PhoneNumber = phoneNumber,
            PhoneNumber2 = phoneNumber2,
            PhoneNumber3 = phoneNumber3,
            LicenseNumber = licenseNumber,
            LicenseExpireDate = licenseExpireDate,
            CurrentJob = currentJob,
            DriverState = driverState,
            TaxiCarIds = taxiCarIds ?? new List<Guid>()
        };

        public void UpdateDriverInfo(Driver updateDrier)
        {
            DriverImagePath = updateDrier.DriverImagePath;
            FullName = updateDrier.FullName;
            IdentityNumber = updateDrier.IdentityNumber;
            Gender = updateDrier.Gender;
            FullAddress = updateDrier.FullAddress;
            PhoneNumber = updateDrier.PhoneNumber;
            PhoneNumber2 = updateDrier.PhoneNumber2;
            PhoneNumber3 = updateDrier.PhoneNumber3;
            LicenseNumber = updateDrier.LicenseNumber;
            LicenseExpireDate = updateDrier.LicenseExpireDate;
            CurrentJob = updateDrier.CurrentJob;
        }

        public void Active()
            => DriverState = DriverState.Active;

        public void Inactive()
            => DriverState = DriverState.Inactive;

        public void Suspend()
            => DriverState = DriverState.Suspended;

    }
}
