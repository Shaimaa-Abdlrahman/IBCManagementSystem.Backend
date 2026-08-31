using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Common.Interfaces.Services;
using Domain.Enums;
using Domain.Events.RestoreEvents;
using Microsoft.Extensions.Logging;

namespace Application.Versions.EventHandlers
{
    public class RestoreVersionEventHandler : INotificationHandler<RestoreEvent>
    {
        private readonly ILogger<RestoreVersionEventHandler> _logger;
        private readonly IUserActionService _userActionService;

        public RestoreVersionEventHandler(ILogger<RestoreVersionEventHandler> logger,
                                               IUserActionService userActionService)
        {
            _logger = logger;
            _userActionService = userActionService;
        }
        public async Task Handle(RestoreEvent notification, CancellationToken cancellationToken)
        {
            await HandleUserAction(notification);
        }

        private async Task HandleUserAction(RestoreEvent notification)
        {
            await _userActionService.AddUserAction(UserActionType.Restore, notification.EntityType, notification.ObjectId, notification.VersionId);
        }
    }
}
