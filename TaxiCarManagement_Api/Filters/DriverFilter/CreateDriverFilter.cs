
using TaxiCarManagement_Api.Features.Drivers;
using TaxiCarManagement_Api.ValidationServices;

namespace TaxiCarManagement_Api.Filters.DriverFilter
{
    public class CreateDriverFilter(IDriverValidationServices validationServices)
        : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var cmd = context.Arguments
                .OfType<CreateDriver.CreateDriverCommand>()
                .SingleOrDefault();
            if (cmd is not null
                && await validationServices.IsNotUniqueDriver(
                    cmd.IdentityNumber,
                    cmd.FullName,
                    cmd.PhoneNumber,
                    cmd.PhoneNumber2 ?? string.Empty,
                    cmd.PhoneNumber3 ?? string.Empty,
                    cmd.LicenseNumber))
                return Results.BadRequest("تاكد من البيانات غير موجوودة لدى سائق اخر");

            return await next(context);
        }
    }
}
