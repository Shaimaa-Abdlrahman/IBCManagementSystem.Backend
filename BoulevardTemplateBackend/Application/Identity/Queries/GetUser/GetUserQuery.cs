using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.IRepositories;
using Application.Common.Mappings;
using Application.Common.Models.Identity;
using Application.Identity.Commands.UpdateUserCommand;
using Application.Utilities;
using Microsoft.Extensions.Logging;

namespace Application.Identity.Queries.GetUser
{
    public class GetUserQuery : IRequest<GetUserDto>
    {
        public string userId { get; set; } = null!;
    }
    public class GetUserQueryHandler : IRequestHandler<GetUserQuery, GetUserDto>
    {
        private readonly IApplicationGroupManager _applicationGroupManager;
        private readonly IIdentityService _identityService;
        private readonly ILogger<GetUserQueryHandler> _logger;
        private readonly IMapper _mapper;

        public GetUserQueryHandler(IApplicationGroupManager applicationGroupManager,
                                    IIdentityService identityService,
                                    ILogger<GetUserQueryHandler> logger,
                                    IMapper mapper)
        {
            _applicationGroupManager = applicationGroupManager;
            _identityService = identityService;
            _logger = logger;
            _mapper = mapper;
        }
        public async Task<GetUserDto> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {

            var user = await _identityService.GetUserByIdAsync(request.userId);
            await new UserMethodsHelper(_applicationGroupManager).FillApplicationGroupHelper(user.Id, user);
            var res = _mapper.Map<GetUserDto>(user);
            res.GroupIds = user.UserGroups.Select(g => g.Id).ToList();
            return res;
        }
    }
}
