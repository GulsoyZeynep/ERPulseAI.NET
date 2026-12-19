using Microsoft.AspNetCore.SignalR;

namespace ERPulseAI.WebApi.Hubs;

public class NotificationHub : Hub
{
    public async Task JoinScopeGroup(string dataScope)
    {
        if (!string.IsNullOrWhiteSpace(dataScope))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, dataScope);
        }
    }
}
