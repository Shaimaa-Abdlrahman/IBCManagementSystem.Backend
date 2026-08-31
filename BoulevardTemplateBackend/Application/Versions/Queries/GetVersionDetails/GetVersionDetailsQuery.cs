using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Common.Interfaces.Services.Versioning;
using Application.Common.Models.MongoModels;
using Microsoft.Extensions.Logging;

namespace Application.Versions.Queries.GetVersionDetails
{
    public class GetVersionDetailsQuery : IRequest<GetVersionDetailsDto>
    {
        public string VersionId { get; set; } = null!;
    }

    public class GetVersionDetailsQueryHandler : IRequestHandler<GetVersionDetailsQuery, GetVersionDetailsDto>
    {
        private readonly ILogger<GetVersionDetailsQueryHandler> _logger;
        private readonly IMapper _mapper;
        private readonly IVersioningService _versioningService;

        public GetVersionDetailsQueryHandler(ILogger<GetVersionDetailsQueryHandler> logger,
                                             IMapper mapper,
                                             IVersioningService versioningService)
        {
            _logger = logger;
            _mapper = mapper;
            _versioningService = versioningService;
        }
        public async Task<GetVersionDetailsDto> Handle(GetVersionDetailsQuery request, CancellationToken cancellationToken)
        {
            var details = await _versioningService.GetVersionDetails(request.VersionId);
            var mapDetails = _mapper.Map<List<VersionDetailModel>>(details);
            var result = new GetVersionDetailsDto
            {
                VersionId = request.VersionId,
                Details = mapDetails
            };
            return result;
        }
    }
}
