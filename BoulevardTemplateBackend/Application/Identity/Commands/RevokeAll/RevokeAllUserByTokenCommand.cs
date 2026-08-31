using Application.Common.Interfaces.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Identity.Commands.RevokeAll
{
    public class RevokeAllUserByTokenCommand : IRequest<bool>
    {
        public string UserId { get; set; } = string.Empty;
    }
    public class RevokeAllUserByTokenCommandHandler : IRequestHandler<RevokeAllUserByTokenCommand, bool>
    {
        private readonly ILogger<RevokeAllUserByTokenCommandHandler> _logger;
        private readonly IIdentityService _identityService;

        public RevokeAllUserByTokenCommandHandler(ILogger<RevokeAllUserByTokenCommandHandler> logger,
            IIdentityService identityService)
        {
            _logger = logger;
            _identityService = identityService;
        }
        public async Task<bool> Handle(RevokeAllUserByTokenCommand request, CancellationToken cancellationToken)
        {
            var response = await _identityService.RevokeAllUserTokensAsync(request.UserId);
            return response;
        }
    }
}
