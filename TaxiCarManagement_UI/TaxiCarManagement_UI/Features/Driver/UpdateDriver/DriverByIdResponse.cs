

public record DriverByIdResponse(
            Guid Id,
        string? DriverImagePath,
        // PersonalInfo
        string FullName,
        string SureName,
        string MotherName,
        string POB,
        DateOnly DOB,
        string Nationality,
        MaritalStatus MaritalStatus,
        string CurrentJob,
        // AddressInfo
        string Address,
        string Locality,
        string NearestLandMark,
        // DocumentInfo
        string IdentityNumber,
        string LicenseNumber,
        DateOnly LicenseExpireDate,
        string PassportNo,
        DateOnly PassportExpireDate,
        string PlaceOfIssue,
        string RegistrationNo,
        string NationalNo,
        // ContactInfo
        string PhoneNumber,
        string RelativePhoneNumber,
        IReadOnlyList<Guid> TaxiCarIds
);

public static class DriverByIdResponseExt
{
    public static UpdateDriverModel ToModel(
        this DriverByIdResponse request,
        UpdateDriverModel model)
    {
        model.Id = request.Id;
        model.DriverImagePath = request.DriverImagePath;

        // Personal Information
        model.FullName = request.FullName;
        model.SureName = request.SureName;
        model.MotherName = request.MotherName;
        model.POB = request.POB;
        model.DOB = request.DOB.ToDateTime(TimeOnly.MinValue);
        model.Nationality = request.Nationality;
        model.MaritalStatus = request.MaritalStatus;
        model.CurrentJob = request.CurrentJob;

        // Address Information
        model.Address = request.Address;
        model.Locality = request.Locality;
        model.NearestLandMark = request.NearestLandMark;

        // Official Documents
        model.IdentityNumber = request.IdentityNumber;
        model.LicenseNumber = request.LicenseNumber;
        model.LicenseExpireDate = request.LicenseExpireDate.ToDateTime(TimeOnly.MinValue);
        model.PassportNo = request.PassportNo;
        model.PassportExpireDate = request.PassportExpireDate.ToDateTime(TimeOnly.MinValue);
        model.PlaceOfIssue = request.PlaceOfIssue;
        model.RegistrationNo = request.RegistrationNo;
        model.NationalNo = request.NationalNo;

        // Contact Information
        model.PhoneNumber = request.PhoneNumber;
        model.RelativePhoneNumber = request.RelativePhoneNumber;

        return model;
    }
}