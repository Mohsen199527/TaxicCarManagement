using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiLicenses
{
    public static class HandOverTaxiLicense
    {
        public record CancelTaxiLicenseCommand(Guid TaxiCarLicenseId);

        public async static Task Handler(Guid taxiLicenseId, IUnitOfWork unitOfWork)
        {
            var taxiLicenseRepository = unitOfWork.GetRepository<TaxiLicense>();

            var taxiLicense = await taxiLicenseRepository.GetByIdAsync(taxiLicenseId) ?? throw new Exception("Taxilicense not found");

            taxiLicense.HandOverTaxiLicense();

            await unitOfWork.CommitAsync();
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPut("/taxi-license/{taxicLicenseId}/hand-over", Handler);
        }
    }
}
