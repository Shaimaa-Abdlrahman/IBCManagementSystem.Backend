using System;
using System.Collections.Generic;
using System.Formats.Tar;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Domain.Entities.Mongo;

namespace Application.Common.Models.MongoModels
{
    public class VersionModel : MongoBaseAuditableModel
    {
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
        public List<VersionDetail> VersionDetails { get; set; } = new List<VersionDetail>();
        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<VersionMongo, VersionModel>();
                //CreateMap<VersionMongoModel, VersionMongo>();
            }
        }
    }
}
