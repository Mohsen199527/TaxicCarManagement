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
                var receipt = Receipt.Create(command.DriverId, command.Paid, command.Description);
                // add condition where if paid value was by negative make refound else payment 
                var transaction = Transaction.Create(command.DriverId, 0, command.Paid, TransactionTypes.Payment);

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
            app.MapPost("/receipts", Handler);
        }
    }
}
