using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Cars
{
    public static class GetLookUpCars
    {
        public record Request(string Search);
        public record Response(Guid Id, string CarName);

        public static async Task<Result<IReadOnlyList<Response>>> Handler([AsParameters] Request request, IUnitOfWork unitOfWork)
        {
            var cars = await unitOfWork.GetRepository<Domain.Car>()
                .FindAsync(car => car.Company.Contains(request.Search) || car.Model.Contains(request.Search))
                .Select(car => new Response(car.Id, $"{car.Company}, {car.Model}"))
                .ToListAsync();

            return Result<IReadOnlyList<Response>>.SuccessResult(cars);
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/cars/lookup", Handler);
        }
    }
}
