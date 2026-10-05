using TaxiCarManagement_UI.Contracts.DTOs;
using TaxiCarManagement_UI.Contracts.Models;

namespace TaxiCarManagement_UI.Extensions
{
    public static class DriverExtensions
    {
        public static DriverModel ToModel(this DriverDto @this)
            => new DriverModel()
            {
                Id = @this.Id,
                CurrentJob = @this.CurrentJob,
                DateOfBirth = @this.DateOfBirth,
                DriverImagePath = @this.DriverImagePath,
                FullAddress = @this.FullAddress,
                FullName = @this.FullName,
                Gender = @this.Gender,
                IdentityNumber = @this.IdentityNumber,
                LicenseExpireDate = @this.LicenseExpireDate,
                LicenseNumber = @this.LicenseNumber,
                PhoneNumber = @this.PhoneNumber,
                PhoneNumber2 = @this.PhoneNumber2,
                PhoneNumber3 = @this.PhoneNumber3,
            };
    }
}
