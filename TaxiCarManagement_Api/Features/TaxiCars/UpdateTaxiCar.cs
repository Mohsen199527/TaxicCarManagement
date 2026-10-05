using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiCars
{
    public static class UpdateTaxiCar
    {
        public record Request();
        public record Response();
        public static async Task<Result<bool>> Handler(Request request, IUnitOfWork unitOfWork)
        {
            await Task.CompletedTask;
            return Result<bool>.SuccessResult(true);
        }
    }
}
