using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.Mongo;

namespace Application.Common.Models.MongoModels
{
    public class VehicleLocationModel : MongoBaseAuditableModel
    {
        public string? CountryId { get; set; }
        public string? CountryName { get; set; }
        public string? CityId { get; set; }
        public string? CityName { get; set; }
        public string? RegionId { get; set; }
        public string? RegionName { get; set; }
        public string? Details { get; set; }

        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<VehicleLocationMongo, VehicleLocationModel>();
            }
        }
    }
}
