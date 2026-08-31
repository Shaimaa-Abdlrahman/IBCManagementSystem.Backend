using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

namespace Application.UserActions.Queries.GetUserActionsWithPagination
{
    public class GetUserActionsWithPaginationQueryValidator : AbstractValidator<GetUserActionsWithPaginationQuery>
    {
        private readonly ILogger<GetUserActionsWithPaginationQueryValidator> _logger;

        public GetUserActionsWithPaginationQueryValidator(ILogger<GetUserActionsWithPaginationQueryValidator> logger)
        {
            _logger = logger;
            RuleFor(x => x.PageNumber)
                  .GreaterThanOrEqualTo(1).WithMessage("PageNumber at least greater than or equal to 1.");

            RuleFor(x => x.PageSize)
                    .GreaterThanOrEqualTo(-1).WithMessage("PageSize at least greater than or equal to 1.");
        }
    }
}
