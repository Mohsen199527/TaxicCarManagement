using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Receipts
{
    public static class CreatePaidReceipt
    {
        public record Command(Guid DriverId, decimal Paid, string? Description);
        public static async Task<Result<bool>> Handler([FromBody] Command command, [FromServices] IUnitOfWork unitOfWork)
        {
            try
            {
                if (await unitOfWork.GetRepository<Driver>()
                    .IsExist(d => d.Id == command.DriverId) == false)
                    return Result<bool>.FailureResult("سائق غير موجود");

                if (command.Paid <= 0)
                    return Result<bool>.FailureResult("القيمة الدفع غير منطقية");

                var receipt = Receipt.Create(
                    command.DriverId,
                    command.Paid,
                    command.Description);

                var transaction = Transaction.Create(
                    driverId: command.DriverId,
                    debitor: 0,
                    creditor: command.Paid,
                    transactionType: TransactionTypes.Payment);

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
            app.MapPost("/receipts/paid", Handler);
        }
    }
}
