using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Contracts.DTOs;
using TaxiCarManagement_UI.Contracts.Models;
namespace TaxiCarManagement_UI.Services;

public interface ICarServices
{
    Task<Result<IReadOnlyList<LookupCarDto>>> GetLookUpCarsAsync(string? search);
    Task<Result<bool>> UpdateCarAsync(UpdateCarModel updateCarDto);
    Task<Result<bool>> CreateCarAsync(CreateCarModel createCarDto);
    Task<Result<GetAllCarsResponse>> GetAllCarsAsync(
        string brand,
        string model,
        int year,
        int enginCapacity,
        int pageNo,
        int rowsPerPage);
}
public class CarServices(IHttpClientFactory httpClientFactory)
    : ICarServices
{
    private readonly HttpClient _httpClient = httpClientFactory.CreateClient("TaxiCarManagementApi");

    public async Task<Result<bool>> CreateCarAsync(CreateCarModel createCarModel)
    {
        try
        {
            var res = await _httpClient.PostAsJsonAsync("/cars", createCarModel);
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }

    }

    public async Task<Result<GetAllCarsResponse>> GetAllCarsAsync(
        string brand,
        string model,
        int year,
        int enginCapacity,
        int pageNo,
        int rowsPerPage)
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<Result<GetAllCarsResponse>>($"/cars?brand={brand}&model={model}&year={year}&engincapacity={enginCapacity}&pageno={pageNo}&rowsperpage={rowsPerPage}");

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<GetAllCarsResponse>.FailureResult(ex.Message);
        }
    }

    public async Task<Result<IReadOnlyList<LookupCarDto>>> GetLookUpCarsAsync(string? search)
    {
        try
        {
            var res = await _httpClient.GetFromJsonAsync<Result<IReadOnlyList<LookupCarDto>>>($"/cars/lookup?search={search}");

            return res ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<LookupCarDto>>.FailureResult(ex.Message);
        }
    }

    public async Task<Result<bool>> UpdateCarAsync(UpdateCarModel updateCarModel)
    {
        try
        {
            var res = await _httpClient.PutAsJsonAsync("/cars", updateCarModel);
            var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

            return result ?? throw new Exception("No response from server");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult(ex.Message);
        }
    }
}
