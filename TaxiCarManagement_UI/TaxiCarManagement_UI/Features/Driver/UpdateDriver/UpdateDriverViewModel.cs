using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Services;

namespace TaxiCarManagement_UI.Features.Driver.UpdateDriver;

public class UpdateDriverViewModel(IDriverService service) : BaseViewModel
{
    public UpdateDriverModel Model { get; set; } = new();

    public async Task<Result<bool>> UpdateAsync()
    {
        var result = await service.UpdateDriverAsync(request: Model.ToRequest());
        return HandleResult(result);
    }

    public async Task LoadDriverAsync(Guid id)
    {
        var response = await service.GetDriverByIdAsync(id);

        if (response.Data is null)
            return;

        await response.Data.ToModel(Model).LoadProfileImage();
    }
}