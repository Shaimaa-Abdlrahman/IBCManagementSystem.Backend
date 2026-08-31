using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.IRepositories.MongoDB;
using Application.Common.Models.MongoModels;
using Domain.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Infrastructure.Repositories.Mongo
{
    public class MongoVehicleLocationRepository : MongoBaseRepository<VehicleLocationModel>, IMongoVehicleLocationRepository
    {
        public MongoVehicleLocationRepository(IMongoClient mongoClient, IUser user) : base(mongoClient, user)
        {
            _collection = Database.GetCollection<VehicleLocationModel>("VehicleLocations");
        }
    }
}
