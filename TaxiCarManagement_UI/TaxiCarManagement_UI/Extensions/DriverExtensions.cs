using TaxiCarManagement_UI.Contracts.DTOs;
using TaxiCarManagement_UI.Features.Driver;

namespace TaxiCarManagement_UI.Extensions
{
    public static class DriverExtensions
    {
        /// <summary>سطر القائمة (DriverDto) إلى نموذج الكيان الجذري DriverModel.</summary>
        public static DriverModel ToModel(this DriverDto @this)
            => new DriverModel()
            {
                Id = @this.Id,
                FullName = @this.FullName,
                DateOfBirth = @this.DateOfBirth,
                Nationality = @this.Nationality,
                CurrentJob = @this.CurrentJob,
                DriverImagePath = @this.DriverImagePath,
                Address = @this.FullAddress,
                IdentityNumber = @this.IdentityNumber,
                LicenseNumber = @this.LicenseNumber,
                LicenseExpireDate = @this.LicenseExpireDate,
                PhoneNumber = @this.PhoneNumber,
                RelativePhoneNumber = @this.RelativePhoneNumber ?? string.Empty,
                DriverState = @this.DriverState,
            };

        /// <summary>تفاصيل السائق الكاملة (DriverDetailDto) إلى نموذج الكيان الجذري DriverModel.</summary>
        public static DriverModel ToModel(this DriverDetailDto @this)
            => new DriverModel()
            {
                Id = @this.Id,
                FullName = @this.FullName,
                SureName = @this.SureName,
                MotherName = @this.MotherName,
                PlaceOfBirth = @this.PlaceOfBirth,
                DateOfBirth = @this.DateOfBirth,
                Nationality = @this.Nationality,
                MaritalStatus = @this.MaritalStatus,
                CurrentJob = @this.CurrentJob,
                DriverImagePath = @this.DriverImagePath,
                Address = @this.Address,
                Locality = @this.Locality,
                NearestLandMark = @this.NearestLandMark,
                IdentityNumber = @this.IdentityNumber,
                LicenseNumber = @this.LicenseNumber,
                LicenseExpireDate = @this.LicenseExpireDate,
                PassportNo = @this.PassportNo,
                PassportExpireDate = @this.PassportExpireDate,
                PlaceOfIssue = @this.PlaceOfIssue,
                RegistrationNo = @this.RegistrationNo,
                NationalNo = @this.NationalNo,
                PhoneNumber = @this.PhoneNumber,
                RelativePhoneNumber = @this.RelativePhoneNumber,
                DriverState = @this.DriverState.ToString(),
            };

        /// <summary>نموذج الواجهة إلى أمر الإنشاء المطابق للكيان الجذري Driver.</summary>
        public static CreateDriverRequest ToCreateRequest(this DriverModel model)
            => new CreateDriverRequest(
                DriverImagePath: model.DriverImagePath,
                FullName: model.FullName,
                SureName: model.SureName,
                MotherName: model.MotherName,
                PlaceOfBirth: model.PlaceOfBirth,
                DateOfBirth: model.DateOfBirth,
                MaritalStatus: model.MaritalStatus,
                CurrentJob: model.CurrentJob,
                Address: model.Address,
                Locality: model.Locality,
                NearestLandMark: model.NearestLandMark,
                IdentityNumber: model.IdentityNumber,
                LicenseNumber: model.LicenseNumber,
                LicenseExpireDate: model.LicenseExpireDate,
                PassportNo: model.PassportNo,
                PassportExpireDate: model.PassportExpireDate,
                PlaceOfIssue: model.PlaceOfIssue,
                RegistrationNo: model.RegistrationNo,
                NationalNo: model.NationalNo,
                PhoneNumber: model.PhoneNumber,
                RelativePhoneNumber: model.RelativePhoneNumber);

        /// <summary>نموذج الواجهة إلى أمر التحديث المطابق للكيان الجذري Driver.</summary>
        public static UpdateDriverRequest ToUpdateRequest(this DriverModel model)
            => new UpdateDriverRequest(
                Id: model.Id,
                DriverImagePath: model.DriverImagePath,
                FullName: model.FullName,
                SureName: model.SureName,
                MotherName: model.MotherName,
                PlaceOfBirth: model.PlaceOfBirth,
                DateOfBirth: model.DateOfBirth,
                MaritalStatus: model.MaritalStatus,
                CurrentJob: model.CurrentJob,
                Address: model.Address,
                Locality: model.Locality,
                NearestLandMark: model.NearestLandMark,
                IdentityNumber: model.IdentityNumber,
                LicenseNumber: model.LicenseNumber,
                LicenseExpireDate: model.LicenseExpireDate,
                PassportNo: model.PassportNo,
                PassportExpireDate: model.PassportExpireDate,
                PlaceOfIssue: model.PlaceOfIssue,
                RegistrationNo: model.RegistrationNo,
                NationalNo: model.NationalNo,
                PhoneNumber: model.PhoneNumber,
                RelativePhoneNumber: model.RelativePhoneNumber);

        /// <summary>التفاصيل الكاملة إلى سطر القائمة (للتبديل بين التمثيلين).</summary>
        public static DriverDto ToListRow(this DriverDetailDto d)
            => new DriverDto(
                Id: d.Id,
                DriverImagePath: d.DriverImagePath,
                FullName: d.FullName,
                SureName: d.SureName,
                MotherName: d.MotherName,
                PlaceOfBirth: d.PlaceOfBirth,
                DateOfBirth: d.DateOfBirth,
                Nationality: d.Nationality,
                MaritalStatus: d.MaritalStatus,
                CurrentJob: d.CurrentJob,
                Address: d.Address,
                Locality: d.Locality,
                NearestLandMark: d.NearestLandMark,
                IdentityNumber: d.IdentityNumber,
                LicenseNumber: d.LicenseNumber,
                LicenseExpireDate: d.LicenseExpireDate,
                PassportNo: d.PassportNo,
                PassportExpireDate: d.PassportExpireDate,
                PlaceOfIssue: d.PlaceOfIssue,
                RegistrationNo: d.RegistrationNo,
                NationalNo: d.NationalNo,
                PhoneNumber: d.PhoneNumber,
                RelativePhoneNumber: d.RelativePhoneNumber,
                FullAddress: $"{d.Address} — {d.Locality}",
                DriverState: d.DriverState.ToString());

        // ===== أوصاف عربية مطابقة لحالات Domain =====

        public static string ToArabicLabel(this DriverState state) => state switch
        {
            DriverState.Pending => "قيد الانتظار",
            DriverState.Active => "نشط",
            DriverState.Inactive => "غير نشط",
            _ => state.ToString(),
        };

        public static string ToArabicLabel(this MaritalStatus status) => status switch
        {
            MaritalStatus.Single => "أعزب",
            MaritalStatus.Married => "متزوج",
            MaritalStatus.Divorced => "مطلق",
            MaritalStatus.Widowed => "أرمل",
            _ => status.ToString(),
        };

        /// <summary>تحويل نص حالة السائق القادم من قائمة getAll-drivers إلى Enum المجال.</summary>
        public static DriverState ToDriverState(this string? value)
            => Enum.TryParse<DriverState>(value, out var state) ? state : DriverState.Pending;
    }
}
