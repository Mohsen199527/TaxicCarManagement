
using Microsoft.AspNetCore.Mvc;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Settings
{
        public static class UpdateSetting
    {
        public record Command(Guid Id, string CompanyName, string Description, string CompanyLogoPath, string TaxiLicenseNotation);

        public static async Task<Result<bool>> Handler(
            Command command,
            [FromServices] IUnitOfWork unitOfWork)
        {
            try
            {
                var settingRepository = unitOfWork.GetRepository<Setting>();

                var setting = await settingRepository.GetByIdAsync(command.Id) ?? throw new Exception("الإعدادات غير موجودة");

                setting.CompanyName = command.CompanyName;
                setting.Description = command.Description;
                setting.CompanyLogoPath = command.CompanyLogoPath;
                setting.TaxiLicenseNotation = command.TaxiLicenseNotation;

                settingRepository.Update(setting);
                await unitOfWork.CommitAsync();

                return Result<bool>.SuccessResult(true, "تم تحديث الإعدادات بنجاح");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPut("/settings", Handler);
        }
    }
}