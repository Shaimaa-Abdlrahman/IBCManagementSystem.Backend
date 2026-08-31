using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.IRepositories;
using Application.Identity.Commands.CreateUser;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Application.Identity.Commands.UpdateUserCommand
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        private readonly IApplicationGroupManager _applicationGroupManager;
        private readonly IIdentityService _identityService;
        private readonly ILogger<UpdateUserCommandValidator> _logger;
        private readonly INotificationGroupRepository _notificationGroupRepository;

        public UpdateUserCommandValidator(IApplicationGroupManager applicationGroupManager,
                                          IIdentityService identityService,
                                          ILogger<UpdateUserCommandValidator> logger,
                                          INotificationGroupRepository notificationGroupRepository)
        {
            _applicationGroupManager = applicationGroupManager;
            _identityService = identityService;
            _logger = logger;
            _notificationGroupRepository = notificationGroupRepository;

            RuleFor(u => u.UserId)
                .NotEmpty().WithMessage("User Id is required")
                .CustomAsync(async (name, context, cancellationToken) =>
                {
                    if (!await IsUserExisted(context.InstanceToValidate))
                    {
                        context.AddFailure("Update User", "User is not found");
                    }
                });

            RuleFor(u => u.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Email must be valid")
                .CustomAsync(async (name, context, cancellationToken) =>
                {
                    if (!await IsEmailAddressValid(context.InstanceToValidate))
                    {
                        context.AddFailure("Update User", "Email address is already existed");
                    }
                });

            RuleFor(u => u.FullName)
                .NotEmpty().WithMessage("Full Name is required");

            RuleFor(u => u.Photo)
                .CustomAsync(async (name, context, cancellationToken) =>
                {
                    if (!await ValidatePhoto(context.InstanceToValidate))
                    {
                        context.AddFailure("Update User", "Check Photo Options");
                    }
                });

            RuleFor(u => u.GroupIds)
                .NotEmpty().WithMessage("Group Ids are required")
                .CustomAsync(async (name, context, cancellationToken) =>
                {
                    if (!await AreGroupsExisted(context.InstanceToValidate))
                    {
                        context.AddFailure("Update User", "Some Groups Ids are not valid");
                    }
                });

            RuleFor(u => u.NotificationGroupIds)
                .CustomAsync(async (name, context, cancellationToken) =>
                {
                    if (!await AreNotificationGroupsExisted(context.InstanceToValidate))
                    {
                        context.AddFailure("Update User", "Some Notification Groups Ids are not valid");
                    }
                });
        }

        public async Task<bool> AreGroupsExisted(UpdateUserCommand command)
        {
            // if we will set the user with no groups, we pass this validation
            if (command.GroupIds.Count == 0)
            {
                return true;
            }
            foreach (string groupId in command.GroupIds)
            {
                var group = await _applicationGroupManager.FindByIdAsync(groupId);
                if (group is null)
                    return false;
            }
            return true;
        }
        public async Task<bool> IsEmailAddressValid(UpdateUserCommand command)
        {
            var user = await _identityService.GetUserByEmailAsync(command.Email);
            if (user != null && user.Id != command.UserId)
                return false;
            return true;
        }

        public async Task<bool> IsUserExisted(UpdateUserCommand command)
        {
            var user = await _identityService.GetUserByIdAsync(command.UserId);
            if (user == null)
                return false;
            return true;
        }

        public async Task<bool> AreNotificationGroupsExisted(UpdateUserCommand command)
        {
            foreach (var notificationGroupId in command.NotificationGroupIds)
            {
                var notificationGroup = await _notificationGroupRepository.GetByIdAsync(Guid.Parse(notificationGroupId));
                if (notificationGroup is null)
                    return false;
            }
            return true;
        }

        public async Task<bool> ValidatePhoto(UpdateUserCommand command)
        {
            if (command.DeletePhoto != null && command.Photo != null)
            {
                return await Task.FromResult(false);
            }
            return true;
        }
    }
}
