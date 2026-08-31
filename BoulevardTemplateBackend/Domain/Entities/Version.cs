using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    //public class Version : BaseAuditableEntity
    //{
    //    public Version() : base() { }
    //    // Id (Guid) from BaseAuditableEntity
    //    public string AggregatorEntityUniqueIdentifier { get; set; } = null!;// GUID we generate as identifier of the Entity (object of the entity) that we make new version of it 
    //    public List<VersionDetail> VersionDetails { get; set; } = new List<VersionDetail>();// one to many relationship 
    //    public string EntityType { get; set; } = null!;// represent the type of entity we create version for it, like Warehouse
    //    public string? RollbackedToVersionId { get; set; }// refer to the version that caused the current version
    //    public string OldEntity { get; set; } = null!;// the current state of Entity we will create new version of it
    //    public string NewEntity { get; set; } = null!;// the new state of Entity we will create new version of it
    //    public int ChangeType { get; set; }// Added ,Modified ,Deleted
    //    public string? ExternalVersioningReasonId { get; set; }// later
    //    public int? ExternalVersioningReasonType { get; set; }// later
    //    public int? VersionOperation { get; set; }// later
    //    public int? VersionEntityType { get; set; }
    //}
}
