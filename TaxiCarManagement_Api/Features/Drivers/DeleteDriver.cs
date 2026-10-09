using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers
{
    public static class DeleteDriver
    {
        public record DeleteDriverCommand(Guid Id);

        public async static Task<IResult> Handler(DeleteDriverCommand command, IUnitOfWork unitOfWork)
        {
            var driver = await unitOfWork
                .GetRepository<Driver>()
                .GetByIdAsync(command.Id);

            if (driver is null)
                return Results.BadRequest(Result<bool>.FailureResult("السائق غير موجود"));

            var hasTransactions = await unitOfWork
                .GetRepository<Transaction>()
                .FindAsync(t => t.DriverId == command.Id)
                .AnyAsync();

            if (driver.TaxiCarIds.Count > 0 || hasTransactions)
                return Results.BadRequest(Result<bool>.FailureResult("لا يمكن حذف سائق مرتبط بسيارات أو معاملات، قم بإلغاء التعيينات أولاً"));

            unitOfWork.GetRepository<Driver>().Remove(driver);

            await unitOfWork.CommitAsync();

            return Results.Ok(Result<bool>.SuccessResult(true, "تم الحذف"));
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapDelete("/delete-driver", Handler);
        }
    }
}
