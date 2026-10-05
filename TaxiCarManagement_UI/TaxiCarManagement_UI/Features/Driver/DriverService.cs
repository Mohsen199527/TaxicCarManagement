using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Contracts.DTOs;
using TaxiCarManagement_UI.Contracts.Models;
namespace TaxiCarManagement_UI.Services;

public interface IDriverService
{
    Task<Result<bool>> CreateDriverAsync(DriverModel driver);
    Task<Result<bool>> UpdateDriverAsync(DriverModel driver);
    Task<Result<GetAllDriversResponse>> GetAllDrivers(string keyword, int pageNo = 1, int rowsPerPage = 10);
    Task<Result<DriverBalanceDto>> GetDriverBalanceAsync(Guid driverId);
    Task<Result<IReadOnlyList<DriverLookupDto>>> GetLookupDriversAsync(string search);

}
public class DriverService(IHttpClientFactory httpClientFactory)
    : IDriverService
{
    private readonly HttpClient _httpClient = httpClientFactory.CreateClient("TaxiCarManagementApi");

    public async Task<Result<bool>> CreateDriverAsync(DriverModel driver)
    {
        try
        {
            var res = await _httpClient.PostAsJsonAsync("/create-driver", driver);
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
            var res = await _httpClient.PutAsJsonAsync("/update-driver", driver);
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
                ($"/get-all-drivers?keyword={keyword}&pageno={pageNo}&rowsperpage={rowsPerPage}");

            return res ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<GetAllDriversResponse>.FailureResult(ex.Message);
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

    public async Task<Result<IReadOnlyList<DriverLookupDto>>> GetLookupDriversAsync(string search)
    {
        try
        {
            var res = await _httpClient
                .GetFromJsonAsync<Result<IReadOnlyList<DriverLookupDto>>>($"/get-lookup-drivers?search={search}");

            return res ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<DriverLookupDto>>.FailureResult(ex.Message);
        }
    }
}
