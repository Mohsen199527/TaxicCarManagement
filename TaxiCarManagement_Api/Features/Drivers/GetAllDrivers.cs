using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers
{
    public static class GetAllDrivers
    {
        public record Request(string keyword, int PageNo = 1, int RowsPerPage = 1);

        public record Response(IReadOnlyList<DriverDto> Drivers, int PageCount);

        public record DriverDto(Guid Id,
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

        public async static Task<Result<Response>> Handler([AsParameters] Request request, IUnitOfWork unitOfWork)
        {
            var skip = (request.PageNo - 1) * request.RowsPerPage;

            var query = unitOfWork.GetRepository<Domain.Driver>()
                .FindAsync(driver =>
                driver.FullName.Contains(request.keyword)
                || driver.IdentityNumber.Contains(request.keyword)
                || driver.CurrentJob.Contains(request.keyword)
                || driver.LicenseNumber.Contains(request.keyword)
                || driver.PhoneNumber.Contains(request.keyword)
                || driver.PhoneNumber2.Contains(request.keyword)
                || driver.PhoneNumber3.Contains(request.keyword)
                );

            var pageCount = (int)Math.Ceiling((await query.CountAsync()) / (double)request.RowsPerPage);

            var drivers = await query.OrderByDescending(k => k.CreateDate)
                .Skip(skip)
                .Take(request.RowsPerPage)
                .Select(driver => new DriverDto(
                    driver.Id,
                    driver.DriverImagePath,
                    driver.FullName,
                    driver.IdentityNumber,
                    driver.DateOfBirth,
                    driver.Gender,
                    driver.FullAddress,
                    driver.PhoneNumber,
                    driver.PhoneNumber2,
                    driver.PhoneNumber3,
                    driver.LicenseNumber,
                    driver.LicenseExpireDate,
                    driver.CurrentJob))
                .ToListAsync() ?? [];

            return Result<Response>
                .SuccessResult(new Response(drivers, pageCount));
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/get-all-drivers", Handler);
        }
    }
}
