using System.Net.Http.Headers;
using Application.Common.Extensions;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.IRepositories;
using Application.Common.Mappings;
using Application.Common.Models;
using Application.Common.Models.Identity;
using Application.Identity.Queries.GetUser;
using Application.Utilities;
using Microsoft.Extensions.Logging;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Application.Identity.Queries.GetUsersWithPagination
{
    public class GetUsersWithPaginationQuery : IRequest<PaginatedList<GetUsersWithPaginationDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SearchText { get; init; }
        public List<FilterCriteria> Filters { get; set; } = new();
        public string? Sort { get; set; }
    }

    public class GetUsersWithPaginationQueryHandler : IRequestHandler<GetUsersWithPaginationQuery, PaginatedList<GetUsersWithPaginationDto>>
    {
        private readonly IApplicationGroupManager _applicationGroupManager;
        private readonly IIdentityService _identityService;
        private readonly ILogger<GetUsersWithPaginationQueryHandler> _logger;
        private readonly IMapper _mapper;

        public GetUsersWithPaginationQueryHandler(IApplicationGroupManager applicationGroupManager,
                                                  IIdentityService identityService,
                                                  ILogger<GetUsersWithPaginationQueryHandler> logger,
                                                  IMapper mapper)
        {
            _applicationGroupManager = applicationGroupManager;
            _identityService = identityService;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<PaginatedList<GetUsersWithPaginationDto>> Handle(GetUsersWithPaginationQuery request, CancellationToken cancellationToken)
        {
            try
            {
                // we handle one userGroupsNames Filter but method GetAllUsersWithUserGroups can be improved to handle more than one
                List<FilterCriteria> FiltersListWithoutUserGroups = new List<FilterCriteria>();
                List<FilterCriteria> FiltersListUserGroups = new List<FilterCriteria>();
                request.Filters.ForEach(FiltersListWithoutUserGroups.Add);
                foreach (var item in request.Filters)
                {
                    if (item.FieldName == "userGroupsNames")
                    {
                        FiltersListWithoutUserGroups.RemoveAll(f => f.FieldName == item.FieldName);
                        FiltersListUserGroups.Add(item);
                    }
                }
                IQueryable<IApplicationUser> users;

                if (FiltersListUserGroups.Any())
                {
                    users = _identityService.GetAllUsersWithUserGroups(FiltersListUserGroups.First().Operation, FiltersListUserGroups.First().Value);
                }
                else
                {
                    users = _identityService.GetAllUsers();
                }

                if (!string.IsNullOrWhiteSpace(request.SearchText))
                    users = users.Where(u => u.FullName.ToLower().Contains(request.SearchText.ToLower()) || u.Email.ToLower().Contains(request.SearchText.ToLower()));

                //var test = await users.ToListAsync();

                var result = await users
                    .ProjectTo<GetUsersWithPaginationDto>(_mapper.ConfigurationProvider)
                    .ApplyFilters(FiltersListWithoutUserGroups)
                    .OrderBy(request.Sort)
                    .PaginatedListAsync(request.PageNumber, request.PageSize);
                foreach (var user in result.Items)
                {
                    //Get Groups and fill them
                    await new UserMethodsHelper(_applicationGroupManager).FillProfileApplicationGroup(user.Id, user);
                }
                return result;
            }
            catch (Exception e)
            {
                throw;
            }

        }
    }

}
