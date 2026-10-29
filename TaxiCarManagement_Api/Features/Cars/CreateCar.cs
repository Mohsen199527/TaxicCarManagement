using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Cars
{
    public static class CreateCar
    {
        public record Command(string Make, string Model, int Year, int EnginCapacity);

        public static async Task Handler(
            [FromBody] Command command,
            [FromServices] IUnitOfWork unitOfWork)
        {
            var car = Car.Create(command.Make, command.Model, command.Year, command.EnginCapacity);

            await unitOfWork.GetRepository<Car>().AddAsync(car);
            await unitOfWork.CommitAsync();
        }
        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/cars", CreateCar.Handler);
        }
    }
}
