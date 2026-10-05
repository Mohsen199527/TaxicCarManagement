using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Receipts
{
    public static class GetDriverReceipts
    {
        public record Request(string Search, int PageNo = 1, int RowsPerPage = 1);
        public record Response(IReadOnlyList<ReceiptDto> Receipts, int PageCount);
        public record ReceiptDto(Guid Id, string DriverName, string Description, decimal Amount);

        public async static Task<Result<Response>> Handler(
            [AsParameters] Request request,
            Guid driverId,
            IUnitOfWork unitOfWork)
        {
            try
            {
                var query = unitOfWork.GetRepository<Receipt>()
                    .FindAsync(receipt => (string.IsNullOrWhiteSpace(request.Search) || receipt.Description!.Contains(request.Search ?? string.Empty))
                    && receipt.DriverId == driverId);

                var pageCount = (int)Math.Ceiling((await query.CountAsync()) / (double)request.RowsPerPage);

                var receipts = await query
                    .Include(p => p.Driver)
                    .OrderByDescending(k => k.CreateDate)
                    .Skip((request.PageNo - 1) * request.RowsPerPage)
                    .Take(request.RowsPerPage)
                    .Select(receipt => new ReceiptDto(
                        receipt.Id,
                        receipt.Driver.FullName,
                        receipt.Description ?? "-",
                        receipt.Amount))
                    .ToListAsync();

                return Result<Response>.SuccessResult(new Response(receipts, pageCount));
            }
            catch (Exception ex)
            {
                return Result<Response>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/drivers/{driverId}/receipts", Handler);
        }
    }
}

