using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Filters.DriverFilter;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers
{
    public static class AssignTaxiCar
    {
        public record AssignTaxiCarCommand(
            Guid OwnerId,
            Guid CarId,
            string ReferenceNumber,
            string SerialNumber,
            string EngineNumber,
            string VIN,
            string PlateNumber,
            DateOnly TechnicalInspection,
            DateOnly InsuranceExpireDate);

        public static async Task<Result<bool>> Handler(
            [FromBody] AssignTaxiCarCommand command,
            [FromServices] IUnitOfWork unitOfWork)
        {
            try
            {
                            var driverRepository = unitOfWork.GetRepository<Driver>();
            var carRepository = unitOfWork.GetRepository<Car>();
            var taxiCarRepository = unitOfWork.GetRepository<TaxiCar>();

            var driver = await driverRepository.GetByIdAsync(command.OwnerId);
            if (driver is null)
                return Result<bool>.FailureResult("السائق غير موجود");

            var car = await carRepository.GetByIdAsync(command.CarId);
            if (car is null)
                return Result<bool>.FailureResult("السيارة غير موجودة");

            if (command.TechnicalInspection == default || command.InsuranceExpireDate == default)
                return Result<bool>.FailureResult("تاريخ الفحص الفني أو التأمين غير صحيح");

            var taxiCar = TaxiCar.Create(
                command.OwnerId,
                car.Id,
                command.ReferenceNumber,
                command.SerialNumber,
                command.VIN,
                command.PlateNumber,
                command.TechnicalInspection,
                command.InsuranceExpireDate);

            await taxiCarRepository.AddAsync(taxiCar);

            driver.AddTaxiCar(taxiCar.Id);

            await unitOfWork.CommitAsync();

            return Result<bool>.SuccessResult(true, "تم تعين سيارة لسائق");
            }
            catch(Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/assign-taxi-car", Handler)
                .AddEndpointFilter<AssignTaxiCarFilter>();
        }
    }
}
