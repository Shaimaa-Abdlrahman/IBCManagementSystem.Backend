using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.MongoModels;
using Domain.Entities;

namespace Application.Common.Interfaces.IRepositories.MongoDB
{
    public interface IMongoUserNotificationRepository : IMongoDbRepository<UserNotificationModel>
    {
        //public Task<List<UserNotificationMongoModel>> GetAllUserNotifications(string userId,bool? isRead);
        public Task MakeAsReadNotification(string userNotificationId);
        public Task MakeAsUnReadNotification(string userNotificationId);
        public Task MakeAllAsReadNotification(string userId);
        //public IQueryable<UserNotificationMongoModel> GetAllUserNotificationsAsQueryable();
    }
}
