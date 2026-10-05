using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiLicenses
{
    public static class CreateTaxiLicense
    {
        public record CreateTaxiLicenseCommand(
            Guid TaxiCarId,
            DateTime ExpireAt,
            decimal Paid,
            decimal FeeTotal,
            string Description);

        public async static Task<Result<bool>> Handler(CreateTaxiLicenseCommand command, IUnitOfWork unitOfWork)
        {
            try
            {
                var taxiLicenseRepository = unitOfWork.GetRepository<TaxiLicense>();

                var taxiCarRepository = unitOfWork.GetRepository<TaxiCar>();

                var taxiCar = await taxiCarRepository.GetByIdAsync(command.TaxiCarId) ?? throw new Exception("Taxilicense not found");

                var taxiLicense = TaxiLicense.Create(
                    taxiCar.OwnerId,
                    command.TaxiCarId,
                    command.ExpireAt,
                    command.Paid,
                    command.FeeTotal);

                await taxiLicenseRepository.AddAsync(taxiLicense);

                taxiCar.AddTaxiLicense(taxiLicense.Id);

                await unitOfWork.GetRepository<Transaction>()
                    .AddAsync(Transaction.Create(taxiCar.OwnerId, 0, command.FeeTotal, TransactionTypes.PermitIssuance));

                if (command.Paid > 0)
                {
                    await unitOfWork.GetRepository<Transaction>()
                        .AddAsync(Transaction.Create(taxiCar.OwnerId, 0, command.Paid, TransactionTypes.PermitIssuance));

                    await unitOfWork.GetRepository<Receipt>()
                        .AddAsync(Receipt.Create(taxiCar.OwnerId, command.Paid, command.Description));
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

