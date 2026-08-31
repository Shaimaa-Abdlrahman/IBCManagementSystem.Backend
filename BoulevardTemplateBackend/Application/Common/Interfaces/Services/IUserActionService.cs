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
    public interface IUserActionService
    {
        /// <summary>
        /// create User Action and save it into MongoDB
        /// </summary>
        /// <param name="actionType">The type of the action (UserActionType)</param>
        /// <param name="entityType">The type of the entity that the action is applied on. it is from type UserActionEntityType, it is null in Login and Logout action</param>
        /// <param name="objectId">The Id of the object that the action is applied on. it is null in Login and Logout action</param>
        /// <param name="versionId">The id of the version that has been affected (generated or used to restore) by the action. it is null in Login, Logout, and Restore action</param>
        /// <returns> Id of the UserAction has added</returns>
        public Task<string> AddUserAction(UserActionType actionType, UserActionEntityType? entityType = null, string? objectId = null, string? versionId = null, string? userId = null);
        /// <summary>
        /// Get all UserActionMongoModel as queryable
        /// </summary>
        /// <returns>IQueryable of UserActionMongoModel </returns>
        public IQueryable<UserActionModel> GetAll();
        /// <summary>
        /// Get document represents UserActionMongoModel
        /// </summary>
        /// <param name="id">The document id</param>
        /// <returns>UserActionMongoModel object contains document info</returns>
        public Task<UserActionModel> GetById(string id);

    }
}
