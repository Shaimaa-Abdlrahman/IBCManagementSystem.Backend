using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.MongoModels;

namespace Application.Versions.Queries.GetVersionDetails
{
    public class GetVersionDetailsDto
    {
        public string VersionId { get; set; } = null!;
        public List<VersionDetailModel> Details { get; set; } = new List<VersionDetailModel>();
    }
}
