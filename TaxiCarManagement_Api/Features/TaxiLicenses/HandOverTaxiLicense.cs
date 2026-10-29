using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiLicenses;

public static class HandOverTaxiLicense
{
    public record CancelTaxiLicenseCommand(Guid TaxiCarLicenseId);

    public async static Task<Result<bool>> Handler(
        [FromRoute] Guid taxiLicenseId,
        [FromServices] IUnitOfWork unitOfWork)
    {
        try
        {
            var taxiLicense = await unitOfWork.GetRepository<TaxiLicense>().GetByIdAsync(taxiLicenseId)
                ?? throw new Exception("التصريح غير موجود");

            taxiLicense.CancelTaxiLicense();

            await unitOfWork.CommitAsync();

            return Result<bool>.SuccessResult(true, "تم تسليم التصريح");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    public static void MapEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/taxi-license/{taxicLicenseId}/hand-over", Handler);
    }
}
