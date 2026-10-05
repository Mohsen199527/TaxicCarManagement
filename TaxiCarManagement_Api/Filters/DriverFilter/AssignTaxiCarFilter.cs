using TaxiCarManagement_Api.Features.Drivers;
using TaxiCarManagement_Api.ValidationServices;

namespace TaxiCarManagement_Api.Filters.DriverFilter
{
    public class AssignTaxiCarFilter(ITaxiCarValidationServices validationServices)
        : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var cmd = context.Arguments
                .OfType<AssignTaxiCar.AssignTaxiCarCommand>()
                .SingleOrDefault();

            if (cmd is not null
                && await validationServices.IsUniqueTaxiCar(
                    cmd.SerialNumber,
                    cmd.ReferenceNumber,
                    cmd.PlateNumber,
                    cmd.VIN))
                return Results.BadRequest("تاكد من البيانات غير موجوودة لدى سيارة اخر");

            return await next(context);
        }
    }
}
