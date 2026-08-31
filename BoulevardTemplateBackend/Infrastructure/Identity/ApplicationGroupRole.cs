using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.Identity;

namespace Infrastructure.Identity
{
    public class ApplicationGroupRole : IApplicationGroupRole
    {
        public string Id { get; set; }
        public string ApplicationGroupId { get; set; } = null!;
        public string ApplicationRoleId { get; set; } = null!;
        //public ApplicationGroup ApplicationGroup { get; set; }

        public ApplicationGroupRole()
        {
            Id = Guid.NewGuid().ToString();
        }
    }
}
