using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Services.Versioning;
using Application.Utilities.Attributes;

namespace Application.Common.Models.Versioning
{
    [Versioned]

    public class CountryVersioningDTO : EntityDTO, IVersionable
    {
        //public Guid Id { get; set; } // from EntityDTO and it has [IgnoreVersioning] attribute
        public string UniqueIdentifier { get; set; } = null!;// from IVersionable and it has [IgnoreVersioning] attribute
        public string Name { get; set; } = null!;
        public string? Code { get; set; }
        public string? FlagPath { get; set; } = null!;
        public string? TimeZoneId { get; set; } = null!;
    }

}
