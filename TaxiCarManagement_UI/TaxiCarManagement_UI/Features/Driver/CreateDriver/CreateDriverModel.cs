using System.ComponentModel.DataAnnotations;
using TaxiCarManagement_UI.Common.Validations;

public class CreateDriverModel
{
    // Personal Information

    [Required(ErrorMessage = "حقل صورة سائق مطلوب")]
    public byte[] DriverImage { get; set; } = [];

    [Required(ErrorMessage = "حقل الاسم مطلوب")]
    [StringLength(250, ErrorMessage = "الاسم يجب ألا يتجاوز 250 حرف")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "حقل اللقب مطلوب")]
    [StringLength(250, ErrorMessage = "اللقب يجب ألا يتجاوز 250 حرف")]
    public string SureName { get; set; } = string.Empty;

    [Required(ErrorMessage = "حقل اسم الوالدة مطلوب")]
    public string MotherName { get; set; } = string.Empty;

    [Required(ErrorMessage = "حقل مكان الولادة مطلوب")]
    public string POB { get; set; } = string.Empty;

    [Required(ErrorMessage = "تاريخ الميلاد مطلوب")]
    [MinimumAgeValidation(ErrorMessage = "لا يقل عمر السائق عن 18")]
    [ValidDateValidation(ErrorMessage = "حقل تاريخ غير صحيح")]
    public DateTime? DOB { get; set; } = DateTime.Now.AddYears(-18);

    [Required(ErrorMessage = "حقل الجنسية مطلوب")]
    public string Nationality { get; set; } = string.Empty;

    public MaritalStatus MaritalStatus { get; set; } = MaritalStatus.Single;

    [Required(ErrorMessage = "حقل الوظيفة الحالية مطلوب")]
    public string CurrentJob { get; set; } = string.Empty;


    // Address Information

    [Required(ErrorMessage = "حقل العنوان مطلوب")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "حقل المنطقة مطلوب")]
    public string Locality { get; set; } = string.Empty;

    [Required(ErrorMessage = "حقل أقرب نقطة دالة مطلوب")]
    public string NearestLandMark { get; set; } = string.Empty;


    // Official Documents

    [Required(ErrorMessage = "رقم الهوية مطلوب")]
    public string IdentityNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم رخصة القيادة مطلوب")]
    public string LicenseNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "تاريخ انتهاء الرخصة مطلوب")]
    [ValidDateValidation(ErrorMessage = "حقل تاريخ غير صحيح")]
    public DateTime? LicenseExpireDate { get; set; }

    [Required(ErrorMessage = "رقم جواز السفر مطلوب")]
    public string PassportNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "تاريخ انتهاء جواز السفر مطلوب")]
    [ValidDateValidation(ErrorMessage = "حقل تاريخ غير صحيح")]
    public DateTime? PassportExpireDate { get; set; }

    [Required(ErrorMessage = "مكان الإصدار مطلوب")]
    public string PlaceOfIssue { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم التسجيل مطلوب")]
    public string RegistrationNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "الرقم الوطني مطلوب")]
    public string NationalNo { get; set; } = string.Empty;

    public decimal OpeningBalance { get; set; }


    // Contact Information

    [Required(ErrorMessage = "رقم الهاتف مطلوب")]
    [RegularExpression(@"^[0-9+\- ]{7,15}$",
        ErrorMessage = "رقم الهاتف غير صالح")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم هاتف أحد الأقارب مطلوب")]
    [RegularExpression(@"^[0-9+\- ]{7,15}$",
        ErrorMessage = "رقم هاتف أحد الأقارب غير صالح")]
    public string RelativePhoneNumber { get; set; } = string.Empty;
}

public static class CreateDriverModelExt
{
    public static CreateDriverRequest ToRequest(this CreateDriverModel model)
        => new CreateDriverRequest(
            model.FullName,
            model.SureName,
            model.MotherName,
            model.POB,
            DateOnly.FromDateTime(model.DOB.HasValue ? model.DOB.Value : DateTime.MinValue),
            model.Nationality,
            model.MaritalStatus,
            model.CurrentJob,
            model.Address,
            model.Locality,
            model.NearestLandMark,
            model.IdentityNumber,
            model.LicenseNumber,
            DateOnly.FromDateTime(model.LicenseExpireDate.HasValue ? model.LicenseExpireDate.Value : DateTime.MinValue),
            model.PassportNo,
           DateOnly.FromDateTime(model.PassportExpireDate.HasValue ? model.PassportExpireDate.Value : DateTime.MinValue),
            model.PlaceOfIssue,
            model.RegistrationNo,
            model.NationalNo,
            model.PhoneNumber,
            model.RelativePhoneNumber,
            model.OpeningBalance,
            model.DriverImage);
}