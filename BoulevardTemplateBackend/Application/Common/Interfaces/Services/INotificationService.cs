using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Interfaces.Services
{
    public interface INotificationService
    {
        Task SendNotification(string message, string? user = null);
        Task SendFavoriteGroceryNotification(string message, List<string> usersIds);
        //Task SendWarehouseNotification(string message, List<string> usersIds);
        //Task SendStateOfProductNotification(string message, List<string> usersIds);
        /// <summary>
        /// General method used to send Realtime notifications
        /// </summary>
        /// <param name="message">the message will be send to online users</param>
        /// <param name="usersIds">list of users will be notified</param>
        /// <returns></returns>
        Task SendNotification(string message, List<string> usersIds);

    }

}
