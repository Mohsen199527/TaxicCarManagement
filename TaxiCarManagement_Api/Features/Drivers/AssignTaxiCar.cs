using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers
{
    public static class AssignTaxiCar
    {
        public record AssignTaxiCarCommand(
            Guid OwnerId,
            Guid CarId,
            string ReferenceNumber,
            string SerialNumber,
            string EngineNumber,
            string VIN,
            string PlateNumber,
            DateTime? LastTaxiLicenseDate,
            DateTime TechnicalInspection,
            DateTime InsuranceExpireDate);

        public static async Task<Result<bool>> Handler(AssignTaxiCarCommand command, IUnitOfWork unitOfWork)
        {
            try
            {
                var driverRepository = unitOfWork.GetRepository<Driver>();
                var carRepository = unitOfWork.GetRepository<Car>();
                var taxiCarRepository = unitOfWork.GetRepository<TaxiCar>();

                var driver = await driverRepository.GetByIdAsync(command.OwnerId) ?? throw new Exception("Driver not found");
                var car = await carRepository.GetByIdAsync(command.CarId) ?? throw new Exception("Car not found");

                var taxiCar = TaxiCar.Create(
                    command.OwnerId,
                    car.Id,
                    command.ReferenceNumber,
                    command.SerialNumber,
                    command.EngineNumber,
                    command.VIN,
                    command.PlateNumber,
                    command.LastTaxiLicenseDate ?? DateTime.UtcNow,
                    command.TechnicalInspection,
                    command.InsuranceExpireDate);

                await taxiCarRepository.AddAsync(taxiCar);

                driver.TaxiCarIds.Add(taxiCar.Id);

                driverRepository.Update(driver);

                await unitOfWork.CommitAsync();

                return Result<bool>.SuccessResult(true, "تم تعين سيارة لسائق");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }

        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/assign-taxi-car", Handler);
        }
    }
}
