using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Common.Extensions;
using Application.Common.Interfaces.Services;
using Application.Common.Mappings;
using Application.Common.Models;
using Application.Utilities;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Application.UserActions.Queries.GetUserActionsWithPagination
{
    public class GetUserActionsWithPaginationQuery : IRequest<PaginatedList<GetUserActionsWithPaginationDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        // filters
        public DateTimeOffset? From { get; set; }
        public DateTimeOffset? To { get; set; }
        public string? UserId { get; set; } = null!;
        public UserActionEntityType? EntityType { get; set; }
        public UserActionType? UserActionType { get; set; }
        public string? ObjectId { get; set; }
        public string? Sorts { get; set; }
        public List<FilterCriteria> Filters { get; set; } = new();


    }

    public class GetUserActionsWithPaginationQueryHandler : IRequestHandler<GetUserActionsWithPaginationQuery, PaginatedList<GetUserActionsWithPaginationDto>>
    {
        private readonly ILogger<GetUserActionsWithPaginationQueryHandler> _logger;
        private readonly IMapper _mapper;
        private readonly IUserActionService _userActionService;

        public GetUserActionsWithPaginationQueryHandler(ILogger<GetUserActionsWithPaginationQueryHandler> logger,
                                                        IMapper mapper,
                                                        IUserActionService userActionService)
        {
            _logger = logger;
            _mapper = mapper;
            _userActionService = userActionService;
        }
        public async Task<PaginatedList<GetUserActionsWithPaginationDto>> Handle(GetUserActionsWithPaginationQuery request, CancellationToken cancellationToken)
        {
            var userActions = _userActionService.GetAll();
            if (request.From != null)
            {
                userActions = userActions.Where(v => v.Created >= request.From);
            }
            if (request.To != null)
            {
                userActions = userActions.Where(v => v.Created <= request.To);
            }
            if (request.UserId != null)
            {
                userActions = userActions.Where(v => v.UserId == request.UserId);
            }
            if (request.EntityType != null)
            {
                userActions = userActions.Where(v => v.EntityType == (int)request.EntityType);
            }
            if (request.UserActionType != null)
            {
                userActions = userActions.Where(v => v.UserActionType == (int)request.UserActionType);
            }
            if (request.ObjectId != null)
            {
                userActions = userActions.Where(v => v.ObjectId == request.ObjectId);
            }

            var result = await userActions.ApplyFilters(request.Filters)
                .OrderBy(request.Sorts)
                .ProjectTo<GetUserActionsWithPaginationDto>(_mapper.ConfigurationProvider)
                .PaginatedListAsync(request.PageNumber, request.PageSize);

            return result;
        }
    }
}
