using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Contracts.DTOs;
using TaxiCarManagement_UI.Contracts.Models;

namespace TaxiCarManagement_UI.Services;

    public interface IReceiptServices
    {
        Task<Result<GetAllReceiptsResponse>> GetAllReceiptsAsync(
            string Search,
            int PageNo = 1,
            int RowsPerPage = 1);

        Task<Result<GetDriverReceiptsResponse>> GetDriverReceiptsAsync(
            Guid driverId,
            string Search,
            int PageNo = 1,
            int RowsPerPage = 1);

        Task<Result<bool>> CreatePaidReceiptAsync(CreateReceiptModel model);
    }
    public class ReceiptServices(IHttpClientFactory httpClientFactory)
        : IReceiptServices
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient("TaxiCarManagementApi");

        public async Task<Result<bool>> CreatePaidReceiptAsync(CreateReceiptModel model)
        {
            try
            {
                var res = await _httpClient.PostAsJsonAsync("/receipts", model);
                var result = await res.Content.ReadFromJsonAsync<Result<bool>>();

                return result ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult(ex.Message);
            }
        }

        public async Task<Result<GetAllReceiptsResponse>> GetAllReceiptsAsync(string search, int pageNo = 1, int rowsPerPage = 1)
        {
            try
            {
                var res = await _httpClient.
                    GetFromJsonAsync<Result<GetAllReceiptsResponse>>($"/receipts?search={search}&pageNo={pageNo}&rowsperpage={rowsPerPage}");

                return res ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<GetAllReceiptsResponse>.FailureResult(ex.Message);
            }
        }

        public async Task<Result<GetDriverReceiptsResponse>> GetDriverReceiptsAsync(Guid driverId, string search, int pageNo = 1, int rowsPerPage = 1)
        {
            try
            {
                var res = await _httpClient.GetFromJsonAsync<Result<GetDriverReceiptsResponse>>
                    ($"/drivers/{driverId}/receipts?search={search}&pageNo={pageNo}&rowsperpage={rowsPerPage}");

                return res ?? throw new Exception("No response from server");
            }
            catch (Exception ex)
            {
                return Result<GetDriverReceiptsResponse>.FailureResult(ex.Message);
            }
        }
    }
