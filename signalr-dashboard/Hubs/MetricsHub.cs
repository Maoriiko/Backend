using Microsoft.AspNetCore.SignalR;

namespace SignalRDashboard.Hubs;

public class MetricsHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        await Clients.Caller.SendAsync("Connected", new { connectionId = Context.ConnectionId, timestamp = DateTime.UtcNow });
        await base.OnConnectedAsync();
    }

    public async Task SubscribeToAlerts(double cpuThreshold)
        => await Groups.AddToGroupAsync(Context.ConnectionId, $"alerts-{(int)cpuThreshold}");
}
