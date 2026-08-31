using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.Mongo;

namespace Application.Common.Models.MongoModels
{
    public class UserActionModel : MongoBaseAuditableModel
    {
        public string UserId { get; set; } = null!;
        public int? EntityType { get; set; }
        public string? ObjectId { get; set; }
        public int UserActionType { get; set; }
        public string? VersionId { get; set; }

        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<UserActionMongo, UserActionModel>();
            }
        }
    }
}
