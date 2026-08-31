using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.IRepositories;
using Application.Common.Models.MongoModels;
using Domain.Entities.Mongo;
using Domain.Enums;
using MongoDB.Driver.Linq;

namespace Application.Common.Interfaces.Services.Versioning
{
    public interface IVersioningService
    {
        /// <summary>
        /// Add version of an entity into MongoDB 
        /// </summary>
        /// <typeparam name="T">The type of the entity has been versioned (VersioningDTO type)</typeparam>
        /// <param name="changeType">The type of versioning process (Added, Modified, or Deleted)</param>
        /// <param name="aggregatorEntityUniqueIdentifier">The id (GUID normally) of the entity that had been generated in the first creation</param>
        /// <param name="versionEntityType">The domain type of the entity</param>
        /// <param name="userId"></param>
        /// <param name="oldEntity">The old state of the entity before the operation(add,update,delete....etc)</param>
        /// <param name="newEntity">The old state of the entity after the operation(add,update,delete....etc)</param>
        /// <param name="rollbackedToVersionId">The version id which caused the current version, it has value when restore operation accurses, otherwise it is null</param>
        /// <param name="externalVersioningReasonId"></param>
        /// <param name="externalVersioningReasonType"></param>
        /// <returns>Id of the version that has been seeded</returns>
        public Task<string> AddVersion<T>(VersionChangeType changeType, string aggregatorEntityUniqueIdentifier, VersionEntityType versionEntityType, string? userId = null!, T? oldEntity = default, T? newEntity = default,
                 string? rollbackedToVersionId = null, string? externalVersioningReasonId = null, ExternalVersioningReasonType? externalVersioningReasonType = null) where T : IVersionable;
        /// <summary>
        /// Get All versions from MongoDB as Queryable
        /// </summary>
        /// <returns></returns>
        public IQueryable<VersionModel> GetAll();
        /// <summary>
        /// Get specific version
        /// </summary>
        /// <param name="id">Id of the version</param>
        /// <returns>Version Model of the version</returns>
        public Task<VersionModel> GetById(string id);
        /// <summary>
        /// Get the details of the version, the fields witch have been changed
        /// </summary>
        /// <param name="id">Id of the version</param>
        /// <returns>List of the fields have been changed</returns>
        public Task<List<VersionDetail>> GetVersionDetails(string id);

        public Task<string> AddVersion<T>(VersionChangeType changeType, string aggregatorEntityUniqueIdentifier, VersionEntityType versionEntityType, string? userId = null!, List<T> oldEntities = null, List<T> newEntities = null,
                 string? rollbackedToVersionId = null, string? externalVersioningReasonId = null, ExternalVersioningReasonType? externalVersioningReasonType = null) where T : IVersionable;
    }
}
