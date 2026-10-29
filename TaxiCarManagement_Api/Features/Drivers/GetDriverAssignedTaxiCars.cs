using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers
{
    public static class GetDriverAssignedTaxiCars
    {
        public record Response(
            Guid TaxiCarId,
            string PlateNumber,
            string Car,
            bool IsShared);

        public async static Task<Result<IReadOnlyList<Response>>> Handler(
            [FromRoute] Guid driverId,
            [FromServices] IUnitOfWork unitOfWork)
        {
            try
            {
                var driver = await unitOfWork.GetRepository<Driver>()
                    .GetByIdAsync(driverId);

                if (driver is null)
                    return Result<IReadOnlyList<Response>>.FailureResult("السائق غير موجود");

                var carIds = driver.OwnerTaxiCarIds
                    .Concat(driver.SharedTaxiCarIds)
                    .Distinct()
                    .ToList();

                if (carIds.Count == 0)
                    return Result<IReadOnlyList<Response>>.SuccessResult([]);

                var assignedCars = await unitOfWork.GetRepository<TaxiCar>()
                    .GetAllAsync()
                    .AsNoTracking()
                    .Where(tc => carIds.Contains(tc.Id))
                    .Select(tc => new Response(
                        tc.Id,
                        $"{tc.PlateNumber}",
                        $"{tc.Car!.Company}, {tc.Car.Model}",
                        driver.SharedTaxiCarIds.Contains(tc.Id)))
                    .ToListAsync();

                return Result<IReadOnlyList<Response>>.SuccessResult(assignedCars);
            }
            catch (Exception ex)
            {
                return Result<IReadOnlyList<Response>>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/driver/{driverId}/assigned-taxicars", Handler);
        }
    }
}
