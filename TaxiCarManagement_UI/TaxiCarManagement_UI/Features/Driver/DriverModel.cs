// ============================================================================
//  Driver Model — Feature: Driver
//  Mirrors the Domain aggregate root TaxiCarManagement_Api.Domain.Driver
//  (PersonalInfo + AddressInfo + DocumentInfo + ContactInfo + DriverState)
//  Lives inside the Driver feature folder next to Driver.razor / DriverService.cs
// ============================================================================

using TaxiCarManagement_UI.Extensions;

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

// ===================== Aggregate Root (mirror Domain.Driver) =====================

/// <summary>
/// نموذج الواجهة للسائق — يطابق الكيان الجذري Driver في طبقة المجال،
/// ويُستخدم في نماذج الإنشاء/التحديث وعرض القائمة والتفاصيل.
/// </summary>
public class DriverModel
{
    public Guid Id { get; set; }

    // ---- PersonalInfo ----
    public string FullName { get; set; } = string.Empty;
    public string SureName { get; set; } = string.Empty;
    public string MotherName { get; set; } = string.Empty;
    public string PlaceOfBirth { get; set; } = string.Empty;      // POB في الـ API
    public DateOnly DateOfBirth { get; set; }                     // DOB في الـ API
    public string Nationality { get; set; } = string.Empty;
    public MaritalStatus MaritalStatus { get; set; } = MaritalStatus.Single;
    public string CurrentJob { get; set; } = string.Empty;
    public string? DriverImagePath { get; set; }

    // ---- AddressInfo ----
    public string Address { get; set; } = string.Empty;
    public string Locality { get; set; } = string.Empty;
    public string NearestLandMark { get; set; } = string.Empty;

    // ---- DocumentInfo ----
    public string IdentityNumber { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public DateOnly LicenseExpireDate { get; set; }
    public string PassportNo { get; set; } = string.Empty;
    public DateOnly PassportExpireDate { get; set; }
    public string PlaceOfIssue { get; set; } = string.Empty;
    public string RegistrationNo { get; set; } = string.Empty;
    public string NationalNo { get; set; } = string.Empty;

    // ---- ContactInfo ----
    public string PhoneNumber { get; set; } = string.Empty;
    public string RelativePhoneNumber { get; set; } = string.Empty;

    // ---- State ----
    /// <summary>حالة السائق القادمة من الـ API (نص) — حوّلها عبر ToDriverState().</summary>
    public string DriverState { get; set; } = string.Empty;

    /// <summary>سيارات الأجرة المسندة للسائق (Driver.TaxiCarIds في المجال).</summary>
    public IReadOnlyList<Guid> TaxiCarIds { get; set; } = [];

    /// <summary>العنوان الكامل كما يُعرض في الواجهة (Address — Locality).</summary>
    public string FullAddress => $"{Address} — {Locality}".TrimStart(' ', '—');

    /// <summary>الاسم الكامل الثلاثي.</summary>
    public string DisplayName => $"{FullName} {SureName} {MotherName}".Trim();

    public DriverState State => DriverState.ToDriverState();
}
