namespace TaxiCarManagement_Api.ValidationServices
{
    public static class DepedencyInjectionValidationServices
    {
        public static IServiceCollection AddValidationServices(this IServiceCollection services)
        {
            services.AddScoped<IDriverValidationServices, DriverValidationServices>();
            services.AddScoped<ITaxiCarValidationServices, TaxiCarValidationServices>();

            return services;
        }
    }
}
