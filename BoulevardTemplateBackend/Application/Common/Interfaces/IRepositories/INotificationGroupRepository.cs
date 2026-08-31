using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using static System.Formats.Asn1.AsnWriter;

namespace Application.Common.Interfaces.IRepositories
{
    public interface INotificationGroupRepository : IRepositoryAsync<NotificationGroup>
    {
        public Task<NotificationGroup> GetWithNotificationsByIdAsync(Guid notificationGroupId);
    }
}
