using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Common;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers
{
    public static class GetDriverById
    {
        public record Request(Guid Id);

        public record Response(
            Guid Id,
            string? DriverImagePath,
            string FullName,
            string SureName,
            string MotherName,
            string PlaceOfBirth,
            DateTime DateOfBirth,
            string Nationality,
            string MaritalStatus,
            string CurrentJob,
            string Address,
            string Locality,
            string NearestLandMark,
            string IdentityNumber,
            string LicenseNumber,
            DateTime LicenseExpireDate,
            string PassportNo,
            DateTime PassportExpireDate,
            string PlaceOfIssue,
            string RegistrationNo,
            string NationalNo,
            string PhoneNumber,
            string RelativePhoneNumber,
            string DriverState,
            IReadOnlyList<Guid> TaxiCarIds);

        public async static Task<Result<Response>> Handler([AsParameters] Request request, IUnitOfWork unitOfWork)
        {
            var driver = await unitOfWork
                .GetRepository<Driver>()
                .GetAllAsync()
                .Where(d => d.Id == request.Id)
                .Select(d => new Response(
                    d.Id,
                    d.PersonalInfo.DriverImagePath,
                    d.PersonalInfo.FullName,
                    d.PersonalInfo.SureName,
                    d.PersonalInfo.MotherName,
                    d.PersonalInfo.POB,
                    d.PersonalInfo.DOB.ToDateTime(TimeOnly.MinValue),
                    d.PersonalInfo.Nationality,
                    d.PersonalInfo.MaritalStatus.ToString(),
                    d.PersonalInfo.CurrentJob,
                    d.AddressInfo.Address,
                    d.AddressInfo.Locality,
                    d.AddressInfo.NearestLandMark,
                    d.OfficialDocuments.PersonalIdentity,
                    d.OfficialDocuments.LiceneseIdentity,
                    d.OfficialDocuments.LiceneseExpireAt.ToDateTime(TimeOnly.MinValue),
                    d.OfficialDocuments.PassportNo,
                    d.OfficialDocuments.PassportExpireAt.ToDateTime(TimeOnly.MinValue),
                    d.OfficialDocuments.PlaceOfIssue,
                    d.OfficialDocuments.RegistrationNo,
                    d.OfficialDocuments.NationalNo,
                    d.ContactInfo.PhoneNo,
                    d.ContactInfo.RelativePhoneNo,
                    d.DriverState.ToString(),
                    d.TaxiCarIds))
                .FirstOrDefaultAsync();

            if (driver is null)
                return Result<Response>.FailureResult("السائق غير موجود");

            return Result<Response>.SuccessResult(driver);
        }

        public static void MapEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/get-driver-by-id", Handler);
        }
    }
}
