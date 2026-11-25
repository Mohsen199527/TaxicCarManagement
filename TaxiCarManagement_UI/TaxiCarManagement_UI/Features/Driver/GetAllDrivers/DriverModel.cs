
namespace TaxiCarManagement_UI.Features.Driver.GetAllDrivers;

public class DriverModel
{
    public Guid Id { get; set; }

    // ---- PersonalInfo ----
    public string? Avatar { get; set; }
    public string? DriverImagePath { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string SureName { get; set; } = string.Empty;
    public string MotherName { get; set; } = string.Empty;
    public string POB { get; set; } = string.Empty;
    public DateOnly DOB { get; set; }
    public string Nationality { get; set; } = string.Empty;
    public string CurrentJob { get; set; } = string.Empty;

    // ---- AddressInfo ----
    public string FullAddress { get; set; } = string.Empty;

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
    public DriverState DriverState { get; set; }
    public bool IsApproved { get; set; }
    public Guid? ReviewBy { get; set; }
    public DateTime? ReviewAt { get; set; }

    // ---- Financial ----
    public decimal OpeningBalance { get; set; }
    public decimal Balance { get; set; }

    // ---- Audit ----
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }

    // ---- TaxiCars ----
    public List<TaxiCarModel> TaxiCars { get; set; } = [];

    // ---- Display properties ----
    public string DisplayName =>
        $"{FullName} {SureName}".Trim();
}

public class TaxiCarModel
{
    public string PlateNumber { get; set; } = string.Empty;
    public string Car { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public DateOnly TechnicalInspectionExpireDate { get; set; }
    public DateOnly InsuranceExpireDate { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string VIN { get; set; } = string.Empty;
    public string EngineCapacity { get; set; } = string.Empty;
    public bool IsOwner { get; set; }
}

public static class DriverModelExtensions
{
    public static async Task<DriverModel> LoadAvatarImage(this DriverModel model)
    {
        if (!string.IsNullOrWhiteSpace(model.DriverImagePath))
        {
            var bytes = await File.ReadAllBytesAsync(model.DriverImagePath);

            model.Avatar= $"data:image/jpeg;base64,{Convert.ToBase64String(bytes)}";
        }

        return model;
    }
}


