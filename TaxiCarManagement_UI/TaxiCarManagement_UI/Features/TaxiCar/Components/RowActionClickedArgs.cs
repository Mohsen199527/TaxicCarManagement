using TaxiCarManagement_UI.Contracts.DTOs;

namespace TaxiCarManagement_UI.Features.TaxiCar;

    public record RowActionClickedArgs(
        TaxiCarRowAction Action,
        TaxiCarFullDto Car);