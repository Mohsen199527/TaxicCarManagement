using MudBlazor;
using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Services;

namespace TaxiCarManagement_UI.Features.Driver.CreateDriver;

public class CreateDriverViewModel(IDriverService service) : BaseViewModel
{
    public CreateDriverModel Model { get; set; } = new();
    public string ErrorMessage { get; set; } = string.Empty;
    public bool IsSaving { get; set; }

    public async Task<Result<bool>> CreateAsync()
    {
        try
        {
            ErrorMessage = string.Empty;
            IsSaving = true;
            var result = await service.CreateDriverAsync(request: Model.ToRequest());

            if (!result.Success)
                ErrorMessage = result.Message;

            return result;
        }
        catch(Exception ex)
        {
            ErrorMessage = ex.Message;
            return Result<bool>.FailureResult(ex.Message);
        }
        finally
        {
            IsSaving = false;
        }
    }
}