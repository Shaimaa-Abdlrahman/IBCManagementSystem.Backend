using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Common.Interfaces.Services.Versioning;
using Application.Common.Interfaces.Services.Versioning.IRestoreVersion;
using Domain.Enums;
using Domain.Events.RestoreEvents;
using Microsoft.Extensions.Logging;

namespace Application.Versions.Commands.RestoreVersion
{
    public class RestoreVersionCommand : IRequest
    {
        public string VersionId { get; set; }
    }

    public class RestoreMongoVersionCommandHandler : IRequestHandler<RestoreVersionCommand>
    {
        private readonly ILogger<RestoreMongoVersionCommandHandler> _logger;
        private readonly IVersioningService _versioningService;
        private readonly IBranchRestoreVersion _branchRestoreVersion;
        private readonly IMediator _mediator;

        public RestoreMongoVersionCommandHandler(ILogger<RestoreMongoVersionCommandHandler> logger,
                                                 IVersioningService versioningService,
                                                 IBranchRestoreVersion branchRestoreVersion,
                                                 IMediator mediator)
        {
            _logger = logger;
            _versioningService = versioningService;
            _branchRestoreVersion = branchRestoreVersion;
            _mediator = mediator;
        }
        public async Task Handle(RestoreVersionCommand request, CancellationToken cancellationToken)
        {
            RestoreEvent restoreEvent = new RestoreEvent();// prepare event of restore process
            restoreEvent.VersionId = request.VersionId;
            var version = await _versioningService.GetById(request.VersionId);
            restoreEvent.ObjectId = version.AggregatorEntityUniqueIdentifier;
            // discuss the type of version

            //switch (version.VersionEntityType)
            //{

            //    case (int)VersionEntityType.Branch:
            //        await _branchRestoreVersion.RestoreVersionAsync(version);
            //        restoreEvent.EntityType = UserActionEntityType.Branch;
            //        break;

            //    default:
            //        // Handle the default case if necessary
            //        break;

            //}
            await _mediator.Publish(restoreEvent);

        }
    }
}
