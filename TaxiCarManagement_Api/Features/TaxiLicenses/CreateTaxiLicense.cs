using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiLicenses
{
    public static class CreateTaxiLicense
    {
        public record CreateTaxiLicenseCommand(
            Guid DriverId,
            Guid TaxiCarId,
            DateTime ExpireAt,
            decimal Paid,
            decimal FeeTotal,
            string Description);

        public async static Task<Result<bool>> Handler([FromBody] CreateTaxiLicenseCommand command, [FromServices] IUnitOfWork unitOfWork)
        {
            try
            {
                var transDate = DateTime.UtcNow;

                var taxiLicenseRepository = unitOfWork.GetRepository<TaxiLicense>();

                var taxiCarRepository = unitOfWork.GetRepository<TaxiCar>();

                var driverRepository = unitOfWork.GetRepository<Driver>();

                if (await taxiCarRepository.IsExist(t => t.Id == command.TaxiCarId) is false)
                    return Result<bool>.FailureResult("السيارة غير موجودة");

                var driver = await driverRepository.GetByIdAsync(command.DriverId);

                if (driver is null)
                    return Result<bool>.FailureResult("السائق غير موجودة");

                // منع التصريح المزدوج: لا يجوز وجود تصريح نشط لنفس السائق على نفس السيارة
                if (await taxiLicenseRepository.IsExist(t =>
                        t.DriverId == command.DriverId &&
                        t.TaxiCarId == command.TaxiCarId &&
                        t.LicenseState == LicenseState.Activate))
                    return Result<bool>.FailureResult("يوجد تصريح نشط مسبقاً لهذا السائق على هذه السيارة");

                var taxiLicense = TaxiLicense.Create(
                    command.DriverId,
                    command.TaxiCarId,
                    command.ExpireAt,
                    command.Paid,
                    command.FeeTotal);

                driver.Debit(command.FeeTotal, transDate);

                await taxiLicenseRepository.AddAsync(taxiLicense);

                await unitOfWork.GetRepository<Transaction>()
                    .AddAsync(Transaction.Create(command.DriverId, command.FeeTotal, 0, TransactionTypes.PermitIssuance));

                if (command.Paid > 0)
                {
                    await unitOfWork.GetRepository<Transaction>()
                        .AddAsync(Transaction.Create(command.DriverId, 0, command.Paid, TransactionTypes.PermitIssuance));

                    await unitOfWork.GetRepository<Receipt>()
                        .AddAsync(Receipt.Create(command.DriverId, command.Paid, command.Description));

                    driver.Credit(command.Paid, transDate);
                }

                await unitOfWork.CommitAsync();

                return Result<bool>.SuccessResult(true, "تم انشاء تصريح");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/taxi-license", Handler);
        }

    }
}

