using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiCars
{
    /// <summary>
    /// POST /renew-taxicar-technical-inspection — renews the technical
    /// inspection expiry date of a taxi car (domain validation keeps the
    /// new date in the future).
    /// </summary>
    public static class RenewTechnicalInspection
    {
        public record Command(Guid TaxiCarId, DateOnly NewExpireDate);

        public async static Task<Result<bool>> Handler(
            [FromBody] Command command,
            [FromServices] IUnitOfWork unitOfWork)
        {
            try
            {
                var taxicar = await unitOfWork.GetRepository<TaxiCar>()
                    .GetByIdAsync(command.TaxiCarId);

                if (taxicar is null)
                    return Result<bool>.FailureResult("سيارة النقل غير موجودة");

                taxicar.RenewTechnicalInspection(command.NewExpireDate);
                taxicar.UpdateDate = DateTime.UtcNow;

                await unitOfWork.CommitAsync();

                return Result<bool>.SuccessResult(true, "تم تجديد الفحص الفني بنجاح");
            }
            catch (DomainException ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/renew-taxicar-technical-inspection", Handler);
        }
    }

    /// <summary>
    /// POST /renew-taxicar-insurance — renews the insurance expiry date
    /// of a taxi car.
    /// </summary>
    public static class RenewInsurance
    {
        public record Command(Guid TaxiCarId, DateOnly NewExpireDate);

        public async static Task<Result<bool>> Handler(
            [FromBody] Command command,
            [FromServices] IUnitOfWork unitOfWork)
        {
            try
            {
                var taxicar = await unitOfWork.GetRepository<TaxiCar>()
                    .GetByIdAsync(command.TaxiCarId);

                if (taxicar is null)
                    return Result<bool>.FailureResult("سيارة النقل غير موجودة");

                taxicar.RenewInsuranceExpireDate(command.NewExpireDate);
                taxicar.UpdateDate = DateTime.UtcNow;

                await unitOfWork.CommitAsync();

                return Result<bool>.SuccessResult(true, "تم تجديد التأمين بنجاح");
            }
            catch (DomainException ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/renew-taxicar-insurance", Handler);
        }
    }
}
