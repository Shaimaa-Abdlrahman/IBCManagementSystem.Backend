using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.IRepositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class NotificationRepository : BaseRepository<Notification>, INotificationRepository
    {
        public NotificationRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<Guid> GetIdByNameAsync(string notificationName)
        {
            var notification = await DbContext.Notifications
                .SingleOrDefaultAsync(n => n.Name == notificationName);
            return notification.Id;
        }
    }
}
