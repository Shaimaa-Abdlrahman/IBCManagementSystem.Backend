using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Extensions;
using Application.Common.Interfaces.Services.Versioning;
using Application.Common.Mappings;
using Application.Common.Models;
using Application.Utilities;
using Domain.Enums;
using Microsoft.Extensions.Logging;
using MongoDB.Driver.Linq;

namespace Application.Versions.Queries.GetVersionsWithPagination
{
    public class GetVersionsWithPaginationQuery : IRequest<PaginatedList<GetVersionsWithPaginationDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public DateTimeOffset? From { get; set; }
        public DateTimeOffset? To { get; set; }
        public VersionEntityType? EntityType { get; set; } = null!;
        public string? UserId { get; set; } = null!;
        public string? Sorts { get; set; }
        public List<FilterCriteria> Filters { get; set; } = new();
    }

    public class GetVersionsWithPaginationQueryHandler : IRequestHandler<GetVersionsWithPaginationQuery, PaginatedList<GetVersionsWithPaginationDto>>
    {
        private readonly ILogger<GetVersionsWithPaginationQueryHandler> _logger;
        private readonly IMapper _mapper;
        private readonly IVersioningService _versioningService;

        public GetVersionsWithPaginationQueryHandler(ILogger<GetVersionsWithPaginationQueryHandler> logger,
                                                          IMapper mapper,
                                                          IVersioningService versioningService)
        {
            _logger = logger;
            _mapper = mapper;
            _versioningService = versioningService;
        }
        public async Task<PaginatedList<GetVersionsWithPaginationDto>> Handle(GetVersionsWithPaginationQuery request, CancellationToken cancellationToken)
        {
            var versions = _versioningService.GetAll();
            if (request.From != null)
            {
                versions = versions.Where(v => v.Created >= request.From);
            }
            if (request.To != null)
            {
                versions = versions.Where(v => v.Created <= request.To);
            }
            if (request.EntityType != null)
            {
                versions = versions.Where(v => v.VersionEntityType == (int)request.EntityType);
            }
            if (request.UserId != null)
            {
                versions = versions.Where(v => v.CreatedBy == request.UserId);
            }

            var result = await versions.ApplyFilters(request.Filters)
                .OrderBy(request.Sorts)
                .ProjectTo<GetVersionsWithPaginationDto>(_mapper.ConfigurationProvider)
                .PaginatedListAsync(request.PageNumber, request.PageSize);

            //var x = versions.OrderBy(v => v.EntityType);
            //var y = x.ProjectTo<GetMongoVersionsWithPaginationDto>(_mapper.ConfigurationProvider);
            //var z = await y.PaginatedListAsync(request.PageNumber, request.PageSize);

            return result;
        }
    }
}
