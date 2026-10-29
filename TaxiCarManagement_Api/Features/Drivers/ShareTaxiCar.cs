using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Filters.DriverFilter;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers
{
    public static class ShareTaxiCar
    {
        public record AssignTaxiCarCommand(
            Guid DriverId,
            Guid TaxiCarId);

        public static async Task<Result<bool>> Handler(
            [FromBody] AssignTaxiCarCommand command,
            [FromServices] IUnitOfWork unitOfWork)
        {
            var driverRepository = unitOfWork.GetRepository<Driver>();
            var taxicarRepository = unitOfWork.GetRepository<TaxiCar>();

            var driver = await driverRepository.GetByIdAsync(command.DriverId);
            if (driver is null)
                return Result<bool>.FailureResult("السائق غير موجود");

            if (await taxicarRepository.IsExist(c => c.Id == command.TaxiCarId) is false)
                return Result<bool>.FailureResult("السيارة غير موجودة");

            driver.ShareTaxiCar(command.TaxiCarId);

            await unitOfWork.CommitAsync();

            return Result<bool>.SuccessResult(true, "تم تعين سيارة لسائق");
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPut("/share-taxi-car", Handler);
        }
    }
}
