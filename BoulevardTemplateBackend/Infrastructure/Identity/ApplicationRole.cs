using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.Identity;
using Application.Identity.HelperClasses;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity
{
    public class ApplicationRole : IdentityRole, IApplicationRole
    {
        public ApplicationRole()
        {

        }

        /// <summary>
        /// That description field used as friendly name 
        /// </summary>
        public string Description { get; set; } = null!;
        public virtual ICollection<ApplicationGroup> Groups { get; set; } = new List<ApplicationGroup>();
        [NotMapped]
        public ICollection<ApplicationGroupHelper> GroupRoles { get; set; } = new List<ApplicationGroupHelper>();

        public override string ToString()
        {
            return this.Name!;
        }
    }
}
