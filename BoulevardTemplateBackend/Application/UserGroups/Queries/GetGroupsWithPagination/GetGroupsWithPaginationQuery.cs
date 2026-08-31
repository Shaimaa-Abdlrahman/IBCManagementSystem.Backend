using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Extensions;
using Application.Common.Interfaces.Identity;
using Application.Common.Mappings;
using Application.Common.Models;
using Application.Common.Models.Identity;
using Application.UserGroups.Queries.GetGroup;
using Application.Utilities;
using Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UserGroups.Queries.GetGroupsWithPagination
{
    public class GetGroupsWithPaginationQuery : IRequest<PaginatedList<GetGroupsWithPaginationDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SearchText { get; set; }
        public string? Sort { get; set; }
        public List<FilterCriteria> Filters { get; set; } = new();

    }

    public class GetGroupsWithPaginationQueryHandler : IRequestHandler<GetGroupsWithPaginationQuery, PaginatedList<GetGroupsWithPaginationDto>>
    {
        private readonly IApplicationGroupManager _applicationGroupManager;
        private readonly ILogger<GetGroupsWithPaginationQueryHandler> _logger;
        private readonly IMapper _mapper;

        public GetGroupsWithPaginationQueryHandler(IApplicationGroupManager applicationGroupManager, ILogger<GetGroupsWithPaginationQueryHandler> logger, IMapper mapper)
        {
            _applicationGroupManager = applicationGroupManager;
            _logger = logger;
            _mapper = mapper;
        }
        public async Task<PaginatedList<GetGroupsWithPaginationDto>> Handle(GetGroupsWithPaginationQuery request, CancellationToken cancellationToken)
        {
            var groups = _applicationGroupManager.GetAllGroups();
            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                groups = groups.Where(p => p.Name.ToLower().Contains(request.SearchText.ToLower()));
            }

            var result = await groups
                .ProjectTo<GetGroupsWithPaginationDto>(_mapper.ConfigurationProvider)
                .ApplyFilters(request.Filters)
                .OrderBy(request.Sort)
                .PaginatedListAsync(request.PageNumber, request.PageSize);

            //foreach (var group in result.Items)
            //{
            //    await new GroupMethodsHelper(_applicationGroupManager).FillApplicationUsersHelper(group.Id, group);
            //    await new GroupMethodsHelper(_applicationGroupManager).FillApplicationRolesHelper(group.Id, group);
            //}

            return result;
        }
    }
}
