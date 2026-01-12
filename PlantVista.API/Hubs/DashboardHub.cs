using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace PlantVista.API.Hubs
{
    public class DashboardHub : Hub
    {
        public async Task SubscribeToDashboard(string dashboardId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"dashboard-{dashboardId}");
        }

        public async Task UnsubscribeFromDashboard(string dashboardId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"dashboard-{dashboardId}");
        }

        public async Task RefreshWidget(string dashboardId, string widgetId)
        {
            // Trigger widget refresh for all connected clients
            await Clients.Group($"dashboard-{dashboardId}")
                .SendAsync("WidgetRefreshRequested", widgetId);
        }
    }
}