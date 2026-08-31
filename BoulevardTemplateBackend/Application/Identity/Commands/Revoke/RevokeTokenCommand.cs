using Application.Common.Interfaces.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Identity.Commands.Revoke
{
    public class RevokeTokenCommand : IRequest<bool>
    {
        public string RefreshToken { get; set; } = string.Empty;
    }
    public class RevokeTokenCommandHandler : IRequestHandler<RevokeTokenCommand, bool>
    {
        private readonly ILogger<RevokeTokenCommandHandler> _logger;
        private readonly IIdentityService _identityService;
        private readonly IUser _user;

        public RevokeTokenCommandHandler(ILogger<RevokeTokenCommandHandler> logger,
            IIdentityService identityService,
            IUser user)
        {
            _logger = logger;
            _identityService = identityService;
            _user = user;
        }
        public async Task<bool> Handle(RevokeTokenCommand request, CancellationToken cancellationToken)
        {
            var response = await _identityService.RevokeTokenAsync(request.RefreshToken);
            if (response == false)
                await _identityService.RevokeAllUserTokensAsync(_user.Id);//if RefreshToken is not used or exception has throwed

            return response;
        }
    }
}
