using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiCars
{
    public static class GetDriverTaxiCars
    {
        public record Request(Guid DriverId);

        public record Response(
            Guid Id,
            string CarName,
            string ReferenceNumber,
            string SerialNumber,
            string PlateNumber,
            string EnginNumber,
            string VIN,
            DateTime LastTaxiLicense,
            DateTime TechnicalInspection,
            DateTime InsuranceExpiry);


        public static async Task<Result<IReadOnlyList<Response>>> Handler([AsParameters] Request request, IUnitOfWork unitOfWork)
        {
            try
            {
                var assignedTaxiCars = await unitOfWork
                    .GetRepository<TaxiCar>()
                    .FindAsync(taxi => taxi.OwnerId == request.DriverId)
                    .Include(p => p.Car)
                    .Select(taxi => new Response(
                        taxi.Id,
                        $"{taxi.Car.Brand}, {taxi.Car.Model}",
                        taxi.ReferenceNumber,
                        taxi.SerialNumber,
                        taxi.PlateNumber,
                        taxi.VIN,
                        taxi.EngineNumber,
                        taxi.LastTaxiLicenseDate ?? default,
                        taxi.TechnicalInspection,
                        taxi.InsuranceExpireDate))
                    .ToListAsync();

                return Result<IReadOnlyList<Response>>.SuccessResult(assignedTaxiCars);
            }
            catch (Exception ex)
            {
                return Result<IReadOnlyList<Response>>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/get-driver-taxicars", Handler);
        }
    }
}
