using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.IRepositories.MongoDB;
using Application.Common.Models.MongoModels;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using MongoDB.Driver;
using static Infrastructure.Utilities.RoleConsistent;

namespace Infrastructure.Repositories.Mongo
{
    public class MongoUserNotificationRepository : MongoBaseRepository<UserNotificationModel>, IMongoUserNotificationRepository
    {
        public MongoUserNotificationRepository(IMongoClient mongoClient, IUser user) : base(mongoClient, user)
        {
            _collection = Database.GetCollection<UserNotificationModel>("UserNotifications");
        }

        //public async Task<List<UserNotificationMongoModel>> GetAllUserNotifications(string userId, bool? isRead)
        //{
        //    if (isRead != null && (isRead == true || isRead == false))
        //        return await _collection.AsQueryable().Where(un => un.UserId == userId && un.IsRead == isRead).ToListAsync();
        //    else
        //        return await _collection.AsQueryable().Where(un => un.UserId == userId).ToListAsync();
        //}

        public async Task MakeAsReadNotification(string userNotificationId)
        {
            var userNotification = await this.GetByIdAsync(userNotificationId);
            userNotification.IsRead = true;
            var res = await this.UpdateAsync(userNotification, userNotification._id);
        }

        public async Task MakeAsUnReadNotification(string userNotificationId)
        {
            var userNotification = await this.GetByIdAsync(userNotificationId);
            userNotification.IsRead = false;
            var res = await this.UpdateAsync(userNotification, userNotification._id);
        }

        public async Task MakeAllAsReadNotification(string userId)
        {
            var userNotificationsQueryable = (IAsyncCursorSource<UserNotificationModel>)this.GetAllAsQueryable().Where(un => un.UserId == userId);
            var userNotifications = await userNotificationsQueryable.ToListAsync();
            foreach (var item in userNotifications)
            {
                if (!item.IsRead)
                {
                    item.IsRead = true;
                    await this.UpdateAsync(item, item._id);
                }
            }
        }

        //public IQueryable<UserNotificationMongoModel> GetAllUserNotificationsAsQueryable()
        //{
        //    return _collection.AsQueryable();
        //}

    }
}
