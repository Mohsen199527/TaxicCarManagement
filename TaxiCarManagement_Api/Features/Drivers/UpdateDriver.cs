using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Filters.DriverFilter;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers
{
    public static class UpdateDriver
    {
        public record UpdateDriverCommand(
            Guid Id,
            string? DriverImagePath,
            string FullName,
            string IdentityNumber,
            DateTime DateOfBirth,
            string Gender,
            string FullAddress,
            string PhoneNumber,
            string? PhoneNumber2,
            string? PhoneNumber3,
            string LicenseNumber,
            DateTime LicenseExpireDate,
            string CurrentJob);

        public async static Task<Result<bool>> Handler(UpdateDriverCommand command, IUnitOfWork unitOfWork)
        {
            var repo = unitOfWork.GetRepository<Driver>();

            var driver = await repo.GetByIdAsync(command.Id);

            if (driver is null)
                return Result<bool>.FailureResult("السائق غير موجود");

            driver.DriverImagePath = command.DriverImagePath;
            driver.FullName = command.FullName;
            driver.IdentityNumber = command.IdentityNumber;
            driver.DateOfBirth = command.DateOfBirth;
            driver.Gender = command.Gender;
            driver.FullAddress = command.FullAddress;
            driver.PhoneNumber = command.PhoneNumber;
            driver.PhoneNumber2 = command.PhoneNumber2;
            driver.PhoneNumber3 = command.PhoneNumber3;
            driver.LicenseNumber = command.LicenseNumber;
            driver.LicenseExpireDate = command.LicenseExpireDate;
            driver.CurrentJob = command.CurrentJob;

            repo.Update(driver);

            await unitOfWork.CommitAsync();

            return Result<bool>.SuccessResult(true, "تم التحديث");
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPut("/update-driver", Handler)
                .AddEndpointFilter<CreateDriverFilter>();
        }
    }
}
