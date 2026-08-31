using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common
{
    public interface IBaseVersionInfo
    {
        public Type EntityType { get; set; }// determine the type of the entity we will create version for
        public string? RollbackedToVersionId { get; set; }// refer to the version that we create the current version according to it,
                                                          // it is null in the case of versioning based on end user process,
                                                          // in case of restore version, it has the Id of the version that caused the current version
        public dynamic OldEntity { get; set; } // represent the current state of the entity
        public dynamic NewEntity { get; set; }// represent the new state of the entity
        public int ChangeType { get; set; }// Added ,Modified ,Deleted
        public string? ExternalVersioningReasonId { get; set; }
        public int? ExternalVersioningReasonType { get; set; }
        public int? VersionOperation { get; set; }
        public bool ToBePublished { get; set; }
        public bool IsVersionedCommand { get; set; } // flag determine that the command is sent from restore service if it has true value, else it is false (from controller)
    }
}
