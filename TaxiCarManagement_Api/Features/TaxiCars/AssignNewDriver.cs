using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiCars
{
    public static class AssignNewDriver
    {
        public record Command(
            string? DriverImagePath,
            string FullName,
            string IdentityNumber,
            DateTime DateOfBirth,
            string Gender,
            string FullAddress,
            string PhoneNumber,
            string? PhoneNumber2,
            string? PhoneNumber3,
            string LicenseNumber,
            DateTime LicenseExpireDate,
            string CurrentJob);

        public static async Task<Result<bool>> Handler(
            Command command,
            Guid taxicarId,
            IUnitOfWork unitOfWork)
        {
            var driverRepository = unitOfWork.GetRepository<Driver>();
            var taxiCarRepository = unitOfWork.GetRepository<TaxiCar>();

            var taxiCar = await taxiCarRepository.GetByIdAsync(taxicarId) ?? throw new Exception("Taxi car not found");

            var newDriver = new Driver()
            {
                FullName = command.FullName,
                IdentityNumber = command.IdentityNumber,
                DateOfBirth = command.DateOfBirth,
                Gender = command.Gender,
                FullAddress = command.FullAddress,
                PhoneNumber = command.PhoneNumber,
                PhoneNumber2 = command.PhoneNumber2,
                PhoneNumber3 = command.PhoneNumber3,
                LicenseNumber = command.LicenseNumber,
                LicenseExpireDate = command.LicenseExpireDate,
                CurrentJob = command.CurrentJob
            };

            await driverRepository.AddAsync(newDriver);

            taxiCar.AddDriver(newDriver.Id);

            taxiCarRepository.Update(taxiCar);

            await unitOfWork.CommitAsync();

            return Result<bool>.SuccessResult(true, "تم تعين السائق لسيارة");
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/taxi-cars/{taxicarId}/drivers", Handler);
        }

    }
}
