using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Common.Extensions;
using Application.Common.Interfaces.Services.Versioning;
using Application.Common.Models.Versioning;
using Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Application.Versions.Queries.GetVersion
{
    public class GetVersionQuery : IRequest<GetVersionDto>
    {
        public string VersionId { get; set; } = null!;
    }

    public class GetVersionQueryHandler : IRequestHandler<GetVersionQuery, GetVersionDto>
    {
        private readonly ILogger<GetVersionQueryHandler> _logger;
        private readonly IMapper _mapper;
        private readonly IVersioningService _versioningService;

        public GetVersionQueryHandler(ILogger<GetVersionQueryHandler> logger,
                                           IMapper mapper,
                                           IVersioningService versioningService)
        {
            _logger = logger;
            _mapper = mapper;
            _versioningService = versioningService;
        }
        public async Task<GetVersionDto> Handle(GetVersionQuery request, CancellationToken cancellationToken)
        {
            // get version and map it to dto
            var version = await _versioningService.GetById(request.VersionId);
            var versionDto = _mapper.Map<GetVersionDto>(version);
            // discuss the VersionEntityType to deserialize version's old and new entity from json to VersioningDTO type
            //switch (versionDto.VersionEntityType)
            //{


            //    case (int)VersionEntityType.Branch:
            //        versionDto.versioningDTOOld = versionDto.OldEntity != null ? versionDto.OldEntity.FromJson(typeof(BranchVersioningDTO)) : null!;
            //        versionDto.versioningDTONew = versionDto.NewEntity != null ? versionDto.NewEntity.FromJson(typeof(BranchVersioningDTO)) : null!;
            //        break;

            //    default:
            //        break;
            //}

            return versionDto;
        }
    }
}
