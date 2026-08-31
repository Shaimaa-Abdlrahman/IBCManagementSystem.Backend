using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.IRepositories.MongoDB;
using Application.Common.Interfaces.Services;
using Application.Common.Models.MongoModels;
using AutoMapper;
using Domain.Entities;
using Domain.Entities.Mongo;
using Domain.Enums;
using Infrastructure.Repositories.Mongo;

namespace Infrastructure.Services
{
    public class UserActionService : IUserActionService
    {
        private readonly IMongoUserActionRepository _mongoUserActionRepository;
        private readonly IMapper _mapper;
        private readonly IUser _user;

        public UserActionService(IMongoUserActionRepository mongoUserActionRepository,
                                      IMapper mapper,
                                      IUser user)
        {
            _mongoUserActionRepository = mongoUserActionRepository;
            _mapper = mapper;
            _user = user;
        }

        public async Task<string> AddUserAction(UserActionType actionType, UserActionEntityType? entityType = null, string? objectId = null, string? versionId = null, string? userId = null)
        {
            var userAction = new UserActionMongo
            {
                UserId = userId != null ? userId : _user.Id,
                UserActionType = (int)actionType,
                EntityType = entityType != null ? (int)entityType : null,
                ObjectId = objectId,
                VersionId = versionId
            };

            var mapUserAction = _mapper.Map<UserActionModel>(userAction);
            var result = await _mongoUserActionRepository.AddAsync(mapUserAction);
            return result._id;
        }

        public IQueryable<UserActionModel> GetAll()
        {
            return _mongoUserActionRepository.GetAllAsQueryable();
        }

        public async Task<UserActionModel> GetById(string id)
        {
            return await _mongoUserActionRepository.GetByIdAsync(id);
        }
    }
}
