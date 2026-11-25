using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers;

public static class GetAllDrivers
{

    public enum LicenseOptions
    {
        Activate = 1,
        Expired = 2,
        LessThan30 = 3,
    }

    public record Request(
        string? Keyword,
        DriverState? DriverState,
        LicenseOptions? LicenseOption,
        int PageNo = 1,
        int RowsPerPage = 10);

    public record Response(
        IReadOnlyList<DriverResponse> Drivers,
        int PageCount);

    public record TaxiCarResponse(
        string PlateNumber,
        string Car,
        int ReleaseYear,
        string ReferenceNumber,
        DateOnly TechnicalInspectionExpireDate,
        DateOnly InsuranceExpireDate,
        string SerialNumber,
        string VIN,
        string EngineCapacity,
        bool IsOwner);

    public record DriverResponse(
        Guid Id,
        string DriverImagePath,
        string FullName,
        string SureName,
        string MotherName,
        string POB,
        DateOnly DOB,
        string Nationality,
        string CurrentJob,
        string IdentityNumber,
        string LicenseNumber,
        DateOnly LicenseExpireDate,
        string PassportNo,
        DateOnly PassportExpireDate,
        string PlaceOfIssue,
        string RegistrationNo,
        string NationalNo,
        string FullAddress,
        string PhoneNumber,
        string RelativePhoneNumber,
        DriverState DriverState,
        bool IsApproved,
        Guid? ReviewBy,
        DateTime? ReviewAt,
        decimal OpeningBalance,
        decimal Balance,
        DateTime CreateDate,
        DateTime? UpdateDate,
        IEnumerable<TaxiCarResponse> TaxiCars);

    public static async Task<Result<Response>> Handler(
        [AsParameters] Request request,
        [FromServices] IUnitOfWork unitOfWork)
    {

        var pageNo = Math.Max(1, request.PageNo);
        var rowsPerPage = Math.Clamp(request.RowsPerPage, 1, 100);

        var driverQuery = BuildQuery(request, unitOfWork
            .GetRepository<Driver>()
            .GetAllAsync());

        // 2. Count
        var totalCount = await driverQuery.CountAsync();

        var pageCount = (int)Math.Ceiling(
            (double)totalCount / rowsPerPage);

        if (pageCount > 0)
            pageNo = Math.Min(pageNo, pageCount);

        var skip = (pageNo - 1) * rowsPerPage;

        // 3. Taxi cars query
        var taxiCarQuery = unitOfWork
            .GetRepository<TaxiCar>()
            .GetAllAsync();

        // 4. Project drivers and their taxi cars
        var drivers = await driverQuery
            .OrderByDescending(d => d.CreateDate)
            .Skip(skip)
            .Take(rowsPerPage)
            .Select(driver => new DriverResponse(
                driver.Id,
                driver.Image.Avatar,
                driver.PersonalInfo.FullName,
                driver.PersonalInfo.SureName,
                driver.PersonalInfo.MotherName,
                driver.PersonalInfo.POB,
                driver.PersonalInfo.DOB,
                driver.PersonalInfo.Nationality,
                driver.PersonalInfo.CurrentJob,

                driver.OfficialDocuments.PersonalIdentity,
                driver.OfficialDocuments.LiceneseIdentity,
                driver.OfficialDocuments.LiceneseExpireAt,
                driver.OfficialDocuments.PassportNo,
                driver.OfficialDocuments.PassportExpireAt,
                driver.OfficialDocuments.PlaceOfIssue,
                driver.OfficialDocuments.RegistrationNo,
                driver.OfficialDocuments.NationalNo,

                driver.AddressInfo.Address + ", " +
                driver.AddressInfo.Locality + ", " +
                driver.AddressInfo.NearestLandMark,

                driver.ContactInfo.PhoneNo,
                driver.ContactInfo.RelativePhoneNo,

                driver.DriverState,
                driver.IsApproved,
                driver.ReviewBy,
                driver.ReviewAt,
                driver.OpeningBalance,
                driver.Balance,
                driver.CreateDate,
                driver.UpdateDate,

                // Nested taxi cars projection
                taxiCarQuery
                .Where(car =>
                    car.OwnerId == driver.Id ||
                    EF.Property<List<Guid>>(driver, "_sharedTaxiCarIds").Contains(car.Id))
                    .Select(car => new TaxiCarResponse(
                        car.PlateNumber,
                        car.Car.Company + ", " + car.Car.Model,
                        car.Car.ReleaseYear,
                        car.ReferenceNumber,
                        car.TechnicalInspection,
                        car.InsuranceExpireDate,
                        car.SerialNumber,
                        car.VIN,
                        car.Car.EnginCapacity.ToString(),
                        car.OwnerId == driver.Id
                    ))
                    .ToList()
            ))
            .ToListAsync();

        return Result<Response>.SuccessResult(
            new Response(drivers, pageCount));
    }

    static IQueryable<Driver> BuildQuery(Request request, IQueryable<Driver> driverQuery)
    {
        // 1. Keyword filter
        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var keyword = $"%{request.Keyword}%";

            driverQuery = driverQuery.Where(d =>
                EF.Functions.Like(d.PersonalInfo.FullName, keyword) ||
                EF.Functions.Like(d.OfficialDocuments.PersonalIdentity, keyword) ||
                EF.Functions.Like(d.PersonalInfo.CurrentJob, keyword) ||
                EF.Functions.Like(d.OfficialDocuments.LiceneseIdentity, keyword) ||
                EF.Functions.Like(d.ContactInfo.PhoneNo, keyword) ||
                EF.Functions.Like(d.ContactInfo.RelativePhoneNo, keyword));
        }

        // 2. Driver state filter
        if (request.DriverState.HasValue)
        {
            driverQuery = driverQuery.Where(d =>
                d.DriverState == request.DriverState.Value);
        }

        // 3. License expiration filter
        var today = DateOnly.FromDateTime(DateTime.Today);

        driverQuery = request.LicenseOption switch
        {
            LicenseOptions.Activate => driverQuery.Where(d =>
                d.OfficialDocuments.LiceneseExpireAt >= today),

            LicenseOptions.Expired => driverQuery.Where(d =>
                d.OfficialDocuments.LiceneseExpireAt < today),

            LicenseOptions.LessThan30 => driverQuery.Where(d =>
                d.OfficialDocuments.LiceneseExpireAt >= today &&
                d.OfficialDocuments.LiceneseExpireAt <= today.AddDays(30)),

            null => driverQuery,

            _ => throw new ArgumentOutOfRangeException(
                nameof(request.LicenseOption),
                request.LicenseOption,
                "Invalid license option.")
        };

        return driverQuery;
    }

    public static void MapEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/get-all-drivers", Handler);
    }
}
