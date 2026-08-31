using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;

namespace Application.Common.Models.MongoModels
{
    public class MongoBaseAuditableModel
    {
        [JsonProperty("id")]
        [BsonId]// its important for add document to mongo with id and retrieve document by id 
        [BsonRepresentation(BsonType.ObjectId)]// its important for add document to mongo with id and retrieve document by id 
        public string _id { get; set; }

        public DateTimeOffset Created { get; set; }

        public string? CreatedBy { get; set; }

        public DateTimeOffset? LastModified { get; set; }

        public string? LastModifiedBy { get; set; }
    }
}
