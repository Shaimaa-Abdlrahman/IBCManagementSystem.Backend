using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Common.Interfaces.Services.Versioning;
using Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Application.Versions.Commands.RestoreVersion
{
    public class RestoreVersionCommandValidator : AbstractValidator<RestoreVersionCommand>
    {
        private readonly ILogger<RestoreVersionCommandValidator> _logger;
        private readonly IVersioningService _versioningService;

        public RestoreVersionCommandValidator(ILogger<RestoreVersionCommandValidator> logger,
                                                   IVersioningService versioningService)
        {
            _logger = logger;
            _versioningService = versioningService;

            RuleFor(v => v.VersionId)
                .NotEmpty().WithMessage("Version must have Id")
                .CustomAsync(async (name, context, cancellationToken) =>
                {
                    if (!await IsVersionExisted(context.InstanceToValidate))
                    {
                        context.AddFailure("Restore Version", "Version is not found");
                    }
                });
        }
        public async Task<bool> IsVersionExisted(RestoreVersionCommand command)
        {
            var x = await _versioningService.GetById(command.VersionId) != null;
            return x;
        }
    }
}
