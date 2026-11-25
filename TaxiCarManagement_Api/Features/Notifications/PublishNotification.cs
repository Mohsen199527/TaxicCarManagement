
using Microsoft.AspNetCore.SignalR;
using TaxiCarManagement_Api.Features.Notifications.Hubs;

namespace TaxiCarManagement_Api.Features.Notifications;

public interface IPublishNotification
{
    Task Publish(Guid id, string eventName, object notifyBody);
    Task BroadCast(string eventName);
}
public class PublishNotification(IHubContext<NotificationHub> hub) 
    : IPublishNotification
{
    public async Task Publish(Guid id, string eventName, object notifyBody)
    {
        await hub.Clients.All.SendAsync(eventName, notifyBody);
    }

    public async Task BroadCast(string eventName)
    {
        await hub.Clients.All.SendAsync(eventName);
    }
}