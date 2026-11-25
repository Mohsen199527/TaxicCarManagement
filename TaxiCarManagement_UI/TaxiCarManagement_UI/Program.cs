using MudBlazor.Services;
using TaxiCarManagement_UI;
using TaxiCarManagement_UI.Common;
using TaxiCarManagement_UI.Features.Driver.AdjustmentBalance;
using TaxiCarManagement_UI.Features.Driver.AssignNewTaxiCar;
using TaxiCarManagement_UI.Features.Driver.CreateDriver;
using TaxiCarManagement_UI.Features.Driver.GetAllDrivers;
using TaxiCarManagement_UI.Features.Driver.UpdateDriver;
using TaxiCarManagement_UI.Features.Notification;
using TaxiCarManagement_UI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddMudServices();
builder.Services.AddSignalR();

builder.Services.AddScoped<IDriverService, DriverService>();
builder.Services.AddScoped<ITaxiCarServices, TaxiCarServices>();
builder.Services.AddScoped<ICarServices, CarServices>();
builder.Services.AddScoped<IReceiptServices, ReceiptServices>();
builder.Services.AddScoped<ITaxiLicenseServices, TaxiLicenseServices>();
builder.Services.AddScoped<ISettingServices, SettingServices>();
builder.Services.AddScoped<INotifyService, NotifyService>();
builder.Services.AddScoped<IRealtimeService, RealtimeService>();

builder.Services.AddTransient<GetAllDriversViewModel>();
builder.Services.AddTransient<CreateDriverViewModel>();
builder.Services.AddTransient<UpdateDriverViewModel>();
builder.Services.AddTransient<AdjustmentBalanceViewModel>();
builder.Services.AddTransient<AssignNewTaxiCarViewModel>();

builder.Services.AddHttpClient("TaxiCarManagementApi", client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetSection("APIs").GetValue<string>("TaxiCarManagementApi"));
    client.Timeout = TimeSpan.FromSeconds(30);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(TaxiCarManagement_UI.Client._Imports).Assembly);

app.Run();
