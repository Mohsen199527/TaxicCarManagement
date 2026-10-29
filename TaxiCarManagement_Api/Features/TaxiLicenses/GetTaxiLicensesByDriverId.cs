using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiLicenses
{
    public static class GetTaxiLicensesByDriverId
    {
        public record Request(Guid DriverId, int PageNo = 1, int RowsPerPage = 30);

        public record Response(IReadOnlyList<TaxiLicenseDto> Drivers, int PageCount);

        public record TaxiLicenseDto(
            string Car,
            string ReferenceNumber,
            string SerialNumber,
            string PlateNumber,
            string OwnerName,
            LicenseState LicenseState,
            HandOverState HandOverState);

        public async static Task<Result<Response>> Handler([AsParameters] Request request, [FromServices] IUnitOfWork unitOfWork)
        {
            var taxiLicenseRepository = unitOfWork.GetRepository<TaxiLicense>();

            var query = taxiLicenseRepository.FindAsync(lic => lic.DriverId == request.DriverId);

            var pageCount = (int)Math.Ceiling((await query.CountAsync()) / (double)request.RowsPerPage);

            var taxiLicenses = await query
                .AsNoTracking()
                .OrderByDescending(lic => lic.CreateDate)
                .Skip((request.PageNo - 1) * request.RowsPerPage)
                .Take(request.RowsPerPage)
                .Select(lic => new TaxiLicenseDto(
                    $"{lic.TaxiCar.Car.Company}, {lic.TaxiCar.Car.Model}",
                    $"{lic.TaxiCar.ReferenceNumber}",
                    $"{lic.TaxiCar.SerialNumber}",
                    $"{lic.TaxiCar.PlateNumber}",
                    $"{lic.Driver.PersonalInfo.FullName}",
                    lic.LicenseState,
                    lic.HandOverState))
                .ToListAsync();

            return Result<Response>
                .SuccessResult(new Response(taxiLicenses, pageCount));
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/taxi-license", Handler);
        }
    }
}
