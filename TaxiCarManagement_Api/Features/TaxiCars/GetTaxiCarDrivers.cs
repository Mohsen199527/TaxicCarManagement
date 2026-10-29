using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiCars
{
    public static class GetTaxiCarDrivers
    {
        public record Response(Guid Id, string FullName, string RelationShip);

        public static async Task<Result<IReadOnlyList<Response>>> Handler([FromQuery] Guid taxiCarId, [FromServices] IUnitOfWork unitOfWork)
        {
            try
            {
                if (await unitOfWork.GetRepository<TaxiCar>().IsExist(t => t.Id == taxiCarId) is false)
                    return Result<IReadOnlyList<Response>>.FailureResult("لا وجود لسيارة");

                var drivers = await unitOfWork.GetRepository<Driver>()
                    .FindAsync(d => d.OwnerTaxiCarIds.Contains(taxiCarId)
                    || d.SharedTaxiCarIds.Contains(taxiCarId))
                    .Select(d => new Response(
                        d.Id,
                        d.PersonalInfo!.FullName,
                        d.OwnerTaxiCarIds.Contains(taxiCarId) ? "مالك" : "مشترك"))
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
