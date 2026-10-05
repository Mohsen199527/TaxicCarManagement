using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Contracts.DTOs;
using TaxiCarManagement_UI.Contracts.Models;

namespace TaxiCarManagement_UI.Services
{
    public interface ITaxiLicenseServices
    {
        Task<Result<TaxiLicenseResponse>> GetAllTaxiLicensesAsync(Guid driverId, string keyword, int pageNo = 1, int rowsPerPage = 1);
        Task<Result<bool>> CancelTaxiLicenseAsync(Guid taxiLicenseId);
        Task<Result<bool>> CreateTaxiLicenseAsync(CreateTaxiLicenseModel model);
        Task<Result<bool>> HandOverTaxiLicenseAsync(Guid taxiLicenseId);
    }
    public class TaxiLicenseServices(IHttpClientFactory httpClientFactory)
        : ITaxiLicenseServices
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient("TaxiCarManagementApi");

        public async Task<Result<bool>> CancelTaxiLicenseAsync(Guid taxiLicenseId)
        {
            try
            {
                var res = await _httpClient.PutAsync($"/taxic-license/{taxiLicenseId}/cancel", null);
                var result = await res.Content.ReadFromJsonAsync<Result<bool>>();
                return result ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public async Task<Result<bool>> CreateTaxiLicenseAsync(CreateTaxiLicenseModel model)
        {
            try
            {
                var res = await _httpClient.PostAsJsonAsync("/taxi-license", model);
                var result = await res.Content.ReadFromJsonAsync<Result<bool>>();
                return result ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public async Task<Result<TaxiLicenseResponse>> GetAllTaxiLicensesAsync(Guid driverId, string keyword, int pageNo = 1, int rowsPerPage = 1)
        {
            try
            {
                var res = await _httpClient.GetFromJsonAsync<Result<TaxiLicenseResponse>>($"/taxi-licenses?driverId={driverId}&keyword={keyword}&pageNo={pageNo}&rowsPerPage={rowsPerPage}");
                return res ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<TaxiLicenseResponse>.FailureResult(ex.Message);
            }
        }

        public async Task<Result<bool>> HandOverTaxiLicenseAsync(Guid taxiLicenseId)
        {
            try
            {
                var res = await _httpClient.PutAsync($"/taxic-license/{taxiLicenseId}/hand-over", null);
                var result = await res.Content.ReadFromJsonAsync<Result<bool>>();
                return result ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }
    }
}
