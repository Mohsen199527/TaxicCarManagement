namespace TaxiCarManagement_UI.Contracts.Models
{
    public class DriverModel
    {
        public Guid Id { get; set; }
        public string? DriverImagePath { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string IdentityNumber { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; } = DateTime.Today;
        public string Gender { get; set; } = "Male";
        public string FullAddress { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? PhoneNumber2 { get; set; }
        public string? PhoneNumber3 { get; set; }
        public string LicenseNumber { get; set; } = string.Empty;
        public DateTime? LicenseExpireDate { get; set; } = DateTime.Today;
        public string CurrentJob { get; set; } = string.Empty;
    }

    public enum GenderType
    {
        Male, Female
    }
}
