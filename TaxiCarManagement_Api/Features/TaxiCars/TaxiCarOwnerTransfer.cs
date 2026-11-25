using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Domain.DomainServices;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiCars
{
    public static class TaxiCarOwnerTransfer
    {
        public record Command(Guid TaxiCarId, Guid CurrentOwnerId, Guid NewOwnerId);

        public async static Task<Result<bool>> Handler(
            [FromBody] Command command,
            [FromServices] IUnitOfWork unitOfWork,
            [FromServices] TransferTaxiCarOwnershipService transferService)
        {
            try
            {
                var newDriver = await unitOfWork.GetRepository<Driver>().GetByIdAsync(command.NewOwnerId);
                if (newDriver is null)
                    return Result<bool>.FailureResult("السائق غير موجودة");

                var currentDriver = await unitOfWork.GetRepository<Driver>().GetByIdAsync(command.CurrentOwnerId);
                if (currentDriver is null)
                    return Result<bool>.FailureResult("السائق غير موجود");

                var taxiCar = await unitOfWork.GetRepository<TaxiCar>().GetByIdAsync(command.TaxiCarId);
                if (taxiCar is null)
                    return Result<bool>.FailureResult("السيارة غير موجودة");

                transferService.Transfer(currentDriver, newDriver, taxiCar);

                // raise event to hanlde via archieve or .....

                await unitOfWork.CommitAsync();

                return Result<bool>.SuccessResult(true, "تم نقل الملكية لسيارة");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }

        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPut("/taxi-car-owner-transfer", Handler);
        }
    }
}
