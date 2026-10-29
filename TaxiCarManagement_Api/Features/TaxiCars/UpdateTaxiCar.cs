using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiCars;

public static class UpdateTaxiCar
{
    public record Command(
    Guid TaxiCarId,
    Guid CarId,
    string ReferenceNumber,
    string SerialNumber,
    string VIN,
    string PlateNumber);

    public static async Task<Result<bool>> Handler([FromBody] Command command, [FromServices] IUnitOfWork unitOfWork)
    {
        try
        {
            if (await unitOfWork.GetRepository<Car>().IsExist(c => c.Id == command.CarId) is false)
                return Result<bool>.FailureResult("السيارة غير موجودة");

            var taxicar = await unitOfWork.GetRepository<TaxiCar>().GetByIdAsync(command.TaxiCarId);
            if (taxicar is null)
                return Result<bool>.FailureResult("السيارة غير موجودة");

            taxicar.UpdateDetails(
                command.CarId,
                command.ReferenceNumber,
                command.SerialNumber,
                command.VIN,
                command.PlateNumber);

            await unitOfWork.CommitAsync();

            return Result<bool>.SuccessResult(true, "تم تحديث بيانات سيارة النقل");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    public static void MapEndpoint(this IEndpointRouteBuilder app)
    {
        // add filter to check if any value interaction with another entity 
        app.MapPut("/update-taxi-car", Handler);
    }
}