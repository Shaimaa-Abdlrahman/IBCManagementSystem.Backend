using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.IRepositories.MongoDB;
using Application.Common.Models.MongoModels;
using Domain.Entities.Mongo;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Infrastructure.Repositories.Mongo
{
    public class MongoVersionRepository : MongoBaseRepository<VersionModel>, IMongoVersionRepository
    {
        public MongoVersionRepository(IMongoClient mongoClient, IUser user) : base(mongoClient, user)
        {
            _collection = Database.GetCollection<VersionModel>("Versions");
        }

        public async Task<List<VersionDetail>> GetVersionDetails(string id)
        {
            var objectId = new ObjectId(id);
            var filter = Builders<VersionModel>.Filter.Eq("_id", objectId);

            var x = await _collection.Find(filter).FirstOrDefaultAsync();
            return x.VersionDetails;
        }
    }
}
