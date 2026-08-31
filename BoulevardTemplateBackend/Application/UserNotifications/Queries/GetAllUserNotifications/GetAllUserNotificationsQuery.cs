using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Common.Extensions;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.Services;
using Application.Common.Interfaces.Services;
using Application.Common.Mappings;
using Application.Common.Models;
using Application.Utilities;
using Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Application.UserNotifications.Queries.GetAllUserNotifications
{
    public class GetAllUserNotificationsQuery : IRequest<PaginatedList<GetAllUserNotificationsDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public bool? IsRead { get; set; }
        public DateTimeOffset? From { get; set; }
        public DateTimeOffset? To { get; set; }
        public NotificationObjectTypes? ObjectType { get; set; }
        public string? ObjectId { get; set; }
        public string? Sorts { get; set; }
        public List<FilterCriteria> Filters { get; set; } = new();
    }

    public class GetAllUserNotificationsQueryHandler : IRequestHandler<GetAllUserNotificationsQuery, PaginatedList<GetAllUserNotificationsDto>>
    {
        private readonly ILogger<GetAllUserNotificationsQueryHandler> _logger;
        private readonly IMapper _mapper;
        private readonly IUser _user;
        private readonly IUserNotificationService _userNotificationService;

        public GetAllUserNotificationsQueryHandler(ILogger<GetAllUserNotificationsQueryHandler> logger,
                                                        IMapper mapper,
                                                        IUser user,
                                                        IUserNotificationService userNotificationService)
        {
            _logger = logger;
            _mapper = mapper;
            _user = user;
            _userNotificationService = userNotificationService;
        }

        public async Task<PaginatedList<GetAllUserNotificationsDto>> Handle(GetAllUserNotificationsQuery request, CancellationToken cancellationToken)
        {
            var notifications = _userNotificationService.GetAllUserNotificationsQueryable(_user.Id, request.IsRead);
            if (request.From != null)
            {
                notifications = notifications.Where(n => n.Created >= request.From);
            }
            if (request.To != null)
            {
                notifications = notifications.Where(n => n.Created <= request.To);
            }
            if (request.ObjectType != null)
            {
                notifications = notifications.Where(n => n.ObjectType == (int)request.ObjectType);
            }
            if (request.ObjectId != null)
            {
                notifications = notifications.Where(n => n.ObjectId == request.ObjectId);
            }
            var result = await notifications.ApplyFilters(request.Filters)
                .OrderBy(request.Sorts)
                .ProjectTo<GetAllUserNotificationsDto>(_mapper.ConfigurationProvider)
                .PaginatedListAsync(request.PageNumber, request.PageSize);

            return result;
        }
    }
}
