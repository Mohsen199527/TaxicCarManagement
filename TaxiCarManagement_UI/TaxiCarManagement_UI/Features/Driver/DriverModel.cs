// ============================================================================
//  Driver Model — Feature: Driver
//  Mirrors the Domain aggregate root TaxiCarManagement_Api.Domain.Driver
//  (PersonalInfo + AddressInfo + DocumentInfo + ContactInfo + DriverState)
//  Lives inside the Driver feature folder next to Driver.razor / DriverService.cs
// ============================================================================

namespace TaxiCarManagement_UI.Features.Driver;

// ===================== Enums (mirror API Domain) =====================

/// <summary>حالة السائق — يقابل DriverState في طبقة المجال (Domain/Drivers/DriverStatus.cs)</summary>
public enum DriverState
{
    Pending = 1,
    Active = 2,
    Inactive = 3,
}

/// <summary>الحالة الاجتماعية — يقابل MaritalStatus في طبقة المجال (Domain/Drivers/MaritalStatus.cs)</summary>
public enum MaritalStatus
{
    Single,
    Married,
    Divorced,
    Widowed
}

// ===================== Value Objects (mirror API ValueObject) =====================

/// <summary>المعلومات الشخصية — يقابل PersonalInfo</summary>
public class PersonalInfoModel
{
    public string FullName { get; set; } = string.Empty;
    public string SureName { get; set; } = string.Empty;
    public string MotherName { get; set; } = string.Empty;
    public string PlaceOfBirth { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; } = DateTime.Today;
    public string Nationality { get; set; } = string.Empty;
    public MaritalStatus MaritalStatus { get; set; } = MaritalStatus.Single;
    public string CurrentJob { get; set; } = string.Empty;
    public string? DriverImagePath { get; set; }
}

/// <summary>معلومات العنوان — يقابل AddressInfo</summary>
public class AddressInfoModel
{
    public string Address { get; set; } = string.Empty;
    public string Locality { get; set; } = string.Empty;
    public string NearestLandMark { get; set; } = string.Empty;
}

/// <summary>الوثائق الرسمية — يقابل DocumentInfo</summary>
public class DocumentInfoModel
{
    public string IdentityNumber { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public DateTime LicenseExpireDate { get; set; } = DateTime.Today;
    public string PassportNo { get; set; } = string.Empty;
    public DateTime PassportExpireDate { get; set; } = DateTime.Today;
    public string PlaceOfIssue { get; set; } = string.Empty;
    public string RegistrationNo { get; set; } = string.Empty;
    public string NationalNo { get; set; } = string.Empty;
}

/// <summary>معلومات التواصل — يقابل ContactInfo</summary>
public class ContactInfoModel
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string RelativePhoneNumber { get; set; } = string.Empty;
}

// ===================== Aggregate Root (mirror Domain.Driver) =====================

/// <summary>
/// نموذج السائق في الواجهة — يطابق الكيان الجذري Driver في طبقة المجال،
/// ويُرسل إلى نقاط create-driver / update-driver / taxi-cars/{id}/drivers.
/// </summary>
public class DriverModel
{
    public Guid Id { get; set; }

    // PersonalInfo
    public string FullName { get; set; } = string.Empty;
    public string SureName { get; set; } = string.Empty;
    public string MotherName { get; set; } = string.Empty;
    public string PlaceOfBirth { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string CurrentJob { get; set; } = string.Empty;
    public string? DriverImagePath { get; set; }

    // AddressInfo
    public string Address { get; set; } = string.Empty;
    public string Locality { get; set; } = string.Empty;
    public string NearestLandMark { get; set; } = string.Empty;

    // DocumentInfo
    public string IdentityNumber { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public string PassportNo { get; set; } = string.Empty;
    public string PlaceOfIssue { get; set; } = string.Empty;
    public string RegistrationNo { get; set; } = string.Empty;
    public string NationalNo { get; set; } = string.Empty;

    // ContactInfo
    public string PhoneNumber { get; set; } = string.Empty;
    public string RelativePhoneNumber { get; set; } = string.Empty;

    /// <summary>حالة السائق كما تصل من getAll-drivers (نص) — حوّلها عبر ToDriverState().</summary>
    public string DriverState { get; set; } = string.Empty;

    // ---- Shared sub-objects (value objects) ----
    public PersonalInfoModel PersonalInfo { get; set; } = new();
    public AddressInfoModel AddressInfo { get; set; } = new();
    public DocumentInfoModel DocumentInfo { get; set; } = new();
    public ContactInfoModel ContactInfo { get; set; } = new();

    // ---- Convenience accessors mirroring the aggregate's value objects ----
    public DateTime DateOfBirth
    {
        get => PersonalInfo.DateOfBirth;
        set => PersonalInfo.DateOfBirth = value;
    }

    public MaritalStatus MaritalStatus
    {
        get => PersonalInfo.MaritalStatus;
        set => PersonalInfo.MaritalStatus = value;
    }

    public DateTime LicenseExpireDate
    {
        get => DocumentInfo.LicenseExpireDate;
        set => DocumentInfo.LicenseExpireDate = value;
    }

    public DateTime PassportExpireDate
    {
        get => DocumentInfo.PassportExpireDate;
        set => DocumentInfo.PassportExpireDate = value;
    }

    /// <summary>العنوان الكامل كما يُعرض في الواجهة (Address — Locality).</summary>
    public string FullAddress => $"{Address} — {Locality}";
}
