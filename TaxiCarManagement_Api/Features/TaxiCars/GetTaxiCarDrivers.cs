using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiCars
{
    public static class GetTaxiCarDrivers
    {
        public record Request(Guid TaxiCarId, string Keyword, bool IsAssigned);
        public record Response(Guid Id, string FullName);

        public static async Task<Result<IReadOnlyList<Response>>> Handler([AsParameters] Request request, IUnitOfWork unitOfWork)
        {
            try
            {
                var taxiCar = await unitOfWork.GetRepository<TaxiCar>()
                    .GetByIdAsync(request.TaxiCarId) ?? throw new Exception("TaxiCar is not exist");

                var drivers = await unitOfWork.GetRepository<Driver>()
                    .FindAsync(d =>
                        d.FullName.Contains(request.Keyword) &&
                        (request.IsAssigned ? taxiCar.DriverIds.Contains(d.Id) : !taxiCar.DriverIds.Contains(d.Id)))
                    .Select(driver => new Response(driver.Id, driver.FullName))
                    .ToListAsync();

                return Result<IReadOnlyList<Response>>.SuccessResult(drivers);
            }
            catch (Exception ex)
            {
                return Result<IReadOnlyList<Response>>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            routeBuilder.MapGet("get-taxicar-drivers", Handler);
        }
    }
}
