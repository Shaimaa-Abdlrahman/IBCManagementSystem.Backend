using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Microsoft.Extensions.Logging;

namespace Application.Identity.Queries.GetProfile
{
    public class GetProfileQueryValidator : AbstractValidator<GetProfileQuery>
    {
        private readonly ILogger<GetProfileQueryValidator> _logger;
        private readonly IIdentityService _identityService;

        public GetProfileQueryValidator(ILogger<GetProfileQueryValidator> logger,
                                        IIdentityService identityService)
        {
            _logger = logger;
            _identityService = identityService;

            RuleFor(u => u.UserId)
                .NotEmpty().WithMessage("User Id must passed")
                .CustomAsync(async (name, context, cancellationToken) =>
                {
                    if (!await IsUserExisted(context.InstanceToValidate))
                    {
                        context.AddFailure("Get Profile", "User isn't found");
                    }
                });
        }

        public async Task<bool> IsUserExisted(GetProfileQuery query)
        {
            // Check if user is null
            var user = await _identityService.GetUserByIdAsync(query.UserId);
            if (user is null)
                return false;
            return true;

        }
    }
}
