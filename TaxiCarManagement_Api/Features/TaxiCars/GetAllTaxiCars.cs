using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiCars
{
    /// <summary>
    /// GET /get-all-taxicars — brings every taxi car with its full information:
    /// identity, technical inspection &amp; insurance (with expired/expiring status),
    /// owner and the drivers linked to it.
    /// </summary>
    public static class GetAllTaxiCars
    {
        public record Response(
            Guid TaxiCarId,
            string PlateNumber,
            string ReferenceNumber,
            string SerialNumber,
            string VIN,
            string CarName,
            int ReleaseYear,
            DateOnly TechnicalInspection,
            bool IsTechnicalInspectionExpired,
            DateOnly InsuranceExpireDate,
            bool IsInsuranceExpired,
            DateTime AssignedAt,
            Guid OwnerId,
            string OwnerName,
            IReadOnlyList<string> SharedWith);

        public async static Task<Result<IReadOnlyList<Response>>> Handler(
            [FromServices] IUnitOfWork unitOfWork)
        {
            try
            {
                var today = DateOnly.FromDateTime(DateTime.Today);

                var cars = await unitOfWork.GetRepository<TaxiCar>()
                    .GetAllAsync()
                    .AsNoTracking()
                    .Select(tc => new
                    {
                        tc.Id,
                        tc.PlateNumber,
                        tc.ReferenceNumber,
                        tc.SerialNumber,
                        tc.VIN,
                        Company = tc.Car!.Company,
                        Model = tc.Car.Model,
                        tc.Car.ReleaseYear,
                        tc.TechnicalInspection,
                        tc.InsuranceExpireDate,
                        tc.CreateDate,
                        tc.OwnerId
                    })
                    .ToListAsync();

                // owners + shared links are read from the driver side
                // (OwnerTaxiCarIds / SharedTaxiCarIds primitive collections).
                var drivers = await unitOfWork.GetRepository<Driver>()
                    .GetAllAsync()
                    .AsNoTracking()
                    .Select(d => new
                    {
                        d.Id,
                        FullName = d.PersonalInfo!.FullName,
                        d.OwnerTaxiCarIds,
                        d.SharedTaxiCarIds
                    })
                    .ToListAsync();

                var responses = cars.Select(tc =>
                {
                    var ownerName = drivers
                        .FirstOrDefault(d => d.Id == tc.OwnerId)?.FullName ?? "غير محدد";

                    var sharedWith = drivers
                        .Where(d => d.SharedTaxiCarIds.Contains(tc.Id))
                        .Select(d => d.FullName)
                        .ToList();

                    return new Response(
                        tc.Id,
                        tc.PlateNumber ?? string.Empty,
                        tc.ReferenceNumber ?? string.Empty,
                        tc.SerialNumber ?? string.Empty,
                        tc.VIN ?? string.Empty,
                        $"{tc.Company}, {tc.Model}",
                        tc.ReleaseYear,
                        tc.TechnicalInspection,
                        tc.TechnicalInspection <= today,
                        tc.InsuranceExpireDate,
                        tc.InsuranceExpireDate <= today,
                        tc.CreateDate,
                        tc.OwnerId,
                        ownerName,
                        sharedWith);
                })
                .OrderByDescending(r => r.AssignedAt)
                .ToList();

                return Result<IReadOnlyList<Response>>.SuccessResult(responses);
            }
            catch (Exception ex)
            {
                return Result<IReadOnlyList<Response>>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/get-all-taxicars", Handler);
        }
    }
}
