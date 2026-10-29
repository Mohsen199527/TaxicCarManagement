using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Cars
{
    public static class GetAllCars
    {
        public record Request(
            string Brand,
            string Model,
            int? Year,
            int? EnginCapacity,
            int PageNo = 1,
            int RowsPerPage = 1);

        public record Response(IReadOnlyList<CarDto> Cars, int PageCount);

        public record CarDto(
            string Brand,
            string Model,
            int Year,
            int EnginCapacity);

        public async static Task<Result<Response>> Handler(
            [AsParameters] Request request,
            [FromServices] IUnitOfWork unitOfWork)
        {
            var skip = (request.PageNo - 1) * request.RowsPerPage;

            var query = unitOfWork.GetRepository<Car>()
                .FindAsync(car =>
                car.Company.Contains(request.Brand)
                || car.Model.Contains(request.Model)
                || (!request.Year.HasValue || car.ReleaseYear == request.Year)
                || (!request.EnginCapacity.HasValue || request.EnginCapacity == request.EnginCapacity)
                );

            var pageCount = (int)Math.Ceiling((await query.CountAsync()) / (double)request.RowsPerPage);

            var cars = await query.OrderByDescending(k => k.CreateDate)
                .Skip(skip)
                .Take(request.RowsPerPage)
                .Select(car => new CarDto(
                    car.Company,
                    car.Model,
                    car.ReleaseYear,
                    car.EnginCapacity))
                .ToListAsync();

            return Result<Response>.SuccessResult(new Response(cars, pageCount));
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/cars", Handler);
        }
    }
}
