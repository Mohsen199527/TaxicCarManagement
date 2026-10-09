using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;
using TaxiCarManagement_Api.ValueObject;

namespace TaxiCarManagement_Api.Features.TaxiCars
{
    public static class AssignNewDriver
    {
        public record Command(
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

        public static async Task<Result<bool>> Handler(
            Command command,
            Guid taxicarId,
            IUnitOfWork unitOfWork)
        {
            var driverRepository = unitOfWork.GetRepository<Driver>();
            var taxiCarRepository = unitOfWork.GetRepository<TaxiCar>();

            var taxiCar = await taxiCarRepository.GetByIdAsync(taxicarId);
            if (taxiCar is null)
                return Result<bool>.FailureResult("Taxi car not found");

            try
            {
                var newDriver = Driver.Create(
                    personalInfo: new PersonalInfo(
                        fullName: command.FullName,
                        sureName: command.SureName,
                        motherName: command.MotherName,
                        pob: command.PlaceOfBirth,
                        dob: DateOnly.FromDateTime(command.DateOfBirth),
                        nationality: command.Nationality,
                        maritalStatus: command.MaritalStatus,
                        currentJob: command.CurrentJob,
                        driverImagePath: command.DriverImagePath ?? "images/default.png"),
                    addressInfo: new AddressInfo(
                        address: command.Address,
                        locality: command.Locality,
                        nearestLandMark: command.NearestLandMark),
                    officialDocuments: new DocumentInfo(
                        personalIdentity: command.IdentityNumber,
                        liceneseIdentity: command.LicenseNumber,
                        liceneseExpireAt: DateOnly.FromDateTime(command.LicenseExpireDate),
                        passportNo: command.PassportNo,
                        passportExpireAt: DateOnly.FromDateTime(command.PassportExpireDate),
                        placeOfIssue: command.PlaceOfIssue,
                        registrationNo: command.RegistrationNo,
                        nationalNo: command.NationalNo),
                    contactInfo: new ContactInfo(
                        phoneNo: command.PhoneNumber,
                        relativePhoneNo: command.RelativePhoneNumber));

                await driverRepository.AddAsync(newDriver);

                taxiCar.AddDriver(newDriver.Id);

                taxiCarRepository.Update(taxiCar);

                await unitOfWork.CommitAsync();

                return Result<bool>.SuccessResult(true, "تم تعين السائق لسيارة");
            }
            catch (DomainException ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/taxi-cars/{taxicarId}/drivers", Handler);
        }

    }
}
