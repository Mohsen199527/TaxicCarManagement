using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers;

public static class AdjustmentBalance
{

    public record Command(decimal Balance);
    public async static Task<Result<bool>> Handler(
        [FromRoute] Guid id,
        [FromBody] Command command,
        [FromServices] IUnitOfWork unitOfWork)
    {
        try
        {
            var driver = await unitOfWork
                .GetRepository<Driver>()
                .GetByIdAsync(id);

            if (driver is null)
                return Result<bool>.FailureResult("السائق غير موجود");


            var difference = driver.AdjustBalance(command.Balance);
            var transaction = Transaction.Create(
                driverId: driver.Id,
                debitor: difference > 0 ? difference : 0,
                creditor: difference < 0 ?  Math.Abs(difference) : 0,
                transactionType: TransactionTypes.BalanceAdjustment);

            driver.UpdateDate = DateTime.UtcNow;

            await unitOfWork.GetRepository<Transaction>().AddAsync(transaction);

            await unitOfWork.CommitAsync();

            return Result<bool>.SuccessResult(true, "تم تعديل الرصيد الافتتاحي لسائق");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    public static void MapEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPatch("/drivers/{id:Guid}/balance-adjustments", Handler);
    }
}