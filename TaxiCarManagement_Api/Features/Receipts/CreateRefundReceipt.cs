using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Receipts
{
    public static class CreateRefundReceipt
    {
        public record Command(Guid DriverId, decimal Paid, string? Description);
        public static async Task<Result<bool>> Handler([FromBody] Command command, [FromServices] IUnitOfWork unitOfWork)
        {
            try
            {
                var transDate = DateTime.UtcNow;

                var driver = await unitOfWork.GetRepository<Driver>()
                    .GetByIdAsync(command.DriverId);

                if (driver is null)
                    return Result<bool>.FailureResult("السائق غير موجودة");

                if (command.Paid <= 0)
                    return Result<bool>.FailureResult("القيمة الدفع غير منطقية");

                var receipt = Receipt.Create(
                    driver.Id,
                    command.Paid,
                    command.Description);

                var transaction = Transaction.Create(
                    driverId: driver.Id,
                    debitor: command.Paid,
                    creditor: 0,
                    transactionType: TransactionTypes.Refund);

                driver.Debit(command.Paid, transDate);

                await unitOfWork.GetRepository<Receipt>().AddAsync(receipt);
                await unitOfWork.GetRepository<Transaction>().AddAsync(transaction);

                await unitOfWork.CommitAsync();

                return Result<bool>.SuccessResult(true, "تم انشاء ايصال استلام");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/receipts/refund", Handler);
        }
    }
}
