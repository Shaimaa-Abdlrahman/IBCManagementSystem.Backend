using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Services.Versioning;
using Application.Common.Models.AssistantModels.Users;
using Application.Utilities.Attributes;

namespace Application.Common.Models.Versioning
{
    [Versioned]

    public class GeographicalGroupVersioningDTO : EntityDTO, IVersionable
    {
        /*
        //public Guid Id { get; set; } // from EntityDTO and it has [IgnoreVersioning] attribute
        public string UniqueIdentifier { get; set; } = null!;// from IVersionable and it has [IgnoreVersioning] attribute
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string? GeographicalRegion { get; set; } = null!;
        public int? PriceTerm { get; set; }
        public JoinedUserInfo MainSalesUser { get; set; } = null!;
        public string BranchId { get; set; } = null!;
        public string BranchName { get; set; } = null!;
        [EmbeddedList]
        public List<JoinedUserInfo> SalesUsers { get; set; } = new List<JoinedUserInfo>();
    }
        */
        public string UniqueIdentifier { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    }
}
