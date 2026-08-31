using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.MongoModels;
using Application.UserNotifications.Queries.GetAllUserNotifications;
using Domain.Entities;
using Domain.Enums;

namespace Application.Common.Interfaces.Services
{
    public interface IUserNotificationService
    {
        /// <summary>
        /// Create notification and save it into MongoDB
        /// </summary>
        /// <param name="objectType">the object type that fired the notification, like Warehouse,Tonality,User.....</param>
        /// <param name="ObjectId">Id of the object fired the notification</param>
        /// <param name="notificationConst">the type of notification, Add/Edit/Delete...... etc</param>
        /// <param name="notificationMessage">the message that will be saved into MongoDB and send to users</param>
        /// <param name="cancellationToken"></param>
        /// <param name="specificNotifiedUsers">Determine group of user to be notified </param>
        /// <returns>Tuple has notification message and the users that will be notified </returns>
        public Task<(string NotificationMessage, List<string> UsersIsd)> Push(NotificationObjectTypes objectType, Guid ObjectId, string notificationConst, string notificationMessage, CancellationToken cancellationToken, List<string> specificNotifiedUsers = null);
        /// <summary>
        /// Mark notification as read
        /// </summary>
        /// <param name="userNotificationId">Id of the notification</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task MakeAsReadNotification(string userNotificationId, CancellationToken cancellationToken);
        /// <summary>
        /// Mark notification as Unread
        /// </summary>
        /// <param name="userNotificationId">Id of the notification<</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task MakeAsUnReadNotification(string userNotificationId, CancellationToken cancellationToken);
        /// <summary>
        /// Mark all notifications as read
        /// </summary>
        /// <param name="userId">id of the user</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task MakeAllAsReadNotification(string userId, CancellationToken cancellationToken);
        /// <summary>
        /// Get All notifications of the user as Queryable
        /// </summary>
        /// <param name="userId">Id of the user to return his notifications</param>
        /// <param name="isRead">optional, true to retrieve read ones, false for unread ones</param>
        /// <returns>Queryable of user notifications</returns>
        public IQueryable<UserNotificationModel> GetAllUserNotificationsQueryable(string userId, bool? isRead);

        /// <summary>
        /// Get All users notifications
        /// </summary
        /// <returns>List of users notifications</returns>
        public Task<IEnumerable<UserNotificationModel>> GetAllUserNotifications();

        /// <summary>
        /// Get All users notifications
        /// </summary
        /// <returns>List of users notifications</returns>
        public Task<bool> DeleteRangeUserNotifications(List<string> ids);
    }
}
