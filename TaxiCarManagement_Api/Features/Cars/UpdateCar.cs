using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Cars
{
    public static class UpdateCar
    {
        public record Command(Guid Id, string Make, string Model, int Year, int EnginCapacity);
        public static async Task Handler(Command command, IUnitOfWork unitOfWork)
        {
            var car = await unitOfWork.GetRepository<Car>().GetByIdAsync(command.Id)
                ?? throw new Exception("Car not found");

            car.Brand = command.Make;
            car.Model = command.Model;
            car.Year = command.Year;
            car.EnginCapacity = command.EnginCapacity;

            unitOfWork.GetRepository<Car>().Update(car);
            await unitOfWork.CommitAsync();
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPut("/cars", Handler);

        }
    }
}
