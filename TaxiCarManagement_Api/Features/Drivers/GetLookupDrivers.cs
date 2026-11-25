using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers
{
    public static class GetLookupDrivers
    {
        public record Request(string? Search);
        public record Response(Guid Id, string DriverName);

        public static async Task<Result<IReadOnlyList<Response>>> Handler([AsParameters] Request request, IUnitOfWork unitOfWork)
        {
            var search = request.Search?.Trim() ?? string.Empty;

            var drivers = await unitOfWork.GetRepository<Domain.Driver>()
                .GetAllAsync()
                .Where(driver => EF.Functions.Like(driver.PersonalInfo.FullName, $"%{search}%") && driver.DriverState == Domain.DriverState.Active)
                .OrderBy(driver => driver.PersonalInfo.FullName)
                .Select(driver => new Response(driver.Id, driver.PersonalInfo.FullName))
                .ToListAsync();

            return Result<IReadOnlyList<Response>>.SuccessResult(drivers);
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/get-lookup-drivers", Handler);
        }
    }
}
