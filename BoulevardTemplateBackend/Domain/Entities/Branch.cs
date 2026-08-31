using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Branch : BaseAuditableEntity
    {
        public Branch() : base()
        {
            Name = null!;
            Code = null!;
            ParentBranchId = null!;
        }
        public string Name { get; set; }
        public string Code { get; set; }
        public Guid? ParentBranchId { get; set; }
        public virtual Branch? ParentBranch { get; set; }
        public int? OldId { get; set; }
    }
}
