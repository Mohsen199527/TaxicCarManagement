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
            string relativePhoneNumber,
            string LicenseNumber);

        public Task<bool> IsNotUniqueDriverExcept(
            Guid excludeDriverId,
            string identityNumber,
            string fullName,
            string phoneNumber,
            string relativePhoneNumber,
            string LicenseNumber);
    }
    public class DriverValidationServices(IUnitOfWork unitOfWork)
        : IDriverValidationServices
    {
        public async Task<bool> IsNotUniqueDriver(
            string identityNumber,
            string fullName,
            string phoneNumber,
            string relativePhoneNumber,
            string LicenseNumber)
            => await HasDuplicateAsync(excludeDriverId: null,
                identityNumber, fullName, phoneNumber, relativePhoneNumber, LicenseNumber);

        public async Task<bool> IsNotUniqueDriverExcept(
            Guid excludeDriverId,
            string identityNumber,
            string fullName,
            string phoneNumber,
            string relativePhoneNumber,
            string LicenseNumber)
            => await HasDuplicateAsync(excludeDriverId,
                identityNumber, fullName, phoneNumber, relativePhoneNumber, LicenseNumber);

        private async Task<bool> HasDuplicateAsync(
            Guid? excludeDriverId,
            string identityNumber,
            string fullName,
            string phoneNumber,
            string relativePhoneNumber,
            string licenseNumber)
        {
            var query = unitOfWork.GetRepository<Driver>().GetAllAsync();

            if (excludeDriverId is not null)
                query = query.Where(pred => pred.Id != excludeDriverId);

            return await query.AnyAsync(pred =>
                pred.OfficialDocuments.PersonalIdentity == identityNumber
                || pred.PersonalInfo.FullName == fullName
                || pred.ContactInfo.PhoneNo == phoneNumber
                || (!string.IsNullOrWhiteSpace(relativePhoneNumber)
                    && pred.ContactInfo.RelativePhoneNo == relativePhoneNumber)
                || pred.OfficialDocuments.LiceneseIdentity == licenseNumber);
        }
    }
}
