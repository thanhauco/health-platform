using Microsoft.AspNetCore.SignalR;

namespace Telemed.API.Hubs;

public class VideoHub : Hub
{
    public async Task JoinRoom(string roomId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
        await Clients.Group(roomId).SendAsync("UserJoined", Context.ConnectionId);
    }

    public async Task SendSignal(string roomId, string signal)
    {
        await Clients.Group(roomId).SendAsync("ReceiveSignal", Context.ConnectionId, signal);
    }
}