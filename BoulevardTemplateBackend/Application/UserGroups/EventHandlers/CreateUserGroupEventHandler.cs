using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Common.Interfaces.Services;
using Application.Common.Interfaces.Services;
using Application.Common.Models.Identity.Events.UserGroupEvents;
using Application.Utilities;
using Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Application.UserGroups.EventHandlers
{
    public class CreateUserGroupEventHandler : INotificationHandler<CreateUserGroupEvent>
    {
        public CreateUserGroupEventHandler(ILogger<CreateUserGroupEventHandler> logger,
                                           INotificationService notificationService,
                                           IUserNotificationService userNotificationService)
        {

        }
        public async Task Handle(CreateUserGroupEvent notification, CancellationToken cancellationToken)
        {
            await HandleNotification(notification, cancellationToken);
        }

        private async Task HandleNotification(CreateUserGroupEvent notification, CancellationToken cancellationToken, List<string> specificNotifiedUsers = null)
        {
            /*
            // check notification.IsVersionedCommand to determine if notification is from end user or restore prosses, and push it
            (string NotificationMessage, List<string> UsersIsd) signalRMessage;
            string notificationConsistent;

            StringBuilder messageBuilder = new StringBuilder("User Group : ");
            messageBuilder.Append(notification.GroupRequest.Name);
           if (!notification.IsVersionedCommand)// case of normal create
            {
                notificationConsistent = NotificationConsistent.FeedbackTypes.Add;
                messageBuilder.Append(" has been added 🎉🎉");
            }
            else// case of restore create
            {
                notificationConsistent = NotificationConsistent.FeedbackTypes.Restore;
                messageBuilder.Append(" has been restored");
            }

            signalRMessage = await _userNotificationService.Push(NotificationObjectTypes.FeedbackType, notification.FeedbackType.Id,
                                                                 notificationConsistent, notificationMessage: messageBuilder.ToString(),
                                                                 cancellationToken, specificNotifiedUsers);

            // Send notification by SignalR
            if (signalRMessage.UsersIsd.Any())
                await _notificationService.SendNotification(message: signalRMessage.NotificationMessage, signalRMessage.UsersIsd);
        */
        }
    }
}
