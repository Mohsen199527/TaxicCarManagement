using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.ValidationServices
{
    public interface IDriverValidationServices
    {
        public Task<bool> IsNotUniqueDriver(
            string identityNumber,
            string fullName,
            string phoneNumber,
            string phoneNumber2,
            string phoneNumber3,
            string LicenseNumber);
    }
    public class DriverValidationServices(IUnitOfWork unitOfWork)
        : IDriverValidationServices
    {
        public async Task<bool> IsNotUniqueDriver(
            string identityNumber,
            string fullName,
            string phoneNumber,
            string phoneNumber2,
            string phoneNumber3,
            string LicenseNumber)
            => await unitOfWork.GetRepository<Driver>()
            .FindAsync(pred =>
            pred.IdentityNumber == identityNumber
            || pred.FullAddress == fullName
            || pred.PhoneNumber == phoneNumber
            || (pred.PhoneNumber2 == phoneNumber2 && !string.IsNullOrWhiteSpace(phoneNumber2))
            || (pred.PhoneNumber3 == phoneNumber3 && !string.IsNullOrWhiteSpace(phoneNumber3))
            || pred.LicenseNumber == LicenseNumber)
            .AnyAsync();
    }
}
