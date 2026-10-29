using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiLicenses
{
    public static class GetAllTaxiLicenses
    {
        public record Request(
            string? Search,
            LicenseState? LicenseState,
            int PageNo = 1,
            int RowsPerPage = 30);

        public record Response(IReadOnlyList<TaxiLicenseDto> Licenses, int PageCount);

        public record TaxiLicenseDto(
            Guid Id,
            string DriverName,
            string Car,
            string PlateNumber,
            decimal Total,
            decimal Paid,
            DateTime ExpiredAt,
            DateTime CreateDate,
            LicenseState LicenseState,
            HandOverState HandOverState);

        public async static Task<Result<Response>> Handler([AsParameters] Request request, [FromServices] IUnitOfWork unitOfWork)
        {
            var search = request.Search?.Trim() ?? string.Empty;

            var query = unitOfWork.GetRepository<TaxiLicense>()
                .GetAllAsync();

            if (request.LicenseState is not null)
                query = query.Where(lic => lic.LicenseState == request.LicenseState);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(lic =>
                    EF.Functions.Like(lic.Driver!.PersonalInfo.FullName, $"%{search}%") ||
                    EF.Functions.Like(lic.TaxiCar!.PlateNumber!, $"%{search}%"));

            var pageCount = (int)Math.Ceiling((await query.CountAsync()) / (double)request.RowsPerPage);

            var taxiLicenses = await query
                .AsNoTracking()
                .OrderByDescending(lic => lic.CreateDate)
                .Skip((request.PageNo - 1) * request.RowsPerPage)
                .Take(request.RowsPerPage)
                .Select(lic => new TaxiLicenseDto(
                    lic.Id,
                    $"{lic.Driver.PersonalInfo.FullName}",
                    $"{lic.TaxiCar.Car.Company}, {lic.TaxiCar.Car.Model}",
                    $"{lic.TaxiCar.PlateNumber}",
                    lic.Total,
                    lic.Paid,
                    lic.ExpiredAt,
                    lic.CreateDate,
                    lic.LicenseState,
                    lic.HandOverState))
                .ToListAsync();

            return Result<Response>
                .SuccessResult(new Response(taxiLicenses, pageCount));
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/taxi-licenses", Handler);
        }
    }
}
