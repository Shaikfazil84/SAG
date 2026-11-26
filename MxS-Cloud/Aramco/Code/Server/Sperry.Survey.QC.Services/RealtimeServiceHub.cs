using Microsoft.AspNetCore.SignalR;

namespace Sperry.Survey.QC.Services
{
    public class RealtimeServiceHub : Hub
    {
        public RealtimeServiceHub() { }

        public async Task PinWellBore(string wellBoreId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, wellBoreId);
        }

        public async Task UnPinWellBore(string wellBoreId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, wellBoreId);
        }
    }
}
