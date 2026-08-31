using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Common.Interfaces.Services;
using Application.Common.Interfaces.Services.Versioning;
using Microsoft.Extensions.Logging;

namespace Application.UserActions.Queries.GetUserAction
{
    public class GetMongoUserActionQueryValidator : AbstractValidator<GetMongoUserActionQuery>
    {
        private readonly ILogger<GetMongoUserActionQueryValidator> _logger;
        private readonly IUserActionService _userActionService;

        public GetMongoUserActionQueryValidator(ILogger<GetMongoUserActionQueryValidator> logger,
                                                IUserActionService userActionService)
        {
            _logger = logger;
            _userActionService = userActionService;

            RuleFor(ua => ua.UserActionId)
                .NotEmpty().WithMessage("User Action must have Id")
                .CustomAsync(async (name, context, cancellationToken) =>
                {
                    if (!await IsUserActionExisted(context.InstanceToValidate))
                    {
                        context.AddFailure("Get User Action", "User Action is not found");
                    }
                });
        }
        public async Task<bool> IsUserActionExisted(GetMongoUserActionQuery query)
        {
            return await _userActionService.GetById(query.UserActionId) != null;
        }
    }
}
