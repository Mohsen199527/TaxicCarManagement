using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers
{
    public static class GetBalanceByDriverId
    {
        public record Request(Guid DriverId);
        public record Response(Guid Id, string DriverName, decimal Balance, DateTime? LastTransactionAt);

        public async static Task<Result<Response>> Handler(
            [AsParameters] Request request,
            [FromServices] IUnitOfWork unitOfWork)
        {
            var driver = await unitOfWork.GetRepository<Driver>().GetByIdAsync(request.DriverId);

            if (driver is null)
                return Result<Response>.FailureResult("السائق غير موجود");

            var transactions = unitOfWork
                .GetRepository<Transaction>()
                .FindAsync(t => t.DriverId == request.DriverId)
                .ToList();

            var balance = transactions.Sum(t => t.Debitor - t.Creditor);

            var lastTransactionAt = transactions.Max(t => (DateTime?)t.CreateDate);

            var response = new Response(driver.Id, driver.PersonalInfo?.FullName ?? "لا يوجد اسم", balance, lastTransactionAt);

            return Result<Response>.SuccessResult(response);
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/drivers/{driverId:guid}/balance", Handler);
        }
    }
}
