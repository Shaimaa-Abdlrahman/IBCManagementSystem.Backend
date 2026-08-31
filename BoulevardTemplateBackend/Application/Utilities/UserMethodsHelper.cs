using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Application.Common.Models.Identity;
using Application.Identity.HelperClasses;
using Application.Identity.Queries.GetUsersWithPagination;

namespace Application.Utilities
{
    public class UserMethodsHelper
    {
        private readonly IApplicationGroupManager _applicationGroupManager;
        private readonly IIdentityService _identityService;

        public UserMethodsHelper(IApplicationGroupManager applicationGroupManager)
        {
            _applicationGroupManager = applicationGroupManager;
        }

        public UserMethodsHelper(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public async Task FillApplicationGroupHelper(string userId, IApplicationUser user)
        {
            var groups = await _applicationGroupManager.GetUserGroupsAsync(userId);
            foreach (var group in groups)
            {
                var applicationGroupHelper = new ApplicationGroupHelper
                {
                    Id = group.Id,
                    Name = group.Name,
                    Description = group.Description,
                };
                user.UserGroups.Add(applicationGroupHelper);
            }
        }
        public async Task FillProfileApplicationGroup(string userId, GetUsersWithPaginationDto dto)
        {
            var groups = await _applicationGroupManager.GetUserGroupsAsync(userId);
            foreach (var group in groups)
            {
                dto.UserGroupsIds.Add(group.Id);
                dto.UserGroupsNames.Add(group.Name);
            }
        }
        public async Task<List<string>> ApplyUser(string operation, string value)
        {
            List<string> result = new List<string>();
            IApplicationUser user;
            List<IApplicationUser> users;
            switch (operation.ToLower())
            {
                case "equals":
                    user = await _identityService.GetAllUsers().FirstOrDefaultAsync(u => u.FullName == value);
                    result.Add(user.Id);
                    break;
                case "notequals":
                    users = await _identityService.GetAllUsers().Where(u => u.FullName != value).ToListAsync();
                    result.AddRange(users.Select(u => u.Id));
                    break;
                case "contains":
                    users = await _identityService.GetAllUsers().Where(u => u.FullName.Contains(value)).ToListAsync();
                    result.AddRange(users.Select(u => u.Id));
                    break;
                case "notcontains":
                    users = await _identityService.GetAllUsers().Where(u => !u.FullName.Contains(value)).ToListAsync();
                    result.AddRange(users.Select(u => u.Id));
                    break;
                case "startswith":
                    users = await _identityService.GetAllUsers().Where(u => u.FullName.StartsWith(value)).ToListAsync();
                    result.AddRange(users.Select(u => u.Id));
                    break;
                case "endswith":
                    users = await _identityService.GetAllUsers().Where(u => u.FullName.EndsWith(value)).ToListAsync();
                    result.AddRange(users.Select(u => u.Id));
                    break;
                default:
                    break;
            }
            return result;
        }

    }
}
