
using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Services;

namespace TaxiCarManagement_UI.Features.Driver.AdjustmentBalance;

public class AdjustmentBalanceViewModel(IDriverService service) : BaseViewModel
{
    public decimal Balance { get; set; }
    public decimal CurrentBalance { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public bool IsLoading { get; set; }

    public async Task<Result<bool>> GetDriverBalance(Guid id)
    {
        try
        {
            IsLoading = true;
            var result = await service.GetDriverBalanceAsync(id);
            CurrentBalance = result.Data.Balance;
            DriverName = result.Data.DriverName;

            return Result<bool>.SuccessResult(true);
        }
        catch (Exception ex)
        {
            return HandleResult(
                Result<bool>.FailureResult(ex.Message));
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task<Result<bool>> AdjustBalance(Guid id)
    {
        IsLoading = true;
        var result = await service.AdjustmentBalanceAsync(id, new AdjustmentBalanceRequest(Balance));
        IsLoading = false;
        return HandleResult(result);
    }
}