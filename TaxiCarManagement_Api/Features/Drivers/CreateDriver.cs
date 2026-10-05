using MediatR;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Filters.DriverFilter;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers
{
    public static class CreateDriver
    {
        public record CreateDriverCommand(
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

        public async static Task<Result<bool>> Handler(CreateDriverCommand command, IUnitOfWork unitOfWork)
        {
            var driver = Driver.Create(
                command.DriverImagePath,
                command.FullName,
                command.IdentityNumber,
                command.DateOfBirth,
                command.Gender,
                command.FullAddress,
                command.PhoneNumber,
                command.PhoneNumber2,
                command.PhoneNumber3,
                command.LicenseNumber,
                command.LicenseExpireDate,
                command.CurrentJob,
                DriverState.Active);

            await unitOfWork.GetRepository<Driver>().AddAsync(driver);

            await unitOfWork.CommitAsync();

            return Result<bool>.SuccessResult(true, "تم ادراج");
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("/create-driver", Handler)
                .AddEndpointFilter<CreateDriverFilter>();
        }
    }
}
