using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Mongo
{
    /// <summary>
    /// Represent action(UserActionType), and will be saved in mongo db
    /// it is tracker to log user works
    /// </summary>
    public class UserActionMongo : MongoBaseAuditableEntity
    {
        public string UserId { get; set; } = null!;
        public int? EntityType { get; set; }
        public string? ObjectId { get; set; }
        public int UserActionType { get; set; }
        public string? VersionId { get; set; }

    }
}
