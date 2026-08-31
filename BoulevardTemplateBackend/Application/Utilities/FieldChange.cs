using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Application.Utilities
{
    public class FieldChange
    {
        public string UniqueIdentifier { get; set; } = null!;
        public object OldValue { get; set; } = null!;
        public object NewValue { get; set; } = null!;
        public VersionChangeType ChangeType { get; set; }
    }
}
