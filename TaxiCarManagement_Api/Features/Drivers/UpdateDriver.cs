using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Filters.DriverFilter;
using TaxiCarManagement_Api.Infrastructure;
using TaxiCarManagement_Api.ValueObject;

namespace TaxiCarManagement_Api.Features.Drivers
{
    public static class UpdateDriver
    {
        public record UpdateDriverCommand(
            Guid Id,
            string? DriverImagePath,
            string FullName,
            string SureName,
            string MotherName,
            string PlaceOfBirth,
            DateTime DateOfBirth,
            string Nationality,
            MaritalStatus MaritalStatus,
            string CurrentJob,
            string Address,
            string Locality,
            string NearestLandMark,
            string IdentityNumber,
            string LicenseNumber,
            DateTime LicenseExpireDate,
            string PassportNo,
            DateTime PassportExpireDate,
            string PlaceOfIssue,
            string RegistrationNo,
            string NationalNo,
            string PhoneNumber,
            string RelativePhoneNumber);

        public async static Task<IResult> Handler(UpdateDriverCommand command, IUnitOfWork unitOfWork)
        {
            var repo = unitOfWork.GetRepository<Driver>();

            var driver = await repo.GetByIdAsync(command.Id);

            if (driver is null)
                return Results.BadRequest(Result<bool>.FailureResult("السائق غير موجود"));

            try
            {
                driver.UpdatePersonalInfo(new PersonalInfo(
                    fullName: command.FullName,
                    sureName: command.SureName,
                    motherName: command.MotherName,
                    pob: command.PlaceOfBirth,
                    dob: DateOnly.FromDateTime(command.DateOfBirth),
                    nationality: command.Nationality,
                    maritalStatus: command.MaritalStatus,
                    currentJob: command.CurrentJob,
                    driverImagePath: command.DriverImagePath ?? driver.PersonalInfo.DriverImagePath));

                driver.UpdateAddressInfo(new AddressInfo(
                    address: command.Address,
                    locality: command.Locality,
                    nearestLandMark: command.NearestLandMark));

                driver.UpdateOfficialDocuments(new DocumentInfo(
                    personalIdentity: command.IdentityNumber,
                    liceneseIdentity: command.LicenseNumber,
                    liceneseExpireAt: DateOnly.FromDateTime(command.LicenseExpireDate),
                    passportNo: command.PassportNo,
                    passportExpireAt: DateOnly.FromDateTime(command.PassportExpireDate),
                    placeOfIssue: command.PlaceOfIssue,
                    registrationNo: command.RegistrationNo,
                    nationalNo: command.NationalNo));

                driver.UpdateContactInfo(new ContactInfo(
                    phoneNo: command.PhoneNumber,
                    relativePhoneNo: command.RelativePhoneNumber));

                repo.Update(driver);

                await unitOfWork.CommitAsync();

                return Results.Ok(Result<bool>.SuccessResult(true, "تم التحديث"));
            }
            catch (DomainException ex)
            {
                return Results.BadRequest(Result<bool>.FailureResult(ex.Message));
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPut("/update-driver", Handler)
                .AddEndpointFilter<CreateDriverFilter>();
        }
    }
}
