using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiLicenses
{
    public static class CancelTaxiLicense
    {
        public async static Task<Result<bool>> Handler([FromRoute] Guid taxiLicenseId, [FromServices] IUnitOfWork unitOfWork)
        {
            try
            {
                var transDate = DateTime.UtcNow;

                var taxiLicense = await unitOfWork.GetRepository<TaxiLicense>().GetByIdAsync(taxiLicenseId)
                    ?? throw new Exception("التصريح غير موجود");

                taxiLicense.CancelTaxiLicense();

                var driver = await unitOfWork.GetRepository<Driver>().GetByIdAsync(taxiLicense.DriverId);

                if (driver is null)
                    throw new DomainException("السائق غير موجود");

                driver.Credit(taxiLicense.Total, transDate);

                await unitOfWork.GetRepository<Transaction>()
                    .AddAsync(Transaction.Create(
                        taxiLicense.DriverId,
                        0,
                        taxiLicense.Total,
                        TransactionTypes.CancelPermitIssuance));

                await unitOfWork.CommitAsync();

                return Result<bool>.SuccessResult(true, "تم الغاء التصريح");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPut("/taxi-license/{taxiLicenseId}/cancel", Handler);
        }
    }
}
