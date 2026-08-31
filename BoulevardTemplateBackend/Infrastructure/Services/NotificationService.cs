using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.Services;
using Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Infrastructure.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationService(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task SendFavoriteGroceryNotification(string message, List<string> usersIds)
        {
            await _hubContext.Clients.Users(usersIds).SendAsync("ReceiveFavoriteNotification", message);
            //await _hubContext.Clients.All.SendAsync("ReceiveFavoriteNotification", message);
        }

        public async Task SendNotification(string message, string? user)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", user, message);
        }

        public async Task SendNotification(string message, List<string> usersIds)
        {
            await _hubContext.Clients.Users(usersIds).SendAsync("ReceiveNotification", message);

        }
    }
}
