using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Models.Enums
{
    public enum JobRole
    {
        [Description("Admin")]
        Admin = 1,
        [Description("Seller")]
        Seller = 2,
        [Description("Buyer")]
        Buyer = 3
    }
}
