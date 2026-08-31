using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Extensions;
using Application.Common.Interfaces.IRepositories;
using Application.Common.Mappings;
using Application.Common.Models;
using Application.NotificationGroups.Queries.GetNotificationGroup;
using Application.Utilities;
using Microsoft.Extensions.Logging;

namespace Application.NotificationGroups.Queries.GetNotificationGroupsWithPagination
{
    public class GetNotificationGroupsWithPaginationQuery : IRequest<PaginatedList<GetNotificationGroupsWithPaginationDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SearchText { get; set; }
        public string? Sort { get; set; }
        public List<FilterCriteria> Filters { get; set; } = new();
    }

    public class GetNotificationGroupsWithPaginationQueryHandler : IRequestHandler<GetNotificationGroupsWithPaginationQuery, PaginatedList<GetNotificationGroupsWithPaginationDto>>
    {
        private readonly ILogger<GetNotificationGroupsWithPaginationQueryHandler> _logger;
        private readonly IMapper _mapper;
        private readonly INotificationGroupRepository _notificationGroupRepository;

        public GetNotificationGroupsWithPaginationQueryHandler(ILogger<GetNotificationGroupsWithPaginationQueryHandler> logger,
                                                               IMapper mapper,
                                                               INotificationGroupRepository notificationGroupRepository)
        {
            _logger = logger;
            _mapper = mapper;
            _notificationGroupRepository = notificationGroupRepository;
        }

        public async Task<PaginatedList<GetNotificationGroupsWithPaginationDto>> Handle(GetNotificationGroupsWithPaginationQuery request, CancellationToken cancellationToken)
        {
            var notificationGroups = _notificationGroupRepository.GetAll();
            if (!string.IsNullOrWhiteSpace(request.SearchText))
                notificationGroups = notificationGroups.Where(x => x.Name.ToLower().Contains(request.SearchText.ToLower()));

            var result = await notificationGroups
                .ProjectTo<GetNotificationGroupsWithPaginationDto>(_mapper.ConfigurationProvider)
                .ApplyFilters(request.Filters)
                .OrderBy(request.Sort)
                .PaginatedListAsync(request.PageNumber, request.PageSize);

            return result;
        }
    }
}
