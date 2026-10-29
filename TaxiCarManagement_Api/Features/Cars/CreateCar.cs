using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Cars
{
    public static class CreateCar
    {
        // أسماء مطابقة لـ UpdateCar (Company/ReleaseYear) حتى يعمل الربط التلقائي مع UI (CreateCarModel)
        public record Command(string Company, string Model, int ReleaseYear, int EnginCapacity);

        public static async Task Handler(
            [FromBody] Command command,
            [FromServices] IUnitOfWork unitOfWork)
        {
            var car = Car.Create(command.Company, command.Model, command.ReleaseYear, command.EnginCapacity);

            await unitOfWork.GetRepository<Car>().AddAsync(car);
            await unitOfWork.CommitAsync();
        }
        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/cars", CreateCar.Handler);
        }
    }
}
