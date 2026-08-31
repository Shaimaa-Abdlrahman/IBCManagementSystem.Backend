using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.IRepositories.MongoDB;
using Application.Common.Models.MongoModels;
using Infrastructure.Utilities;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace Infrastructure.Repositories.Mongo
{
    public class MongoBaseRepository<T> : IMongoDbRepository<T> where T : class
    {

        protected readonly IMongoClient Client;
        private readonly IUser _user;
        protected readonly IMongoDatabase Database;
        protected IMongoCollection<T> _collection;
        public MongoBaseRepository(IMongoClient mongoClient,
                                   IUser user)
        {
            Client = mongoClient;
            _user = user;
            Database = mongoClient.GetDatabase("TestGeneratorMongoDb");//Add Mongo DB name here
        }
        public async Task<T> AddAsync(T entity)
        {
            dynamic temp = entity;
            temp.Created = DateTimeOffset.Now;
            temp.CreatedBy = _user.Id;
            //var entryToAdd = (T)temp;
            await _collection.InsertOneAsync(entity);
            return entity;
        }

        public async Task AddRangeAsync(List<T> entities)
        {
            foreach (var item in entities)
            {
                dynamic temp = item;
                temp.Created = DateTimeOffset.Now;
                temp.CreatedBy = _user.Id;
            }
            await _collection.InsertManyAsync(entities);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var filter = Builders<T>.Filter.Eq("GU_Id", id);
            var deleteResult = await _collection.DeleteOneAsync(filter);
            return deleteResult.DeletedCount > 0;
        }
        public async Task<bool> DeleteRangeAsync(List<string> ids)
        {
            var filter = Builders<T>.Filter.In("GU_Id", ids);
            var deleteResult = await _collection.DeleteManyAsync(filter);
            return deleteResult.DeletedCount > 0;
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public IQueryable<T> GetAllAsQueryable()
        {
            var x = _collection.AsQueryable();
            return x;
        }

        public async Task<T> GetByIdAsync(string id)
        {
            var objectId = new ObjectId(id);
            var filter = Builders<T>.Filter.Eq("_id", objectId);
            var x = await _collection.Find(filter).FirstOrDefaultAsync();
            return x;
        }
        public async Task<bool> UpdateAsync(T entity, string id)
        {
            //dynamic temp = entity;
            //temp.LastModified = DateTimeOffset.Now;
            //temp.LastModifiedBy = _user.Id;
            var filter = Builders<T>.Filter.Eq("_id", id);
            var updateResult = await _collection.ReplaceOneAsync(filter, entity);
            return updateResult.ModifiedCount > 0;
        }
    }
}
