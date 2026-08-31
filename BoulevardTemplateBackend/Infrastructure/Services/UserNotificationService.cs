using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.IRepositories;
using Application.Common.Interfaces.IRepositories.MongoDB;
using Application.Common.Interfaces.Services;
using Application.Common.Models.MongoModels;
using Application.UserNotifications.Queries.GetAllUserNotifications;
using AutoMapper;
using Domain.Entities.Mongo;
using Domain.Enums;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using static Infrastructure.Utilities.RoleConsistent;

namespace Infrastructure.Services
{
    public class UserNotificationService : IUserNotificationService
    {
        private readonly IMongoUserNotificationRepository _mongoUserNotificationRepository;
        private readonly INotificationRepository _notificationRepository;
        private readonly INotificationGroupDetailRepository _notificationGroupDetailRepository;
        private readonly IUserNotificationGroupRepository _userNotificationGroupRepository;
        private readonly IMapper _mapper;

        public UserNotificationService(IMongoUserNotificationRepository mongoUserNotificationRepository,
                                            INotificationRepository notificationRepository,
                                            INotificationGroupDetailRepository notificationGroupDetailRepository,
                                            IUserNotificationGroupRepository userNotificationGroupRepository,
                                            IMapper mapper)
        {
            _mongoUserNotificationRepository = mongoUserNotificationRepository;
            _notificationRepository = notificationRepository;
            _notificationGroupDetailRepository = notificationGroupDetailRepository;
            _userNotificationGroupRepository = userNotificationGroupRepository;
            _mapper = mapper;
        }

        public async Task<bool> DeleteRangeUserNotifications(List<string> ids)
        {
            return await _mongoUserNotificationRepository.DeleteRangeAsync(ids);
        }

        public async Task<IEnumerable<UserNotificationModel>> GetAllUserNotifications()
        {
            return await _mongoUserNotificationRepository.GetAll();
        }

        public IQueryable<UserNotificationModel> GetAllUserNotificationsQueryable(string userId, bool? isRead)
        {
            var userNotifications = _mongoUserNotificationRepository.GetAllAsQueryable();
            if (isRead != null)
                return userNotifications.Where(un => un.UserId == userId && un.IsRead == isRead);
            else
                return userNotifications.Where(un => un.UserId == userId);
        }

        public async Task MakeAllAsReadNotification(string userId, CancellationToken cancellationToken)
        {
            await _mongoUserNotificationRepository.MakeAllAsReadNotification(userId);
        }

        public async Task MakeAsReadNotification(string userNotificationId, CancellationToken cancellationToken)
        {
            await _mongoUserNotificationRepository.MakeAsReadNotification(userNotificationId);
        }

        public async Task MakeAsUnReadNotification(string userNotificationId, CancellationToken cancellationToken)
        {
            await _mongoUserNotificationRepository.MakeAsUnReadNotification(userNotificationId);
        }

        public async Task<(string NotificationMessage, List<string> UsersIsd)> Push(NotificationObjectTypes objectType, Guid ObjectId, string notificationConst, string notificationMessage, CancellationToken cancellationToken, List<string> specificNotifiedUsers = null)
        {
            // get notificationGroups who have notificationConst
            var notificationGroupsResult = await GetNotificationGroups(notificationConst);

            // get usersIds of the previous notificationGroups
            var usersIds = new List<string>();
            //check if there are Notification Groups of notificationConst
            if (notificationGroupsResult.NotificationGroupsIds.Any())
            {
                usersIds = await GetUsersIdsOfNotificationGroups(notificationGroupsResult.NotificationGroupsIds);
            }
            // Intersection the usersIds and userFavoriteIds
            List<string>? usersToBeNotified;
            if (specificNotifiedUsers != null && specificNotifiedUsers.Any())
            {
                // if there are no Notification Groups of notificationConst => usersIds.Count = 0, so usersToBeNotified will be empty
                usersToBeNotified = specificNotifiedUsers.Intersect(usersIds).ToList();
            }
            else
            {
                usersToBeNotified = usersIds;
            }
            if (usersToBeNotified.Any())
            {

                var notification = await _notificationRepository.GetByIdAsync(notificationGroupsResult.NotificationId);
                try
                {
                    foreach (var userId in usersToBeNotified)
                    {
                        //MongoDB
                        UserNotificationMongo userNotificationMongo = new UserNotificationMongo
                        {
                            UserId = userId,
                            NotificationId = notification.Id.ToString(),
                            NotificationName = notification.Name,
                            ObjectId = ObjectId.ToString(),
                            ObjectType = (int)objectType,
                            NotificationDate = DateTimeOffset.Now,
                            NotificationString = notificationMessage,
                            IsRead = false,
                        };
                        var mapUserNotificationMongo = _mapper.Map<UserNotificationModel>(userNotificationMongo);
                        await _mongoUserNotificationRepository.AddAsync(mapUserNotificationMongo);
                    }

                }
                catch
                {
                    //await _unitOfWork.RollbackAsync();
                    throw;
                }
            }
            return (notificationMessage, usersToBeNotified);
        }

        private async Task<(List<Guid> NotificationGroupsIds, Guid NotificationId)> GetNotificationGroups(string notificationConst)
        {
            var notificationId = await _notificationRepository.GetIdByNameAsync(notificationConst);
            var notificationGroupsIds = await _notificationGroupDetailRepository.GetAll()
                    .Where(d => d.NotificationId == notificationId)
                    .Select(d => d.NotificationGroupId)
                    .ToListAsync();
            return (notificationGroupsIds, notificationId);
        }

        private async Task<List<string>> GetUsersIdsOfNotificationGroups(List<Guid> notificationGroupsIds)
        {
            var usersIds = await _userNotificationGroupRepository.GetAll()
                    .Where(uNG => notificationGroupsIds.Contains(uNG.NotificationGroupId))
                    .Select(uNG => uNG.UserId)
                    .ToListAsync();
            return usersIds;
        }
    }
}
