using Application.Common.Interfaces.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Identity.Commands.ForgotPassword
{
    public class ForgotPasswordCommand : IRequest<bool>
    {
        public string Email { get; set; }
    }

    public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, bool>
    {
        private readonly IIdentityService _identityService;

        public ForgotPasswordCommandHandler(ILogger<ForgotPasswordCommandHandler> logger,
                                            IIdentityService identityService)
        {
            _identityService = identityService;
        }
        public async Task<bool> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var resetUrlBase = "dcipp://reset-password";//Change url 
            var res = await _identityService.ForgotPasswordAsync(request.Email, resetUrlBase);
            return res;
        }
    }
}
