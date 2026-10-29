using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Contracts.DTOs;
using TaxiCarManagement_UI.Contracts.Models;
using TaxiCarManagement_UI.Features.Driver;

namespace TaxiCarManagement_UI.Services;
    public interface ITaxiCarServices
    {
        Task<Result<IReadOnlyList<AssignedTaxiCarDto>>> GetDriverTaxiCarsAsync(Guid driverId);
        Task<Result<IReadOnlyList<DriverLookupDto>>> GetTaxiCarDriver(Guid taxicarId, string keyword, bool isAssigned);
        Task<Result<bool>> AssignTaxiCarAsync(AssignTaxiCarModel model);
        Task<Result<bool>> AssignNewDriverAsync(Guid taxicarId, DriverModel model);
        Task<Result<bool>> AssignDriverAsync(Guid taxicarId, Guid driverId);
    }
    public class TaxiCarServices(IHttpClientFactory httpClientFactory)
        : ITaxiCarServices
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient("TaxiCarManagementApi");

        public async Task<Result<IReadOnlyList<AssignedTaxiCarDto>>> GetDriverTaxiCarsAsync(Guid driverId)
        {
            try
            {
                var result = await _httpClient
                    .GetFromJsonAsync<Result<IReadOnlyList<AssignedTaxiCarDto>>>
                    ($"/get-driver-taxicars?driverId={driverId}");

                return result ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<IReadOnlyList<AssignedTaxiCarDto>>.FailureResult(ex.Message);
            }
        }

        public async Task<Result<IReadOnlyList<DriverLookupDto>>> GetTaxiCarDriver(Guid taxicarId, string keyword, bool isAssigned)
        {
            try
            {
                var result = await _httpClient
                    .GetFromJsonAsync<Result<IReadOnlyList<DriverLookupDto>>>
                    ($"/get-taxicar-drivers?taxicarid={taxicarId}&keyword={keyword}&isassigned={isAssigned}");

                return result ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<IReadOnlyList<DriverLookupDto>>.FailureResult(ex.Message);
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

        public async Task<Result<bool>> AssignNewDriverAsync(Guid taxicarId, DriverModel model)
        {
            try
            {
                var res = await _httpClient.PostAsJsonAsync($"/taxi-cars/{taxicarId}/drivers", model);
                var result = await res.Content.ReadFromJsonAsync<Result<bool>>();
                return result ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public async Task<Result<bool>> AssignDriverAsync(Guid taxicarId, Guid driverId)
        {
            try
            {
                var res = await _httpClient.PutAsJsonAsync($"/taxi-cars/{taxicarId}/drivers/{driverId}",
                    new AssignDriverModel(DateTime.Now));

                var result = await res.Content.ReadFromJsonAsync<Result<bool>>();
                return result ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }
    }
