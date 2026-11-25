using Hangfire;
using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Features.Drivers.BackgroundJobs;
using TaxiCarManagement_Api.Infrastructure;
using TaxiCarManagement_Api.ValueObject;

namespace TaxiCarManagement_Api.Features.Drivers
{
    public static class UpdateDriver
    {
        public record UpdateDriverCommand(
            Guid Id,
            string FullName,
            string SureName,
            string MotherName,
            string POB,
            DateTime DOB,
            string Nationality,
            MaritalStatus MaritalStatus,
            string CurrentJob,
            string Address,
            string Locality,
            string NearestLandMark,
            string IdentityNumber,
            string LicenseNumber,
            DateOnly LicenseExpireDate,
            string PassportNo,
            DateOnly PassportExpireDate,
            string PlaceOfIssue,
            string RegistrationNo,
            string NationalNo,
            string PhoneNumber,
            string RelativePhoneNumber,
            byte[] DriverImage);

        public async static Task<Result<bool>> Handler(
            [FromBody] UpdateDriverCommand command, 
            [FromServices] IUnitOfWork unitOfWork)
        {
            var repo = unitOfWork.GetRepository<Driver>();

            var driver = await repo.GetByIdAsync(command.Id);

            if (driver is null)
                return Result<bool>.FailureResult("السائق غير موجود");

            try
            {
                driver.UpdatePersonalInfo(new PersonalInfo(
                    fullName: command.FullName,
                    sureName: command.SureName,
                    motherName: command.MotherName,
                    pob: command.POB,
                    dob: DateOnly.FromDateTime(command.DOB),
                    nationality: command.Nationality,
                    maritalStatus: command.MaritalStatus,
                    currentJob: command.CurrentJob));

                driver.UpdateAddressInfo(new AddressInfo(
                    address: command.Address,
                    locality: command.Locality,
                    nearestLandMark: command.NearestLandMark));

                driver.UpdateOfficialDocuments(new DocumentInfo(
                    personalIdentity: command.IdentityNumber,
                    liceneseIdentity: command.LicenseNumber,
                    liceneseExpireAt: command.LicenseExpireDate,
                    passportNo: command.PassportNo,
                    passportExpireAt: command.PassportExpireDate,
                    placeOfIssue: command.PlaceOfIssue,
                    registrationNo: command.RegistrationNo,
                    nationalNo: command.NationalNo));

                driver.UpdateContactInfo(new ContactInfo(
                    phoneNo: command.PhoneNumber,
                    relativePhoneNo: command.RelativePhoneNumber));

                driver.UpdateDate = DateTime.UtcNow;

                await unitOfWork.CommitAsync();

                BackgroundJob.Enqueue<IProcessDriverImageJob>(j => j.Execute(driver.Id, command.DriverImage));

                return Result<bool>.SuccessResult(true, "تم التحديث");
            }
            catch (DomainException ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPut("/update-driver", Handler);
        }
    }
}
