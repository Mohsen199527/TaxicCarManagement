using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Settings
{
    public static class CreateSetting
    {
        public record Command(string CompanyName, string Description, string CompanyLogoPath, string TaxiLicenseNotation);

        public static async Task<Result<bool>> Handler(
            Command command,
            IUnitOfWork unitOfWork)
        {
            try
            {
                var settingRepository = unitOfWork.GetRepository<Setting>();

                var setting = Setting.Create(
                    command.CompanyName,
                    command.Description,
                    command.CompanyLogoPath,
                    command.TaxiLicenseNotation);

                await settingRepository.AddAsync(setting);
                await unitOfWork.CommitAsync();

                return Result<bool>.SuccessResult(true, "تم إنشاء الإعدادات بنجاح");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/settings", Handler);
        }
    }
}
