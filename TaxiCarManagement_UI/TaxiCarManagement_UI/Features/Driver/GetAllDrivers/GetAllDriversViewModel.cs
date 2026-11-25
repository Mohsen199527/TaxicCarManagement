using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Services;

namespace TaxiCarManagement_UI.Features.Driver.GetAllDrivers;

public class GetAllDriversViewModel(
    IDriverService service) : BaseViewModel
{
    public IEnumerable<DriverModel> Drivers { get; set; } = [];
    public DriverFilter DriverFilter { get; set; } = new();
    public KPIsModel KPIs { get; set; } = new();

    public bool IsLoading { get; set; }

    public int PageNo { get; set; } = 1;
    public int PageCount { get; set; } = 1;

    private const int ROW_PER_PAGE = 2;

    public async Task<Result<bool>> LoadDriversAsync()
    {
        try
        {
            IsLoading = true;

            var result = await service.GetAllDrivers(
                filter: DriverFilter,
                pageNo: PageNo,
                ROW_PER_PAGE);

            if (!result.Success)
                return HandleResult(
                    Result<bool>.FailureResult(result.Message));

            Drivers = await Task.WhenAll(
                result.Data.Drivers.Select(async d =>
                    await d.ToModel().LoadAvatarImage()));

            PageCount = result.Data?.PageCount ?? 0;

            if (PageNo > PageCount && PageCount > 0)
            {
                PageNo = PageCount;
                return await LoadDriversAsync();
            }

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

    public async Task SelectPage(int no)
    {
        PageNo = no;
        await LoadDriversAsync();
    }

    public async Task SearchAsync()
    {
        PageNo = 1;
        await LoadDriversAsync();
    }

    public async Task<Result<bool>> DeleteDriver(Guid id)
    {
        var result = await service.DeleteDriverAsync(id);

        if (!result.Success)
            return HandleResult(result);

        await LoadDriversAsync();

        return result;
    }

    public async Task<Result<bool>> Review(Guid id)
    {
        var result = await service.ApproveDriverAsync(id);

        if (!result.Success)
            return HandleResult(result);

        await LoadDriversAsync();

        return result;
    }

    public async Task<Result<bool>> ActivateDriver(Guid id)
    {
        var result = await service.ActivateAsync(id);

        if (!result.Success)
            return HandleResult(result);

        await LoadDriversAsync();

        return result;
    }

    public async Task<Result<bool>> DeactiveDriver(Guid id)
    {
        var result = await service.DeactivateAsync(id);

        if (!result.Success)
            return HandleResult(result);

        await LoadDriversAsync();

        return result;
    }

    public async Task<Result<bool>> GetKPIsAsync()
    {
        var result = await service.GetDriverKPIs();

        if (!result.Success)
            return HandleResult(
                Result<bool>.FailureResult(result.Message));

        result.Data?.ToModel(KPIs);

        return Result<bool>.SuccessResult(true);
    }
}