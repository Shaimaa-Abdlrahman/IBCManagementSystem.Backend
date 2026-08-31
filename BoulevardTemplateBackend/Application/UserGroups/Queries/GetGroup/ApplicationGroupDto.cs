using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Application.Common.Models.Identity;
using Application.Identity.HelperClasses;

namespace Application.UserGroups.Queries.GetGroup
{
    public class ApplicationGroupDto : IApplicationGroup
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        [JsonPropertyName("roles")]
        public ICollection<ApplicationRoleHelper> ApplicationRolesHelper { get; set; }
        [JsonPropertyName("users")]
        public ICollection<ApplicationUserHelper> ApplicationUsersHelper { get; set; }
    }

}
