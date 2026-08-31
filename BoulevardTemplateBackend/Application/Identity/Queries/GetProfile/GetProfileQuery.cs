using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.IRepositories;
using Application.Common.Interfaces.Services;
using Application.Common.Models.Identity;
using Application.Utilities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Identity.Queries.GetProfile
{
    public class GetProfileQuery : IRequest<ProfileDto>
    {
        public string UserId { get; set; } = null!;
    }

    public class GetProfileQueryHandler : IRequestHandler<GetProfileQuery, ProfileDto>
    {
        private readonly ILogger<GetProfileQueryHandler> _logger;
        private readonly IMapper _mapper;
        private readonly IIdentityService _identityService;
        private readonly IPermissionService _permissionService;

        public GetProfileQueryHandler(ILogger<GetProfileQueryHandler> logger,
                                      IMapper mapper,
                                      IIdentityService identityService,
                                      IPermissionService permissionService)
        {
            _logger = logger;
            _mapper = mapper;
            _identityService = identityService;
            _permissionService = permissionService;
        }

        public async Task<ProfileDto> Handle(GetProfileQuery request, CancellationToken cancellationToken)
        {

            //Add No Permission Entity Here
            var user = await _identityService.GetUserByIdAsync(request.UserId);
            var profile = _mapper.Map<ProfileDto>(user);
            var roles = await _identityService.GetUserRoles(request.UserId);
            var permissions = _permissionService.ConvertRolesToPermissions(roles);
            profile.Permissions = permissions;


            //Add To Permissions Here
            return profile;
        }
    }

}
