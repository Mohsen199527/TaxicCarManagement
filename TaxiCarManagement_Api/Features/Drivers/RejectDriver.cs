using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers;

public static class RejectDriver
{

    public async static Task<Result<bool>> Handler(
        [FromRoute] Guid id,
        [FromServices] IUnitOfWork unitOfWork)
    {
        try
        {
            var driver = await unitOfWork
                .GetRepository<Driver>()
                .GetByIdAsync(id);

            if (driver is null)
                return Result<bool>.FailureResult("السائق غير موجود");


            driver.Reject(Guid.NewGuid(), DateTime.UtcNow);

            await unitOfWork.CommitAsync();

            return Result<bool>.SuccessResult(true, "تم الرفض السائق");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    public static void MapEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/reject-driver/{id:guid}", Handler);
    }
}