using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Contracts.DTOs;
using TaxiCarManagement_UI.Contracts.Models;
using TaxiCarManagement_UI.Features.Driver;

namespace TaxiCarManagement_UI.Services;
    public interface ITaxiCarServices
    {
        Task<Result<IReadOnlyList<TaxiCarFullDto>>> GetAllTaxiCarsAsync();
        Task<Result<TaxiCarArchiveDto>> GetTaxiCarArchiveAsync(Guid taxiCarId);
        Task<Result<bool>> RenewTechnicalInspectionAsync(RenewTaxiCarDocumentModel model);
        Task<Result<bool>> RenewInsuranceAsync(RenewTaxiCarDocumentModel model);
        Task<Result<IReadOnlyList<DriverAssignedTaxiCarDto>>> GetDriverTaxiCarsAsync(Guid driverId);
        Task<Result<IReadOnlyList<TaxiCarDriverDto>>> GetTaxiCarDriversAsync(Guid taxiCarId);
        Task<Result<bool>> AssignTaxiCarAsync(AssignNewTaxiCarModel model);
        Task<Result<bool>> TransferTaxiCarOwnerAsync(TransferTaxiCarOwnerModel model);
    }
    public class TaxiCarServices(IHttpClientFactory httpClientFactory)
        : ITaxiCarServices
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient("TaxiCarManagementApi");

        public async Task<Result<IReadOnlyList<TaxiCarFullDto>>> GetAllTaxiCarsAsync()
        {
            try
            {
                var result = await _httpClient
                    .GetFromJsonAsync<Result<IReadOnlyList<TaxiCarFullDto>>>("/get-all-taxicars");

                return result ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<IReadOnlyList<TaxiCarFullDto>>.FailureResult(ex.Message);
            }
        }

        public async Task<Result<TaxiCarArchiveDto>> GetTaxiCarArchiveAsync(Guid taxiCarId)
        {
            try
            {
                var result = await _httpClient
                    .GetFromJsonAsync<Result<TaxiCarArchiveDto>>($"/taxicar-archive?taxiCarId={taxiCarId}");

                return result ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<TaxiCarArchiveDto>.FailureResult(ex.Message);
            }
        }

        public async Task<Result<bool>> RenewTechnicalInspectionAsync(RenewTaxiCarDocumentModel model)
            => await PostRenewAsync("/renew-taxicar-technical-inspection", model);

        public async Task<Result<bool>> RenewInsuranceAsync(RenewTaxiCarDocumentModel model)
            => await PostRenewAsync("/renew-taxicar-insurance", model);

        private async Task<Result<bool>> PostRenewAsync(string endpoint, RenewTaxiCarDocumentModel model)
        {
            try
            {
                var res = await _httpClient.PostAsJsonAsync(endpoint, model);
                var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

                return result ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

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

        public async Task<Result<bool>> AssignTaxiCarAsync(AssignNewTaxiCarModel model)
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
