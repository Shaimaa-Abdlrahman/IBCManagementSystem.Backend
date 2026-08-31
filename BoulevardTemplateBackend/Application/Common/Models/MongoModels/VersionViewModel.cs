using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Models.MongoModels
{
    public class VersionViewModel
    {
        public string VersionId { get; set; } = null!;
        public string EntityType { get; set; } = null!;
        public string ChangeType { get; set; } = null!;
        public object PreviousObject { get; set; } = null!;
        public object CurrentObject { get; set; } = null!;
        public List<VersionViewDetail> VersionDetails { get; set; } = null!;
    }

    public class VersionViewDetail
    {
        public string Property { get; set; } = null!;
        public object OldValue { get; set; } = null!;
        public object NewValue { get; set; } = null!;
        public string ChangeType { get; set; } = null!;
        public bool IsListItem { get; set; }
    }
}
