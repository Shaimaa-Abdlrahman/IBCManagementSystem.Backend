using System.ComponentModel.DataAnnotations;
using Application.Common.Interfaces.Identity;
using Application.Common.Models.Identity;
using Application.Identity.Commands.DeleteUser;
using Application.Utilities;
using Domain.Events.Identity;
using Microsoft.Extensions.Logging;

namespace Application.Identity.Commands.Login
{
    [RetryPolicy(RetryCount = 5, SleepDuration = 900)]
    public class LoginCommand : IRequest<LoginResponse>
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
    {
        private readonly IIdentityService _identityService;
        private readonly ILogger<LoginCommandHandler> _logger;
        private readonly IMediator _mediator;

        public LoginCommandHandler(IIdentityService identityService,
                                   ILogger<LoginCommandHandler> logger,
                                   IMediator mediator)
        {
            _identityService = identityService;
            _logger = logger;
            _mediator = mediator;
        }

        public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var result = await _identityService.AuthenticateWithRefreshAsync(new AuthenticationRequest
            {
                Email = request.Email,
                Password = request.Password
            });
            if (result != null && result.Token != null)
            {
                LoginEvent loginEvent = new LoginEvent(result.Id);
                await _mediator.Publish(loginEvent);
            }
            LoginResponse response = new LoginResponse
            {
                Token = result!.Token!,
                RefreshToken = result!.RefreshToken!
            };

            return response;
        }
    }

}
