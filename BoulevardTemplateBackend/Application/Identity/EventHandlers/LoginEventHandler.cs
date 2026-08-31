using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Common.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Domain.Events.Identity;
using Microsoft.Extensions.Logging;

namespace Application.Identity.EventHandlers
{
    public class LoginEventHandler : NotificationHandler<LoginEvent>
    {
        private readonly ILogger<LoginEventHandler> _logger;
        private readonly IUserActionService _userActionService;

        public LoginEventHandler(ILogger<LoginEventHandler> logger,
                                 IUserActionService userActionService)
        {
            _logger = logger;
            _userActionService = userActionService;
        }
        protected override async void Handle(LoginEvent notification)
        {
            await _userActionService.AddUserAction(UserActionType.Login, userId: notification.UserId);
        }
    }
}
