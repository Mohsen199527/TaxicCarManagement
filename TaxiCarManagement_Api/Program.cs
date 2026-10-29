using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Features.Cars;
using TaxiCarManagement_Api.Features.Drivers;
using TaxiCarManagement_Api.Features.Receipts;
using TaxiCarManagement_Api.Features.Settings;
using TaxiCarManagement_Api.Features.TaxiCars;
using TaxiCarManagement_Api.Features.TaxiLicenses;
using TaxiCarManagement_Api.Infrastructure;
using TaxiCarManagement_Api.ValidationServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddValidationServices();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetService<AppDbContext>();

    if (ctx is not null)
        await ctx.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

CreateDriver.MapEndpoint(app);
UpdateDriver.MapEndpoint(app);
DeleteDriver.MapEndpoint(app);
ApproveDriver.MapEndpoint(app);
RejectDriver.MapEndpoint(app);
AssignTaxiCar.MapEndpoint(app);
ShareTaxiCar.MapEndpoint(app);
GetAllDrivers.MapEndpoint(app);
GetDriverById.MapEndpoint(app);
GetBalanceByDriverId.MapEndpoint(app);
// GetLookupDrivers.MapEndpoint(app);
// CreateCar.MapEndpoint(app);
// UpdateCar.MapEndpoint(app);
// GetAllCars.MapEndpoint(app);
// GetLookUpCars.MapEndpoint(app);
// CreatePaidReceipt.MapEndpoint(app);
// GetAllReceipts.MapEndpoint(app);
// GetDriverReceipts.MapEndpoint(app);
// AssignTaxiCar.MapEndpoint(app);
// CancelTaxiLicense.MapEndpoint(app);
// CreateTaxiLicense.MapEndpoint(app);
// HandOverTaxiLicense.MapEndpoint(app);
// TaxiCarOwnerTransfer.MapEndpoint(app);
// GetDriverTaxiCars.MapEndpoint(app);
// GetTaxiCarDrivers.MapEndpoint(app);
// AssignNewDriver.MapEndpoint(app);
// GetSetting.MapEndpoint(app);
// CreateSetting.MapEndpoint(app);
// UpdateSetting.MapEndpoint(app);
// CreateCar.MapEndpoint(app);
// UpdateCar.MapEndpoint(app);
// GetAllCars.MapEndpoint(app);

app.Run();

