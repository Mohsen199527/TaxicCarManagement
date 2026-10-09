using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers
{
    public static class GetAllDrivers
    {
        public record Request(string? keyword, int PageNo = 1, int RowsPerPage = 10);

        public record Response(IReadOnlyList<DriverDto> Drivers, int PageCount);

        public record DriverDto(
            Guid Id,
            string? DriverImagePath,
            string FullName,
            string IdentityNumber,
            DateTime DateOfBirth,
            string Nationality,
            string FullAddress,
            string PhoneNumber,
            string? RelativePhoneNumber,
            string LicenseNumber,
            DateTime LicenseExpireDate,
            string CurrentJob,
            string DriverState);

        public async static Task<Result<Response>> Handler([AsParameters] Request request, IUnitOfWork unitOfWork)
        {
            var pageNo = request.PageNo < 1 ? 1 : request.PageNo;
            var rowsPerPage = request.RowsPerPage < 1 ? 10 : request.RowsPerPage;
            var skip = (pageNo - 1) * rowsPerPage;
            var keyword = request.keyword?.Trim() ?? string.Empty;

            var query = unitOfWork.GetRepository<Domain.Driver>()
                .GetAllAsync()
                .Where(driver =>
                    EF.Functions.Like(driver.PersonalInfo.FullName, $"%{keyword}%")
                    || EF.Functions.Like(driver.OfficialDocuments.PersonalIdentity, $"%{keyword}%")
                    || EF.Functions.Like(driver.PersonalInfo.CurrentJob, $"%{keyword}%")
                    || EF.Functions.Like(driver.OfficialDocuments.LiceneseIdentity, $"%{keyword}%")
                    || EF.Functions.Like(driver.ContactInfo.PhoneNo, $"%{keyword}%")
                    || EF.Functions.Like(driver.ContactInfo.RelativePhoneNo, $"%{keyword}%"));

            var totalCount = await query.CountAsync();
            var pageCount = (int)Math.Ceiling(totalCount / (double)rowsPerPage);

            var drivers = await query
                .OrderByDescending(d => d.CreateDate)
                .Skip(skip)
                .Take(rowsPerPage)
                .Select(driver => new DriverDto(
                    driver.Id,
                    driver.PersonalInfo.DriverImagePath,
                    driver.PersonalInfo.FullName,
                    driver.OfficialDocuments.PersonalIdentity,
                    driver.PersonalInfo.DOB.ToDateTime(TimeOnly.MinValue),
                    driver.PersonalInfo.Nationality,
                    driver.AddressInfo.Address,
                    driver.ContactInfo.PhoneNo,
                    driver.ContactInfo.RelativePhoneNo,
                    driver.OfficialDocuments.LiceneseIdentity,
                    driver.OfficialDocuments.LiceneseExpireAt.ToDateTime(TimeOnly.MinValue),
                    driver.PersonalInfo.CurrentJob,
                    driver.DriverState.ToString()))
                .ToListAsync();

            return Result<Response>
                .SuccessResult(new Response(drivers, pageCount));
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/get-all-drivers", Handler);
        }
    }
}
