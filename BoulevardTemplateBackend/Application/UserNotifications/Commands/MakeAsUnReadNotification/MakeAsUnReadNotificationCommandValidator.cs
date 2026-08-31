using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.IRepositories.MongoDB;
using Microsoft.Extensions.Logging;

namespace Application.UserNotifications.Commands.MakeAsUnReadNotification
{
    public class MakeAsUnReadNotificationCommandValidator : AbstractValidator<MakeAsUnReadNotificationCommand>
    {
        private readonly ILogger<MakeAsUnReadNotificationCommandValidator> _logger;
        private readonly IMongoUserNotificationRepository _mongoUserNotificationRepository;

        public MakeAsUnReadNotificationCommandValidator(ILogger<MakeAsUnReadNotificationCommandValidator> logger,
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
                        context.AddFailure("Make As UnRead Notification", "Notification is not found!");
                    }
                });
        }

        public async Task<bool> IsUserNotificationExisted(MakeAsUnReadNotificationCommand command)
        {
            return await _mongoUserNotificationRepository.GetByIdAsync(command.UserNotificationId) != null;
        }
    }
}
