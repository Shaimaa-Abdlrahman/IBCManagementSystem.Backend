using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.MongoModels;
using Domain.Entities;

namespace Application.Common.Interfaces.IRepositories.MongoDB
{
    public interface IMongoVehicleLocationRepository : IMongoDbRepository<VehicleLocationModel>
    {
    }
}
