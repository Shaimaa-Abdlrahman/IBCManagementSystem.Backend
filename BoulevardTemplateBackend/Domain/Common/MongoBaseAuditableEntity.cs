using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common
{
    public class MongoBaseAuditableEntity
    {
        //when we use mongoDb, we don't set id in domain entity because we will use Model to CRUD entities in MongoDB,
        //model there will have _id property with annotation [BsonId] that is important to save and retrieve objects with MongoDB
        public DateTimeOffset Created { get; set; }

        public string? CreatedBy { get; set; }

        public DateTimeOffset? LastModified { get; set; }

        public string? LastModifiedBy { get; set; }
    }
}
