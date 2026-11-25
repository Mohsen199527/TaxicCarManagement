using Microsoft.AspNetCore.WebUtilities;
using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Contracts.DTOs;
using TaxiCarManagement_UI.Contracts.Models;
namespace TaxiCarManagement_UI.Services;

/// <summary>
/// خدمة السائقين — تغطي كل نقاط نهاية ميزة Drivers في الـ API:
/// create-driver / update-driver / delete-driver / approve-driver / reject-driver /
/// get-all-drivers / get-driver-by-id / drivers/{id}/balance / assign-taxi-car
/// </summary>
public interface IDriverService
{
    Task<Result<bool>> CreateDriverAsync(CreateDriverRequest request);
    Task<Result<bool>> UpdateDriverAsync(UpdateDriverRequest request);
    Task<Result<bool>> DeleteDriverAsync(Guid id);
    Task<Result<bool>> ApproveDriverAsync(Guid id);
    Task<Result<bool>> RejectDriverAsync(Guid id);
    Task<Result<bool>> ActivateAsync(Guid id);
    Task<Result<bool>> DeactivateAsync(Guid id);
    Task<Result<GetAllDriversResponse>> GetAllDrivers(DriverFilter? filter = default, int pageNo = 1, int rowsPerPage = 10);
    Task<Result<IReadOnlyList<DriverLookupDto>>> GetLookupDriversAsync(string? search);
    Task<Result<DriverByIdResponse>> GetDriverByIdAsync(Guid id);
    Task<Result<AdjustmentBalanceResponse>> GetDriverBalanceAsync(Guid id);
    Task<Result<bool>> AssignTaxiCarAsync(AssignNewTaxiCarRequest request);
    Task<Result<bool>> AdjustmentBalanceAsync(Guid id, AdjustmentBalanceRequest request);
    Task<Result<KPIsResponse>> GetDriverKPIs();
}

public class DriverService(IHttpClientFactory httpClientFactory)
    : IDriverService
{
    private readonly HttpClient _httpClient = httpClientFactory.CreateClient("TaxiCarManagementApi");

    public async Task<Result<bool>> CreateDriverAsync(CreateDriverRequest request)
    {
        try
        {
            var res = await _httpClient.PostAsJsonAsync("/create-driver", request);
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    public async Task<Result<bool>> UpdateDriverAsync(UpdateDriverRequest request)
    {
        try
        {
            var res = await _httpClient.PutAsJsonAsync("/update-driver", request);
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    /// <summary>حذف السائق — يقابل DELETE /delete-driver/{id}</summary>
    public async Task<Result<bool>> DeleteDriverAsync(Guid id)
    {
        try
        {
            var res = await _httpClient.DeleteAsync($"/delete-driver/{id}");
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    /// <summary>الموافقة على السائق (Pending → Active) — يقابل PUT /approve-driver/{id}</summary>
    public async Task<Result<bool>> ApproveDriverAsync(Guid id)
    {
        try
        {
            var res = await _httpClient.PutAsync($"/approve-driver/{id}", content: null);
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    /// <summary>رفض السائق (Pending → Inactive) — يقابل PUT /reject-driver/{id}</summary>
    public async Task<Result<bool>> RejectDriverAsync(Guid id)
    {
        try
        {
            var res = await _httpClient.PutAsync($"/reject-driver/{id}", content: null);
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    public async Task<Result<bool>> ActivateAsync(Guid id)
    {
        try
        {
            var res = await _httpClient.PatchAsync($"/activate/{id}", content: null);
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    public async Task<Result<bool>> DeactivateAsync(Guid id)
    {
        try
        {
            var res = await _httpClient.PatchAsync($"/deactivate/{id}", content: null);
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    public async Task<Result<GetAllDriversResponse>> GetAllDrivers(
        DriverFilter? filter = default,
        int pageNo = 1,
        int rowsPerPage = 10)
    {
        try
        {
            var query = new Dictionary<string, string?>
            {
                ["keyword"] = filter?.Keyword,
                ["licenseOption"] = filter?.LicenseExpireOption?.ToString(),
                ["driverState"] = filter?.DriverState?.ToString(),
                ["pageNo"] = pageNo.ToString(),
                ["rowsPerPage"] = rowsPerPage.ToString()
            };

            var url = QueryHelpers.AddQueryString(
                "/get-all-drivers",
                query);

            var response = await _httpClient
                .GetFromJsonAsync<Result<GetAllDriversResponse>>(url);

            return response ??
                throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<GetAllDriversResponse>
                .FailureResult(ex.Message);
        }
    }

    public async Task<Result<IReadOnlyList<DriverLookupDto>>> GetLookupDriversAsync(string? search)
    {
        try
        {
            var res = await _httpClient.GetFromJsonAsync<Result<IReadOnlyList<DriverLookupDto>>>(
                $"/get-lookup-drivers?search={Uri.EscapeDataString(search ?? string.Empty)}");

            return res ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<DriverLookupDto>>.FailureResult(ex.Message);
        }
    }

    public async Task<Result<DriverByIdResponse>> GetDriverByIdAsync(Guid id)
    {
        try
        {
            var res = await _httpClient.GetFromJsonAsync<Result<DriverByIdResponse>>(
                $"/get-driver-by-id?id={id}");

            return res ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<DriverByIdResponse>.FailureResult(ex.Message);
        }
    }

    public async Task<Result<AdjustmentBalanceResponse>> GetDriverBalanceAsync(Guid id)
    {
        try
        {
            var res = await _httpClient.GetFromJsonAsync<Result<AdjustmentBalanceResponse>>($"/drivers/{id}/balance");
            return res ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<AdjustmentBalanceResponse>.FailureResult(ex.Message);
        }
    }

    /// <summary>إسناد سيارة أجرة للسائق — يقابل POST /assign-taxi-car</summary>
    public async Task<Result<bool>> AssignTaxiCarAsync(AssignNewTaxiCarRequest request)
    {
        try
        {
            var res = await _httpClient.PostAsJsonAsync("/assign-taxi-car", request);
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    public async Task<Result<bool>> AdjustmentBalanceAsync(Guid id, AdjustmentBalanceRequest request)
    {
        try
        {
            var res = await _httpClient.PatchAsJsonAsync($"/drivers/{id}/balance-adjustments", request);
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    public async Task<Result<KPIsResponse>> GetDriverKPIs()
    {
        try
        {
            var res = await _httpClient.GetFromJsonAsync<Result<KPIsResponse>>(
                $"/driver-kpis");

            return res ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<KPIsResponse>.FailureResult(ex.Message);
        }
    }
}
