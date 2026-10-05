using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.TaxiLicenses
{
    public static class CancelTaxiLicense
    {
        public async static Task Handler(Guid taxiLicenseId, IUnitOfWork unitOfWork)
        {
            var taxiLicenseRepository = unitOfWork.GetRepository<TaxiLicense>();

            var taxiLicense = await taxiLicenseRepository.GetByIdAsync(taxiLicenseId) ?? throw new Exception("Taxilicense not found");

            taxiLicense.CancelTaxiLicense();

            await unitOfWork.CommitAsync();
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPut("/taxic-license/{taxicLicenseId}/cancel", Handler);
        }
    }
}
