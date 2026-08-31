using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Models.Identity
{
    public class CreateGroupRequest
    {
        public string GroupId { get; set; } = null!;//this property is used in CreateUserGroupEvent, so it is filled after create the group with the id returned
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
    }
}
