using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Domain.DomainServices;
using TaxiCarManagement_Api.Features.Cars;
using TaxiCarManagement_Api.Features.Drivers;
using TaxiCarManagement_Api.Features.Drivers.BackgroundJobs;
using TaxiCarManagement_Api.Features.Notifications;
using TaxiCarManagement_Api.Features.Notifications.Hubs;
using TaxiCarManagement_Api.Features.Receipts;
using TaxiCarManagement_Api.Features.Settings;
using TaxiCarManagement_Api.Features.TaxiCars;
using TaxiCarManagement_Api.Features.TaxiLicenses;
using TaxiCarManagement_Api.Infrastructure;
using TaxiCarManagement_Api.ValidationServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<TransferTaxiCarOwnershipService>();
builder.Services.AddValidationServices();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHangfire(cfg => cfg.UseMemoryStorage());
builder.Services.AddHangfireServer();
builder.Services.AddScoped<IProcessDriverImageJob, ProcessDriverImageJob>();
builder.Services.AddScoped<IPublishNotification, PublishNotification>();
builder.Services.AddScoped<IRefreshDriverKPIs, RefreshDriverKPIs>();
// Add services to the container.

var app = builder.Build();

app.MapHub<NotificationHub>("/hubs/notifications");
app.UseHangfireDashboard("/hangfire");

RecurringJob.AddOrUpdate<IRefreshDriverKPIs>("check-validity-expired-license",
 c => c.Execute(), "*/2 * * * *");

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
GetLookupDrivers.MapEndpoint(app);
GetDriverAssignedTaxiCars.MapEndpoint(app);
DeactivateDriver.MapEndpoint(app);
CreateCar.MapEndpoint(app);
UpdateCar.MapEndpoint(app);
GetAllCars.MapEndpoint(app);
GetLookUpCars.MapEndpoint(app);
CreatePaidReceipt.MapEndpoint(app);
GetAllReceipts.MapEndpoint(app);
GetDriverReceipts.MapEndpoint(app);
GetAllTaxiLicenses.MapEndpoint(app);
CancelTaxiLicense.MapEndpoint(app);
CreateTaxiLicense.MapEndpoint(app);
HandOverTaxiLicense.MapEndpoint(app);
TaxiCarOwnerTransfer.MapEndpoint(app);
GetTaxiCarDrivers.MapEndpoint(app);
UpdateTaxiCar.MapEndpoint(app);
GetAllTaxiCars.MapEndpoint(app);
GetTaxiCarArchive.MapEndpoint(app);
RenewTechnicalInspection.MapEndpoint(app);
RenewInsurance.MapEndpoint(app);
GetSetting.MapEndpoint(app);
CreateSetting.MapEndpoint(app);
UpdateSetting.MapEndpoint(app);
CreateRefundReceipt.MapEndpoint(app);
ActivateDriver.MapEndpoint(app);
AdjustmentBalance.MapEndpoint(app);
GetKPIsDriver.MapEndpoint(app);
app.Run();

