using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Application.Common.Models.Versioning
{
    public abstract class VersionRequestOfTBase
    {
        // the next properties are extra info we send them when we create entity by version restore process
        [JsonIgnore]
        public string? RollbackedToVersionId { get; set; } // refer to the version that the entity will be created according to it
        [JsonIgnore]
        public bool IsVersionedCommand { get; set; } // flag determine that the command is sent from restore service if it has true value, else it is false (from controller) 
        [JsonIgnore]
        public Guid? AggregatorEntityUniqueIdentifier { get; set; }// determine the Id of the entity we will create if command is sent from restore service
    }

    public abstract class VersionRequestBase
    {
        // the next properties are extra info we send them when we create entity by version restore process
        [JsonIgnore]
        public string? RollbackedToVersionId { get; set; } // refer to the version that the entity will be created according to it
        [JsonIgnore]
        public bool IsVersionedCommand { get; set; } // flag determine that the command is sent from restore service if it has true value, else it is false (from controller) 
    }
}
