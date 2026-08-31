using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Mongo
{
    public class VersionMongo : MongoBaseAuditableEntity
    {
        /// <summary>
        /// this model is used to save version in MongoDb Database, in Versions collection, but note that we will map it to VersionMongoModel 
        /// before add it, because the property Id must have annotation [BsonId] witch is from Mongo.Driver library, so we map VersionMongo to 
        /// VersionMongoModel (that has the required annotation) and add it
        /// </summary>
        public string AggregatorEntityUniqueIdentifier { get; set; } = null!;
        public string EntityType { get; set; } = null!;// represent the type of entity we create version for it, like Warehouse
        public string? RollbackedToVersionId { get; set; }// refer to the version that caused the current version
        public string OldEntity { get; set; } = null!;// the current state of Entity we will create new version of it
        public string NewEntity { get; set; } = null!;// the new state of Entity we will create new version of it
        public int ChangeType { get; set; }// Added ,Modified ,Deleted
        public string? ExternalVersioningReasonId { get; set; }// later
        public int? ExternalVersioningReasonType { get; set; }// later
        public int? VersionOperation { get; set; }// later
        public int? VersionEntityType { get; set; }
        public List<VersionDetail> VersionDetails { get; set; } = new List<VersionDetail>();//represent for the properties that have changed, it will be saved
                                                                                            // in the version document
    }
}
