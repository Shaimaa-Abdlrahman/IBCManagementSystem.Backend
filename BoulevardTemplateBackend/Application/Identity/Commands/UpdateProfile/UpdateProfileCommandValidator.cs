using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.IRepositories;
using Microsoft.Extensions.Logging;

namespace Application.Identity.Commands.UpdateProfile
{
    public class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
    {
        private readonly ILogger<UpdateProfileCommandValidator> _logger;
        private readonly ILanguageRepository _languageRepository;
        private readonly ICountryRepository _countryRepository;
        private readonly IIdentityService _identityService;

        public UpdateProfileCommandValidator(ILogger<UpdateProfileCommandValidator> logger,
                                             ILanguageRepository languageRepository,
                                             ICountryRepository countryRepository,
                                             IIdentityService identityService)
        {
            _logger = logger;
            _languageRepository = languageRepository;
            _countryRepository = countryRepository;
            _identityService = identityService;


            RuleFor(u => u.FullName)
                .NotEmpty().WithMessage("Full Name is required");


            RuleFor(u => u.UserId)
                .NotEmpty().WithMessage("User Id is required")
                .CustomAsync(async (name, context, cancellationToken) =>
                {
                    if (!await IsUserExisted(context.InstanceToValidate))
                    {
                        context.AddFailure("Update Profile", "User is not found");
                    }
                });

            RuleFor(u => u.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Email must be valid")
                .CustomAsync(async (name, context, cancellationToken) =>
                {
                    if (!await IsEmailAddressValid(context.InstanceToValidate))
                    {
                        context.AddFailure("Update Profile", "Email address is already existed");
                    }
                });

            RuleFor(u => u.Photo)
                .CustomAsync(async (name, context, cancellationToken) =>
                {
                    if (!await ValidatePhoto(context.InstanceToValidate))
                    {
                        context.AddFailure("Update Profile", "Check Photo Options");
                    }
                });

        }

        public async Task<bool> IsUserExisted(UpdateProfileCommand command)
        {
            var user = await _identityService.GetUserByIdAsync(command.UserId);
            if (user == null)
                return false;
            return true;
        }

        public async Task<bool> IsEmailAddressValid(UpdateProfileCommand command)
        {
            var user = await _identityService.GetUserByEmailAsync(command.Email);
            if (user != null && user.Id != command.UserId)
                return false;
            return true;
        }

        public async Task<bool> ValidatePhoto(UpdateProfileCommand command)
        {
            if (command.DeletePhoto != null && command.Photo != null)
            {
                return await Task.FromResult(false);
            }
            return true;
        }
    }
}
