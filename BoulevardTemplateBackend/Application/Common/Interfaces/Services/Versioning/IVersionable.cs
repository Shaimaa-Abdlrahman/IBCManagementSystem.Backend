using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Utilities.Attributes;

namespace Application.Common.Interfaces.Services.Versioning
{
    public interface IVersionable
    {
        /// <summary>
        /// Important For Versioning
        /// </summary>
        [IgnoreVersioning]
        string UniqueIdentifier { get; set; }//Guid
    }
}
