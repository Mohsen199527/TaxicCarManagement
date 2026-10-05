using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiCars
{
    public static class TaxiCarOwnerTransfer
    {
        public record Command(Guid TaxiCarId, Guid NewOwnerId);

        public async static Task Handler(Command command, IUnitOfWork unitOfWork)
        {
            var newDriver = await unitOfWork.GetRepository<Driver>().GetByIdAsync(command.NewOwnerId)
                ?? throw new Exception("Driver not found");

            var taxiCar = await unitOfWork.GetRepository<TaxiCar>().GetByIdAsync(command.TaxiCarId)
                ?? throw new Exception("Taxi car not found");

            taxiCar.Transfer(newDriver.Id);

            unitOfWork.GetRepository<TaxiCar>().Update(taxiCar);
            await unitOfWork.CommitAsync();
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/taxi-car-owner-transfer", Handler);
        }
    }
}
