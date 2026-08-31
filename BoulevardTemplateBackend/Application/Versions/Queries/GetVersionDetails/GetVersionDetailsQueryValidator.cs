using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Common.Interfaces.Services.Versioning;
using Microsoft.Extensions.Logging;

namespace Application.Versions.Queries.GetVersionDetails
{
    public class GetVersionDetailsQueryValidator : AbstractValidator<GetVersionDetailsQuery>
    {
        private readonly ILogger<GetVersionDetailsQueryValidator> _logger;
        private readonly IVersioningService _versioningService;

        public GetVersionDetailsQueryValidator(ILogger<GetVersionDetailsQueryValidator> logger,
                                               IVersioningService versioningService)
        {
            _logger = logger;
            _versioningService = versioningService;
            RuleFor(v => v.VersionId)
                .NotEmpty().WithMessage("Id Must be passed")
                .CustomAsync(async (name, context, cancellationToken) =>
                {
                    if (!await IsVersionExisted(context.InstanceToValidate))
                    {
                        context.AddFailure("Get Version", "Version is not found");
                    }
                });
        }

        public async Task<bool> IsVersionExisted(GetVersionDetailsQuery query)
        {
            return await _versioningService.GetById(query.VersionId) != null;
        }
    }
}
