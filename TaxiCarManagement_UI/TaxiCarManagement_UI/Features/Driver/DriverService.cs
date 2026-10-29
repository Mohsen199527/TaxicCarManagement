using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Contracts.DTOs;
using TaxiCarManagement_UI.Contracts.Models;
using TaxiCarManagement_UI.Extensions;
using TaxiCarManagement_UI.Features.Driver;
namespace TaxiCarManagement_UI.Services;

/// <summary>
/// خدمة السائقين — تغطي كل نقاط نهاية ميزة Drivers في الـ API:
/// create-driver / update-driver / delete-driver / approve-driver / reject-driver /
/// get-all-drivers / get-driver-by-id / drivers/{id}/balance / assign-taxi-car
/// </summary>
public interface IDriverService
{
    Task<Result<bool>> CreateDriverAsync(DriverModel driver);
    Task<Result<bool>> UpdateDriverAsync(DriverModel driver);
    Task<Result<bool>> DeleteDriverAsync(Guid driverId);
    Task<Result<bool>> ApproveDriverAsync(Guid driverId);
    Task<Result<bool>> RejectDriverAsync(Guid driverId);
    Task<Result<GetAllDriversResponse>> GetAllDrivers(string keyword, int pageNo = 1, int rowsPerPage = 10);
    Task<Result<IReadOnlyList<DriverLookupDto>>> GetLookupDriversAsync(string? search);
    Task<Result<DriverDetailDto>> GetDriverByIdAsync(Guid driverId);
    Task<Result<DriverBalanceDto>> GetDriverBalanceAsync(Guid driverId);
    Task<Result<bool>> AssignTaxiCarAsync(AssignTaxiCarModel model);
}

public class DriverService(IHttpClientFactory httpClientFactory)
    : IDriverService
{
    private readonly HttpClient _httpClient = httpClientFactory.CreateClient("TaxiCarManagementApi");

    public async Task<Result<bool>> CreateDriverAsync(DriverModel driver)
    {
        try
        {
            var res = await _httpClient.PostAsJsonAsync("/create-driver", driver.ToCreateRequest());
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    public async Task<Result<bool>> UpdateDriverAsync(DriverModel driver)
    {
        try
        {
            var res = await _httpClient.PutAsJsonAsync("/update-driver", driver.ToUpdateRequest());
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    /// <summary>حذف السائق — يقابل DELETE /delete-driver/{id}</summary>
    public async Task<Result<bool>> DeleteDriverAsync(Guid driverId)
    {
        try
        {
            var res = await _httpClient.DeleteAsync($"/delete-driver/{driverId}");
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    /// <summary>الموافقة على السائق (Pending → Active) — يقابل PUT /approve-driver/{id}</summary>
    public async Task<Result<bool>> ApproveDriverAsync(Guid driverId)
    {
        try
        {
            var res = await _httpClient.PutAsync($"/approve-driver/{driverId}", content: null);
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    /// <summary>رفض السائق (Pending → Inactive) — يقابل PUT /reject-driver/{id}</summary>
    public async Task<Result<bool>> RejectDriverAsync(Guid driverId)
    {
        try
        {
            var res = await _httpClient.PutAsync($"/reject-driver/{driverId}", content: null);
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    public async Task<Result<GetAllDriversResponse>> GetAllDrivers(string keyword, int pageNo = 1, int rowsPerPage = 10)
    {
        try
        {
            var res = await _httpClient.GetFromJsonAsync<Result<GetAllDriversResponse>>
                ($"/get-all-drivers?keyword={Uri.EscapeDataString(keyword)}&pageno={pageNo}&rowsperpage={rowsPerPage}");

            return res ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<GetAllDriversResponse>.FailureResult(ex.Message);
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

    public async Task<Result<DriverDetailDto>> GetDriverByIdAsync(Guid driverId)
    {
        try
        {
            var res = await _httpClient.GetFromJsonAsync<Result<DriverDetailDto>>(
                $"/get-driver-by-id?id={driverId}");

            return res ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<DriverDetailDto>.FailureResult(ex.Message);
        }
    }

    public async Task<Result<DriverBalanceDto>> GetDriverBalanceAsync(Guid driverId)
    {
        try
        {
            var res = await _httpClient.GetFromJsonAsync<Result<DriverBalanceDto>>($"/drivers/{driverId}/balance");
            return res ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<DriverBalanceDto>.FailureResult(ex.Message);
        }
    }

    /// <summary>إسناد سيارة أجرة للسائق — يقابل POST /assign-taxi-car</summary>
    public async Task<Result<bool>> AssignTaxiCarAsync(AssignTaxiCarModel model)
    {
        try
        {
            var res = await _httpClient.PostAsJsonAsync("/assign-taxi-car", model);
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }
}
