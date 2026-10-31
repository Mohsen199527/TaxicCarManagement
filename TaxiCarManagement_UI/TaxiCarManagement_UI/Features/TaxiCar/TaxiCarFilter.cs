using TaxiCarManagement_UI.Contracts.DTOs;

namespace TaxiCarManagement_UI.Features.TaxiCar;

/// <summary>
/// حالة فلترة صفحة سيارات النقل — منطق خالص (بدون أي اعتماد على MudBlazor)
/// ليسهل اختباره وإعادة استخدامه من المكونات الصغيرة.
/// </summary>
public class TaxiCarFilter
{
    public string Search { get; set; } = string.Empty;
    /// <summary>"all" | "expired" | "expiring" | "ok"</summary>
    public string InspectionState { get; set; } = "all";
    /// <summary>"all" | "expired" | "expiring" | "ok"</summary>
    public string InsuranceState { get; set; } = "all";
    public Guid? OwnerId { get; set; }

    public bool HasActiveFilters =>
        !string.IsNullOrWhiteSpace(Search) ||
        InspectionState != "all" ||
        InsuranceState != "all" ||
        OwnerId is not null;

    public void Reset()
    {
        Search = string.Empty;
        InspectionState = "all";
        InsuranceState = "all";
        OwnerId = null;
    }

    public IReadOnlyList<TaxiCarFullDto> Apply(IEnumerable<TaxiCarFullDto> cars) =>
        cars.Where(Matches).ToList();

    private bool Matches(TaxiCarFullDto car)
    {
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var ok = car.PlateNumber.Contains(Search, StringComparison.OrdinalIgnoreCase)
                  || car.CarName.Contains(Search, StringComparison.OrdinalIgnoreCase)
                  || car.OwnerName.Contains(Search, StringComparison.OrdinalIgnoreCase)
                  || car.ReferenceNumber.Contains(Search, StringComparison.OrdinalIgnoreCase)
                  || car.VIN.Contains(Search, StringComparison.OrdinalIgnoreCase);

            if (!ok) return false;
        }

        if (OwnerId is { } owner && car.OwnerId != owner) return false;

        return MatchesState(car.IsTechnicalInspectionExpired,
                            car.IsTechnicalInspectionExpiringSoon, InspectionState)
            && MatchesState(car.IsInsuranceExpired,
                            car.IsInsuranceExpiringSoon, InsuranceState);
    }

    private static bool MatchesState(bool expired, bool expiringSoon, string state) => state switch
    {
        "expired" => expired,
        "expiring" => !expired && expiringSoon,
        "ok" => !expired && !expiringSoon,
        _ => true
    };
}
