using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Mongo
{
    public class VersionDetail
    {
        public string AggregatorEntityUniqueIdentifier { get; set; } = null!;// AggregatorEntityUniqueIdentifier of the Version parent (Unnecessary here in mongoDB
        public string UniqueIdentifierOfTheEntity { get; set; } = null!;// property name of unique identifier
        public string OldValue { get; set; } = null!;// the current value of property 
        public string NewValue { get; set; } = null!;// the new value of property 
        public int ChangeType { get; set; }// Added ,Modified ,Deleted
        public bool IsListItem { get; set; } = false;
        public string? ListPropertyName { get; set; } = null;
        bool IsFromIdentityDB { get; set; } = false;
        public List<VersionDetail> InnerDetails { get; set; } = new List<VersionDetail>();
    }

}
