using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.Mongo;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Application.Common.Models.MongoModels
{
    public class UserNotificationModel : MongoBaseAuditableModel
    {
        //[BsonId]// its important for add document to mongo with id and retrieve document by id 
        //[BsonRepresentation(BsonType.ObjectId)]// its important for add document to mongo with id and retrieve document by id 
        //public string _id { get; set; }

        //public DateTimeOffset Created { get; set; }

        //public string? CreatedBy { get; set; }

        //public DateTimeOffset? LastModified { get; set; }

        //public string? LastModifiedBy { get; set; }
        public string NotificationId { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public string NotificationString { get; set; } = null!;
        public string NotificationName { get; set; } = null!;
        public string ObjectId { get; set; } = null!;
        public int ObjectType { get; set; }
        public bool IsRead { get; set; } = false;
        public DateTimeOffset NotificationDate { get; set; }
        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<UserNotificationMongo, UserNotificationModel>();
                //.ForMember(dest => dest._id, opt => opt.MapFrom(src => src.Id));
            }
        }
    }
}
