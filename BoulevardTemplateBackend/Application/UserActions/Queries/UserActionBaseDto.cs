using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Application.UserActions.Queries
{
    public class UserActionBaseDto
    {
        public string Id { get; set; }
        public DateTimeOffset Created { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset? LastModified { get; set; }
        public string? LastModifiedBy { get; set; }
        public string UserId { get; set; } = null!;
        public int? EntityType { get; set; }
        public string? ObjectId { get; set; }
        public int UserActionType { get; set; }
        public string? VersionId { get; set; }
    }
}
