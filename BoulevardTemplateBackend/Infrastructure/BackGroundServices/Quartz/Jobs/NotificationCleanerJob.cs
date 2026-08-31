using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Db;
using Application.Common.Interfaces.IRepositories;
using Application.Common.Interfaces.Services;
using Application.Common.Interfaces.Services.Versioning;
using Castle.Core.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Infrastructure.BackGroundServices.Quartz.Jobs
{
    public class NotificationCleanerJob : IJob // this responsible for connecting to DB and clean user notifications
    {
        private readonly ILogger<NotificationCleanerJob> _logger;
        private readonly IUserNotificationService _userNotificationService;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private int NumberOfDayBefore = 30;// default value is one month
        public NotificationCleanerJob(ILogger<NotificationCleanerJob> logger,
                                      IUserNotificationService userNotificationService,
                                      IUnitOfWorkAsync unitOfWork)
        {
            _logger = logger;
            _userNotificationService = userNotificationService;
            _unitOfWork = unitOfWork;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                // dataMap is dictionary has values passed from IJobDetail witch joined to this IJob
                JobDataMap dataMap = context.JobDetail.JobDataMap;
                var isThereValue = dataMap.TryGetIntValue("numberOfDayBefore", out int temp);
                if (isThereValue)
                {
                    NumberOfDayBefore = temp;
                }
                var notifications = await _userNotificationService.GetAllUserNotifications();
                var notificationsIdsToDelete = notifications
                    .Where(n => n.NotificationDate < DateTime.UtcNow.AddDays(-NumberOfDayBefore) && n.IsRead)
                    .Select(n => n._id)
                    .ToList();

                await _userNotificationService.DeleteRangeUserNotifications(notificationsIdsToDelete);
                CancellationToken c = default;
                await _unitOfWork.SaveChangesAsync(c);
                await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }

        }
    }
}
