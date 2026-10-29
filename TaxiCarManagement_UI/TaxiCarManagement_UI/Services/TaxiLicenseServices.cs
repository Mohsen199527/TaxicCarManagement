using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Contracts.DTOs;
using TaxiCarManagement_UI.Contracts.Models;

namespace TaxiCarManagement_UI.Services
{
    public interface ITaxiLicenseServices
    {
        /// <summary>GET /taxi-licenses — كل التصاريح من الأحدث إلى الأقدم مع بحث وفلترة بالحالة</summary>
        Task<Result<TaxiLicenseResponse>> GetAllTaxiLicensesAsync(
            string? search,
            LicenseState? licenseState,
            int pageNo = 1,
            int rowsPerPage = 30);

        /// <summary>GET /driver/{driverId}/assigned-taxicars — سيارات السائق (المملوكة + المشتركة)</summary>
        Task<Result<IReadOnlyList<DriverAssignedTaxiCarDto>>> GetDriverAssignedTaxiCarsAsync(Guid driverId);

        /// <summary>POST /taxi-license — إصدار تصريح جديد</summary>
        Task<Result<bool>> CreateTaxiLicenseAsync(CreateTaxiLicenseModel model);

        /// <summary>PUT /taxi-license/{id}/cancel — إلغاء تصريح</summary>
        Task<Result<bool>> CancelTaxiLicenseAsync(Guid taxiLicenseId);

        /// <summary>PUT /taxi-license/{id}/hand-over — تسليم السيارة</summary>
        Task<Result<bool>> HandOverTaxiLicenseAsync(Guid taxiLicenseId);
    }

    public class TaxiLicenseServices(IHttpClientFactory httpClientFactory)
        : ITaxiLicenseServices
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient("TaxiCarManagementApi");

        public async Task<Result<TaxiLicenseResponse>> GetAllTaxiLicensesAsync(
            string? search,
            LicenseState? licenseState,
            int pageNo = 1,
            int rowsPerPage = 30)
        {
            try
            {
                var url = $"/taxi-licenses?pageNo={pageNo}&rowsPerPage={rowsPerPage}";

                if (!string.IsNullOrWhiteSpace(search))
                    url += $"&search={Uri.EscapeDataString(search)}";

                if (licenseState is not null)
                    url += $"&licenseState={(int)licenseState}";

                var res = await _httpClient.GetFromJsonAsync<Result<TaxiLicenseResponse>>(url);
                return res ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<TaxiLicenseResponse>.FailureResult(ex.Message);
            }
        }

        public async Task<Result<IReadOnlyList<DriverAssignedTaxiCarDto>>> GetDriverAssignedTaxiCarsAsync(Guid driverId)
        {
            try
            {
                var res = await _httpClient.GetFromJsonAsync<Result<IReadOnlyList<DriverAssignedTaxiCarDto>>>(
                    $"/driver/{driverId}/assigned-taxicars");
                return res ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<IReadOnlyList<DriverAssignedTaxiCarDto>>.FailureResult(ex.Message);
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

        public async Task<Result<bool>> CancelTaxiLicenseAsync(Guid taxiLicenseId)
        {
            try
            {
                var res = await _httpClient.PutAsync($"/taxi-license/{taxiLicenseId}/cancel", null);
                var result = await res.Content.ReadFromJsonAsync<Result<bool>>();
                return result ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public async Task<Result<bool>> HandOverTaxiLicenseAsync(Guid taxiLicenseId)
        {
            try
            {
                var res = await _httpClient.PutAsync($"/taxi-license/{taxiLicenseId}/hand-over", null);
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
