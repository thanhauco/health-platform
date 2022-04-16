using Microsoft.AspNetCore.SignalR.Client;

public class SignalRService : IAsyncDisposable
{
    private HubConnection _hubConnection;

    public async Task StartConnection(string hubUrl)
    {
        _hubConnection = new HubConnectionBuilder()
            .WithUrl(hubUrl)
            .Build();
        await _hubConnection.StartAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (_hubConnection is not null)
        {
            await _hubConnection.DisposeAsync();
        }
    }
}