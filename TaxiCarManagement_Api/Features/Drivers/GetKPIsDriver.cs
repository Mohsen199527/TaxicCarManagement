
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers;

public static class GetKPIsDriver
{
    public record Response(int Counts, int ValidLicense, int ExpiredLicense, int Reviews);

    public static async Task<Result<Response>> Handler([FromServices] IUnitOfWork unitOfWork)
    {
        try
        {
            var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);

            var query = unitOfWork.GetRepository<Driver>().GetAllAsync();
            var counts = await query.CountAsync(d => d.IsApproved);
            var validLicense = await query.CountAsync(d => d.OfficialDocuments.LiceneseExpireAt > currentDate && d.IsApproved);
            var expiredLicense = await query.CountAsync(d => d.OfficialDocuments.LiceneseExpireAt <= currentDate && d.IsApproved);
            var reviews = await query.CountAsync(d => d.DriverState == DriverState.Pending);

            return Result<Response>.SuccessResult(new Response(counts, validLicense, expiredLicense, reviews));
        }
        catch (Exception ex)
        {
            return Result<Response>.FailureResult(ex.Message);
        }
    }

    public static void MapEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/driver-kpis", Handler);
    }
}