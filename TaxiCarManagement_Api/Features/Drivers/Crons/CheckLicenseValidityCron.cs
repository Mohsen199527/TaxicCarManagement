using TaxiCarManagement_Api.Domain;
using TaxiCarManagement_Api.Features.Notifications;
using TaxiCarManagement_Api.Infrastructure;

namespace TaxiCarManagement_Api.Features.Drivers;

public interface IRefreshDriverKPIs
{
    Task Execute();
}

public class RefreshDriverKPIs(
    ILogger<RefreshDriverKPIs> logger,
    IPublishNotification publishNotification,
    IUnitOfWork unitOfWork)
    : IRefreshDriverKPIs
{

    public async Task Execute()
    {
        try
        {
            var currentDate = DateOnly.FromDateTime(DateTime.UtcNow);
            var haveExpiredLicense = await unitOfWork
                .GetRepository<Driver>()
                .IsExist(d => d.OfficialDocuments.LiceneseExpireAt <= currentDate 
                && d.IsApproved && d.DriverState == DriverState.Active);

            if (haveExpiredLicense)
            {
                await publishNotification.BroadCast("RefreshDriverKPIs");
                logger.LogInformation("Has been broadcast DriverKPIs");
            }
        }
        catch (Exception ex)
        {
            logger.LogError($"DriverKPIs: {ex.Message}");
        }
    }

}