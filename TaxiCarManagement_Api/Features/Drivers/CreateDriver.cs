using Hangfire;
using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Features.Drivers.BackgroundJobs;
using TaxiCarManagement_Api.Filters.DriverFilter;
using TaxiCarManagement_Api.Infrastructure;
using TaxiCarManagement_Api.ValueObject;

namespace TaxiCarManagement_Api.Features.Drivers
{
    public static class CreateDriver
    {
        public record CreateDriverCommand(
            string FullName,
            string SureName,
            string MotherName,
            string POB,
            DateOnly DOB,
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
            decimal OpeningBalance,
            byte[] DriverImage);

        public async static Task<Result<bool>> Handler(
            [FromBody] CreateDriverCommand command,
            [FromServices] IUnitOfWork unitOfWork)
        {
            try
            {
                var driver = Driver.Create(
                    personalInfo: new PersonalInfo(
                        fullName: command.FullName,
                        sureName: command.SureName,
                        motherName: command.MotherName,
                        pob: command.POB,
                        dob: command.DOB,
                        nationality: command.Nationality,
                        maritalStatus: command.MaritalStatus,
                        currentJob: command.CurrentJob),
                    addressInfo: new AddressInfo(
                        address: command.Address,
                        locality: command.Locality,
                        nearestLandMark: command.NearestLandMark),
                    officialDocuments: new DocumentInfo(
                        personalIdentity: command.IdentityNumber,
                        liceneseIdentity: command.LicenseNumber,
                        liceneseExpireAt: command.LicenseExpireDate,
                        passportNo: command.PassportNo,
                        passportExpireAt: command.PassportExpireDate,
                        placeOfIssue: command.PlaceOfIssue,
                        registrationNo: command.RegistrationNo,
                        nationalNo: command.NationalNo),
                    contactInfo: new ContactInfo(
                        phoneNo: command.PhoneNumber,
                        relativePhoneNo: command.RelativePhoneNumber
                        ),
                    openingBalance: command.OpeningBalance);

                await unitOfWork.GetRepository<Driver>().AddAsync(driver);

                await unitOfWork.CommitAsync();

                BackgroundJob.Enqueue<IProcessDriverImageJob>(j => j.Execute(driver.Id, command.DriverImage));

                return Result<bool>.SuccessResult(true, "تم ادراج");
            }
            catch (DomainException ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/create-driver", Handler)
                .AddEndpointFilter<CreateDriverFilter>();
        }
    }
}
