using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Models.Identity
{
    public class EntityBasePermissions
    {
        public string EntityName { get; set; } = null!;
        public bool Browse { get; set; } = false;
        public bool View { get; set; } = false;
        public bool Add { get; set; } = false;
        public bool Edit { get; set; } = false;
        public bool Delete { get; set; } = false;
        public string ParentEntityName { get; set; } = null!;
        public Dictionary<string, bool> CustomPermissions { get; set; } = new Dictionary<string, bool>();
    }
}
