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
    public class UserNotificationGroupRepository : BaseRepository<UserNotificationGroup>, IUserNotificationGroupRepository
    {
        public UserNotificationGroupRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

    }
}
