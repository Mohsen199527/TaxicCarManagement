using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Settings
{
    public static class GetSetting
    {
        public record Response(string CompanyName, string Description, string CompanyLogoPath, string TaxiLicenseNotation);
        public static async Task<Result<Response>> Handler(IUnitOfWork unitOfWork)
        {
            try
            {
                var settingRepository = unitOfWork.GetRepository<Setting>();

                var setting = await settingRepository.GetAllAsync().Select(s => new Response(
                    s.CompanyName,
                    s.Description,
                    s.CompanyLogoPath,
                    s.TaxiLicenseNotation
                )).FirstOrDefaultAsync() ?? throw new Exception("الإعدادات غير موجودة");

                return Result<Response>.SuccessResult(setting);
            }
            catch (Exception ex)
            {
                return Result<Response>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/settings", Handler);
        }
    }
}