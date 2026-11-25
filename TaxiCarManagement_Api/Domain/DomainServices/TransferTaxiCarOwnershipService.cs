using TaxiCarManagement_Api.Domain;

namespace TaxiCarManagement_Api.Domain.DomainServices;

public class TransferTaxiCarOwnershipService
{
    public void Transfer(Driver currentOwner, Driver newOwner, TaxiCar taxiCar)
    {
        currentOwner.RemoveTaxiCar(taxiCar.Id);
        newOwner.AddTaxiCar(taxiCar.Id);
        taxiCar.ChangeOwner(newOwner.Id);
    }
}
