using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Common.Interfaces.Services;
using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Application.UserNotifications.Commands.MakeAsReadNotification
{
    public class MakeAsReadNotificationCommand : IRequest
    {
        public string UserNotificationId { get; set; } = null!;
    }
    public class MakeAsReadNotificationCommandHandler : IRequestHandler<MakeAsReadNotificationCommand>
    {
        private readonly ILogger<MakeAsReadNotificationCommandHandler> _logger;
        private readonly IUserNotificationService _userNotificationService;

        public MakeAsReadNotificationCommandHandler(ILogger<MakeAsReadNotificationCommandHandler> logger,
                                                         IUserNotificationService userNotificationService)
        {
            _logger = logger;
            _userNotificationService = userNotificationService;
        }

        public async Task Handle(MakeAsReadNotificationCommand request, CancellationToken cancellationToken)
        {
            await _userNotificationService.MakeAsReadNotification(request.UserNotificationId, cancellationToken);
        }
    }
}
