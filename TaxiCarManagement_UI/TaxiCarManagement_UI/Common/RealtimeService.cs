
using Microsoft.AspNetCore.SignalR.Client;

namespace TaxiCarManagement_UI.Common;

public interface IRealtimeService : IAsyncDisposable
{
    Task LisentTo<TEvent>(string eventName, Action<TEvent> handler);
    Task LisentTo(string eventName, Action handler);
    Task LisentTo(string eventName, Func<Task> handler);
}

public class RealtimeService
    : IRealtimeService
{
    private readonly HubConnection _connection;
    public RealtimeService(IConfiguration config)
    {
        var apiUrl = config["APIs:TaxiCarManagementApi"]
    ?? throw new InvalidOperationException("API URL is missing.");

        _connection = new HubConnectionBuilder()
            .WithUrl($"{apiUrl.TrimEnd('/')}/hubs/notifications")
            .WithAutomaticReconnect()
            .Build();
    }
    public async Task LisentTo<TEvent>(string eventName, Action<TEvent> handler)
    {
        await StartHub();
        _connection.On<TEvent>(eventName, handler);
    }

    public async Task LisentTo(string eventName, Action handler)
    {
        await StartHub();
        _connection.On(eventName, handler);
    }

    public async Task LisentTo(string eventName, Func<Task> handler)
    {
        await StartHub();
        _connection.On(eventName, handler);
    }



    public async ValueTask DisposeAsync()
    {
        if (_connection.State != HubConnectionState.Disconnected)
            await _connection.DisposeAsync();
    }

    async Task StartHub()
    {
        if (_connection.State == HubConnectionState.Disconnected)
            await _connection.StartAsync();
    }
}