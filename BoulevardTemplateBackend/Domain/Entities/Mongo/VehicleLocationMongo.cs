using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Mongo
{
    public class VehicleLocationMongo : MongoBaseAuditableEntity
    {
        public string? CountryId { get; set; }
        public string? CountryName { get; set; }
        public string? CityId { get; set; }
        public string? CityName { get; set; }
        public string? RegionId { get; set; }
        public string? RegionName { get; set; }
        public string? Details { get; set; }

    }
}
