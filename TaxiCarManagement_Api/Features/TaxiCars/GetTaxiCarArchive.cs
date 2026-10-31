using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiCars
{
    /// <summary>
    /// GET /taxicar-archive?taxiCarId=... — the archive (history) of a taxi car:
    /// its current drivers (owner + shared), its taxi licenses, and its
    /// assignment date.
    /// </summary>
    public static class GetTaxiCarArchive
    {
        public record DriverEntry(Guid Id, string FullName, string RelationShip);

        public record LicenseEntry(
            Guid Id,
            string DriverName,
            DateTime ExpiredAt,
            decimal Paid,
            decimal Total,
            string State,
            string HandOver,
            DateTime IssuedAt);

        public record Response(
            Guid TaxiCarId,
            string PlateNumber,
            string CarName,
            DateTime AssignedAt,
            IReadOnlyList<DriverEntry> Drivers,
            IReadOnlyList<LicenseEntry> Licenses);

        public async static Task<Result<Response>> Handler(
            [FromQuery] Guid taxiCarId,
            [FromServices] IUnitOfWork unitOfWork)
        {
            try
            {
                var taxicar = await unitOfWork.GetRepository<TaxiCar>()
                    .GetAllAsync()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(tc => tc.Id == taxiCarId);

                if (taxicar is null)
                    return Result<Response>.FailureResult("سيارة النقل غير موجودة");

                var drivers = await unitOfWork.GetRepository<Driver>()
                    .GetAllAsync()
                    .AsNoTracking()
                    .Where(d => d.OwnerTaxiCarIds.Contains(taxiCarId)
                             || d.SharedTaxiCarIds.Contains(taxiCarId))
                    .Select(d => new DriverEntry(
                        d.Id,
                        d.PersonalInfo!.FullName,
                        d.OwnerTaxiCarIds.Contains(taxiCarId) ? "مالك" : "مشترك"))
                    .ToListAsync();

                var licenses = await unitOfWork.GetRepository<TaxiLicense>()
                    .GetAllAsync()
                    .AsNoTracking()
                    .Where(l => l.TaxiCarId == taxiCarId)
                    .OrderByDescending(l => l.CreateDate)
                    .Select(l => new LicenseEntry(
                        l.Id,
                        l.Driver!.PersonalInfo!.FullName,
                        l.ExpiredAt,
                        l.Paid,
                        l.Total,
                        l.LicenseState.ToString(),
                        l.HandOverState.ToString(),
                        l.CreateDate))
                    .ToListAsync();

                return Result<Response>.SuccessResult(new Response(
                    taxicar.Id,
                    taxicar.PlateNumber ?? string.Empty,
                    $"{taxicar.Car!.Company}, {taxicar.Car.Model}",
                    taxicar.CreateDate,
                    drivers,
                    licenses));
            }
            catch (Exception ex)
            {
                return Result<Response>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/taxicar-archive", Handler);
        }
    }
}
