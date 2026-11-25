using Microsoft.AspNetCore.SignalR.Client;

namespace TaxiCarManagement_UI.Features.Notification;

public interface INotifyService : IAsyncDisposable
{
    event Action<SimpleNotifyResponse>? OnImageProcessingCompleted;
    Task StartNotification();
}

public class NotifyService : INotifyService
{
    private readonly HubConnection _connection;
    public event Action<SimpleNotifyResponse>? OnImageProcessingCompleted;

    public NotifyService(IConfiguration config)
    {
        var apiUrl = config["APIs:TaxiCarManagementApi"]
            ?? throw new InvalidOperationException("API URL is missing.");

        _connection = new HubConnectionBuilder()
            .WithUrl($"{apiUrl.TrimEnd('/')}/hubs/notifications")
            .WithAutomaticReconnect()
            .Build();

        RegisterEvents();
    }



    private void RegisterEvents()
    {
        _connection.On<SimpleNotifyResponse>("ImageProcessCompleted", response =>
        {
           OnImageProcessingCompleted?.Invoke(response); 
        });
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection.State != HubConnectionState.Disconnected)
            await _connection.DisposeAsync();
    }

    public async Task StartNotification()
    {
        if (_connection.State == HubConnectionState.Disconnected)
            await _connection.StartAsync();
    }
}