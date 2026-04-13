using Microsoft.AspNetCore.SignalR;

namespace BDII_TP.Hubs;

public class ChatHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var userId = Context.GetHttpContext()?.Request.Query["userId"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(userId))
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
        await base.OnConnectedAsync();
    }

    public async Task Join(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return;
        await Groups.AddToGroupAsync(Context.ConnectionId, userId.Trim());
    }
}
