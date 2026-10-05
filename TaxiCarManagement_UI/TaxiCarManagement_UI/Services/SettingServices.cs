using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Contracts.DTOs;
using TaxiCarManagement_UI.Contracts.Models;

namespace TaxiCarManagement_UI.Services;

public interface ISettingServices
{
    Task<Result<SettingDto>> GetSettingAsync();
    Task<Result<bool>> UpdateSettingAsync(UpdateSettingModel setting);
    Task<Result<bool>> CreateSettingAsync(CreateSettingModel setting);
}
public class SettingServices(IHttpClientFactory httpClientFactory)
    : ISettingServices
{
    private readonly HttpClient _httpClient = httpClientFactory.CreateClient("TaxiCarManagementApi");

    public async Task<Result<SettingDto>> GetSettingAsync()
    {
        try
        {
            var res = await _httpClient.GetFromJsonAsync<Result<SettingDto>>("/settings");

            return res ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<SettingDto>.FailureResult(ex.Message);
        }
    }

    public async Task<Result<bool>> UpdateSettingAsync(UpdateSettingModel setting)
    {
        try
        {
            var res = await _httpClient.PutAsJsonAsync("/settings", setting);
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }

    public async Task<Result<bool>> CreateSettingAsync(CreateSettingModel setting)
    {
        try
        {
            var res = await _httpClient.PostAsJsonAsync("/settings", setting);
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }
}