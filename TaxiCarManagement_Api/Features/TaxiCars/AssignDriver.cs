using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiCars
{
    public static class AssignDriver
    {

        public record Command(DateTime UpdateTime);

        public static async Task<Result<bool>> Handler(
            Command command,
            Guid taxicarId,
            Guid driverId,
            IUnitOfWork unitOfWork)
        {
            try
            {
                var driverRepository = unitOfWork.GetRepository<Driver>();
                var taxiCarRepository = unitOfWork.GetRepository<TaxiCar>();

                var driver = await driverRepository.GetByIdAsync(driverId) ?? throw new Exception("Driver not found");
                var taxiCar = await taxiCarRepository.GetByIdAsync(taxicarId) ?? throw new Exception("Taxi car not found");

                taxiCar.AddDriver(driverId);
                taxiCar.UpdateDate = command.UpdateTime;
                driver.UpdateDate = command.UpdateTime;

                taxiCarRepository.Update(taxiCar);

                await unitOfWork.CommitAsync();

                return Result<bool>.SuccessResult(true, "تم تعين السائق لسيارة");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }


        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPut("/taxi-cars/{taxicarId}/drivers/{driverId}", Handler);
        }

    }
}
