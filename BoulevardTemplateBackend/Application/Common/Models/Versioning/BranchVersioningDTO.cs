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

    public class BranchVersioningDTO : EntityDTO, IVersionable
    {/*
        //public Guid Id { get; set; } // from EntityDTO and it has [IgnoreVersioning] attribute
        public string UniqueIdentifier { get; set; } = null!;// from IVersionable and it has [IgnoreVersioning] attribute
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string ParentBranchId { get; set; } = null!;
        public string ParentBranchName { get; set; } = null!;
        public string ParentBranchCode { get; set; } = null!;
    }*/
        public string UniqueIdentifier { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    }
}
