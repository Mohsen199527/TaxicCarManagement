using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Contracts.DTOs;
using TaxiCarManagement_UI.Contracts.Models;
using TaxiCarManagement_UI.Features.Driver;

namespace TaxiCarManagement_UI.Services;
    public interface ITaxiCarServices
    {
        Task<Result<IReadOnlyList<DriverAssignedTaxiCarDto>>> GetDriverTaxiCarsAsync(Guid driverId);
        Task<Result<IReadOnlyList<TaxiCarDriverDto>>> GetTaxiCarDriversAsync(Guid taxiCarId);
        Task<Result<bool>> AssignTaxiCarAsync(AssignTaxiCarModel model);
        Task<Result<bool>> TransferTaxiCarOwnerAsync(TransferTaxiCarOwnerModel model);
    }
    public class TaxiCarServices(IHttpClientFactory httpClientFactory)
        : ITaxiCarServices
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient("TaxiCarManagementApi");

        public async Task<Result<IReadOnlyList<DriverAssignedTaxiCarDto>>> GetDriverTaxiCarsAsync(Guid driverId)
        {
            try
            {
                var result = await _httpClient
                    .GetFromJsonAsync<Result<IReadOnlyList<DriverAssignedTaxiCarDto>>>
                    ($"/driver/{driverId}/assigned-taxicars");

                return result ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<IReadOnlyList<DriverAssignedTaxiCarDto>>.FailureResult(ex.Message);
            }
        }

        public async Task<Result<IReadOnlyList<TaxiCarDriverDto>>> GetTaxiCarDriversAsync(Guid taxiCarId)
        {
            try
            {
                var result = await _httpClient
                    .GetFromJsonAsync<Result<IReadOnlyList<TaxiCarDriverDto>>>
                    ($"/get-taxicar-drivers?taxiCarId={taxiCarId}");

                return result ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<IReadOnlyList<TaxiCarDriverDto>>.FailureResult(ex.Message);
            }
        }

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

        public async Task<Result<bool>> TransferTaxiCarOwnerAsync(TransferTaxiCarOwnerModel model)
        {
            try
            {
                var res = await _httpClient.PutAsJsonAsync("/taxi-car-owner-transfer", model);
                var result = await res.Content.ReadFromJsonAsync<Result<bool>>();
                return result ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }
    }
