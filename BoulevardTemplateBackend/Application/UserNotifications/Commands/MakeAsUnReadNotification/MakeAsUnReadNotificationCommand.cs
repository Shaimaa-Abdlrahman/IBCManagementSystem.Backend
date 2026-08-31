using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Application.UserNotifications.Commands.MakeAsUnReadNotification
{
    public class MakeAsUnReadNotificationCommand : IRequest
    {
        public string UserNotificationId { get; set; } = null!;
    }

    public class MakeAsUnReadNotificationCommandHandler : IRequestHandler<MakeAsUnReadNotificationCommand>
    {
        private readonly ILogger<MakeAsUnReadNotificationCommandHandler> _logger;
        private readonly IUserNotificationService _userNotificationService;

        public MakeAsUnReadNotificationCommandHandler(ILogger<MakeAsUnReadNotificationCommandHandler> logger,
                                                           IUserNotificationService userNotificationService)
        {
            _logger = logger;
            _userNotificationService = userNotificationService;
        }

        public async Task Handle(MakeAsUnReadNotificationCommand request, CancellationToken cancellationToken)
        {
            await _userNotificationService.MakeAsUnReadNotification(request.UserNotificationId, cancellationToken);

        }
    }
}
