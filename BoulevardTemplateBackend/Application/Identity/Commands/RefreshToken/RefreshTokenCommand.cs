using Application.Common.Interfaces.Identity;
using Application.Common.Models.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Identity.Commands.RefreshToken
{
    public class RefreshTokenCommand : IRequest<AuthenticationResponse>
    {
        public string RefreshToken { get; set; } = string.Empty;
    }
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthenticationResponse>
    {
        private readonly ILogger<RefreshTokenCommandHandler> _logger;
        private readonly IIdentityService _identityService;
        public RefreshTokenCommandHandler(ILogger<RefreshTokenCommandHandler> logger,
            IIdentityService identityService)
        {
            _logger = logger;
            _identityService = identityService;
        }
        public async Task<AuthenticationResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _identityService.RefreshTokenAsync(request.RefreshToken);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
