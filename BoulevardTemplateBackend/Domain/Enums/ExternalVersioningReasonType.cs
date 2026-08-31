using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum ExternalVersioningReasonType
    {
        Replacement,
        Sieving,
        Store,
        [Description("Customer Group")]
        CustomerGroup
    }
}
