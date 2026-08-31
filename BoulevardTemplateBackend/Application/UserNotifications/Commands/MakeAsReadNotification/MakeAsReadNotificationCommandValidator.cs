using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Common.Interfaces.IRepositories;
using Application.Common.Interfaces.IRepositories.MongoDB;
using Application.Common.Interfaces.Services.Versioning;
using Microsoft.Extensions.Logging;

namespace Application.UserNotifications.Commands.MakeAsReadNotification
{
    public class MakeAsReadNotificationCommandValidator : AbstractValidator<MakeAsReadNotificationCommand>
    {
        private readonly ILogger<MakeAsReadNotificationCommandValidator> _logger;
        private readonly IMongoUserNotificationRepository _mongoUserNotificationRepository;

        public MakeAsReadNotificationCommandValidator(ILogger<MakeAsReadNotificationCommandValidator> logger,
                                                           IMongoUserNotificationRepository mongoUserNotificationRepository)
        {
            _logger = logger;
            _mongoUserNotificationRepository = mongoUserNotificationRepository;
            RuleFor(m => m.UserNotificationId)
                .NotEmpty().WithMessage("UserNotificationId must be passed")
                .CustomAsync(async (name, context, cancellationToken) =>
                {
                    if (!await IsUserNotificationExisted(context.InstanceToValidate))
                    {
                        context.AddFailure("Make As Read Notification", "Notification is not found!");
                    }
                });
        }

        public async Task<bool> IsUserNotificationExisted(MakeAsReadNotificationCommand command)
        {
            return await _mongoUserNotificationRepository.GetByIdAsync(command.UserNotificationId) != null;
        }
    }
}
