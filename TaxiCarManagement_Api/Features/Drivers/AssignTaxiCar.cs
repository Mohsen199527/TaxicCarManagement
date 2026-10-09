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
            DateTime? LastTaxiLicenseDate,
            DateTime TechnicalInspection,
            DateTime InsuranceExpireDate);

        public static async Task<IResult> Handler(AssignTaxiCarCommand command, IUnitOfWork unitOfWork)
        {
            var driverRepository = unitOfWork.GetRepository<Driver>();
            var carRepository = unitOfWork.GetRepository<Car>();
            var taxiCarRepository = unitOfWork.GetRepository<TaxiCar>();

            var driver = await driverRepository.GetByIdAsync(command.OwnerId);
            if (driver is null)
                return Results.BadRequest(Result<bool>.FailureResult("السائق غير موجود"));

            var car = await carRepository.GetByIdAsync(command.CarId);
            if (car is null)
                return Results.BadRequest(Result<bool>.FailureResult("السيارة غير موجودة"));

            if (command.TechnicalInspection == default || command.InsuranceExpireDate == default)
                return Results.BadRequest(Result<bool>.FailureResult("تاريخ الفحص الفني أو التأمين غير صحيح"));

            var taxiCar = TaxiCar.Create(
                command.OwnerId,
                car.Id,
                command.ReferenceNumber,
                command.SerialNumber,
                command.EngineNumber,
                command.VIN,
                command.PlateNumber,
                command.LastTaxiLicenseDate ?? DateTime.UtcNow,
                command.TechnicalInspection,
                command.InsuranceExpireDate);
            taxiCar.CreateDate = DateTime.UtcNow;

            await taxiCarRepository.AddAsync(taxiCar);

            driver.TaxiCarIds.Add(taxiCar.Id);

            driverRepository.Update(driver);

            await unitOfWork.CommitAsync();

            return Results.Ok(Result<Guid>.SuccessResult(taxiCar.Id, "تم تعين سيارة لسائق"));
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/assign-taxi-car", Handler)
                .AddEndpointFilter<AssignTaxiCarFilter>();
        }
    }
}
