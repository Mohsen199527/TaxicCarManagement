using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.ValidationServices
{
    public interface ITaxiCarValidationServices
    {
        Task<bool> IsUniqueTaxiCar(
            string serialNumber,
            string referenceNumber,
            string plateNumber,
            string vin);
    }
    public class TaxiCarValidationServices(IUnitOfWork unitOfWork)
        : ITaxiCarValidationServices
    {
        public Task<bool> IsUniqueTaxiCar(
            string serialNumber,
            string referenceNumber,
            string plateNumber,
            string vin)
            => unitOfWork.GetRepository<TaxiCar>()
            .FindAsync(pred =>
            pred.SerialNumber == serialNumber
            || pred.ReferenceNumber == referenceNumber
            || pred.PlateNumber == plateNumber
            || pred.VIN == vin)
            .AnyAsync();
    }
}
