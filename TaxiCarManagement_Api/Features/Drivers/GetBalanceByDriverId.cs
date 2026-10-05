using TaxiCarManagement_Api.Common;

using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers
{
    public static class GetBalanceByDriverId
    {
        public record Request(Guid DriverId);
        public record Response(Guid Id, string DriverName, decimal Balance, DateTime LastTransactionAt);

        public async static Task<Result<Response>> Handler(
            [AsParameters] Request request,
            IUnitOfWork unitOfWork)
        {
            var driver = await unitOfWork
                .GetRepository<Driver>()
                .GetByIdAsync(request.DriverId);

            if (driver is null)
                return Result<Response>.FailureResult("Driver not found");

            var transactions = unitOfWork
                .GetRepository<Transaction>()
                .FindAsync(t => t.DriverId == request.DriverId);

            var balance = transactions.Sum(t => t.Debitor - t.Creditor);
            var response = new Response(driver.Id, driver.FullName ?? "-", balance, DateTime.Now);

            return Result<Response>.SuccessResult(response);
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/drivers/{driverId}/balance", Handler);
        }
    }
}
