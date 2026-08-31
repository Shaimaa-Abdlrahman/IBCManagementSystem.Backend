using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Versions.Queries
{
    public class VersionBaseEntityDto
    {
        public string Id { get; set; }
        public DateTimeOffset Created { get; set; }

        public string? CreatedBy { get; set; }

        public DateTimeOffset? LastModified { get; set; }

        public string? LastModifiedBy { get; set; }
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
    }
}
