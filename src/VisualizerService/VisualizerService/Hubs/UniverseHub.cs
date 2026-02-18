using Microsoft.AspNetCore.SignalR;
using VisualizerService.Models;

namespace VisualizerService.Hubs;

public class UniverseHub : Hub
{
    public async Task JoinUniverseGroup()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "Universe");
    }

    public async Task LeaveUniverseGroup()
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, "Universe");
    }

    public override async Task OnConnectedAsync()
    {
        await JoinUniverseGroup();
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await LeaveUniverseGroup();
        await base.OnDisconnectedAsync(exception);
    }
} 