
using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Contracts.DTOs;
using TaxiCarManagement_UI.Services;
namespace TaxiCarManagement_UI.Features.Driver.AssignNewTaxiCar;

public class AssignNewTaxiCarViewModel(
    IDriverService driverService,
    ICarServices carService)
    : BaseViewModel
{
    public IReadOnlyList<LookupCarDto> Cars { get; set; } = [];
    public AssignNewTaxiCarModel Model { get; set; } = new AssignNewTaxiCarModel();
    public bool IsLoading { get; set; }


    public async Task LoadCarsAsync()
    {
        try
        {
            IsLoading = true;
            var result = await carService.GetLookUpCarsAsync("");
            Cars = result?.Data ?? [];

            if (result != null)
                HandleResult(result);
        }
        finally
        {
            IsLoading = false;
        }

    }

    public async Task<Result<bool>> AssignTaxiCarAsync()
    {
        try
        {
            IsLoading = true;
            var result = await driverService.AssignTaxiCarAsync(Model.ToRequest());
            
            return HandleResult(result);
        }
        finally
        {
            IsLoading = false;
        }
    }
}