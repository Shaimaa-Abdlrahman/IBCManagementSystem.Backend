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
    public class NotificationGroupDetailRepository : BaseRepository<NotificationGroupDetail>, INotificationGroupDetailRepository
    {
        public NotificationGroupDetailRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

    }
}
