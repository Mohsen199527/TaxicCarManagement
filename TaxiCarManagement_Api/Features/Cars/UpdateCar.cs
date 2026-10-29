using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Cars
{
    public static class UpdateCar
    {
        public record Command(Guid Id, string Company, string Model, int ReleaseYear, int EnginCapacity);
        public static async Task<Result<bool>> Handler([FromBody] Command command, [FromServices] IUnitOfWork unitOfWork)
        {
            try
            {
                var car = await unitOfWork.GetRepository<Car>().GetByIdAsync(command.Id);
                if (car is null)
                    return Result<bool>.FailureResult("السيارة غير موجودة");

                car.UpdateDetails(
                    command.Company,
                    command.Model,
                    command.ReleaseYear,
                    command.EnginCapacity);

                await unitOfWork.CommitAsync();

                return Result<bool>.SuccessResult(true, "تم تحديث السيارة");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPut("/cars", Handler);

        }
    }
}
