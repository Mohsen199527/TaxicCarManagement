using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Receipts
{
    public static class GetAllReceipts
    {
        public record Request(string Search, int PageNo = 1, int RowsPerPage = 30);
        public record Response(IReadOnlyList<ReceiptDto> Receipts, int PageCount);
        public record ReceiptDto(Guid Id, string DriverName, string Description, decimal Amount);

        public async static Task<Result<Response>> Handler([AsParameters] Request request, [FromServices] IUnitOfWork unitOfWork)
        {
            var query = unitOfWork.GetRepository<Receipt>()
                .FindAsync(receipt => 
                string.IsNullOrWhiteSpace(request.Search) 
                || receipt.Description.Contains(request.Search)
                || receipt.Driver.PersonalInfo.FullName.Contains(request.Search));

            var pageCount = (int)Math.Ceiling((await query.CountAsync()) / (double)request.RowsPerPage);

            var receipts = await query
                .OrderByDescending(k => k.CreateDate)
                .Skip((request.PageNo - 1) * request.RowsPerPage)
                .Take(request.RowsPerPage)
                .Select(receipt => new ReceiptDto(
                    receipt.Id,
                    receipt.Driver.PersonalInfo.FullName,
                    receipt.Description,
                    receipt.Amount))
                .ToListAsync();

            return Result<Response>.SuccessResult(new Response(receipts, pageCount));
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/receipts", Handler);
        }
    }
}
