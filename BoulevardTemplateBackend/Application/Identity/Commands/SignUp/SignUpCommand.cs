using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Application.Common.Models.Enums;
using Application.Common.Models.Identity;
using Microsoft.Extensions.Logging;

namespace Application.Identity.Commands.SignUp
{
    public class SignUpCommand : IRequest<LoginResponse>
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string ConfirmedPassword { get; set; } = null!;
        public Guid CountryId { get; set; }
        public Guid LanguageId { get; set; }

    }

    public class SignUpCommandHandler : IRequestHandler<SignUpCommand, LoginResponse>
    {
        private readonly ILogger<SignUpCommandHandler> _logger;
        private readonly IIdentityService _identityService;
        private readonly IApplicationGroupManager _applicationGroupManager;

        public SignUpCommandHandler(ILogger<SignUpCommandHandler> logger,
                                    IIdentityService identityService,
                                    IApplicationGroupManager applicationGroupManager)
        {
            _logger = logger;
            _identityService = identityService;
            _applicationGroupManager = applicationGroupManager;
        }

        public async Task<LoginResponse> Handle(SignUpCommand request, CancellationToken cancellationToken)
        {
            // get Normal User Group to set normal permission to user
            var permissionGroup = await _applicationGroupManager.GetAllGroups().SingleOrDefaultAsync(g => g.Name == "Normal User Group");
            if (permissionGroup == null)
                throw new Exception("Normal User Group dosn't existed");

            CreateUserRequest createUserRequest = new CreateUserRequest
            {
                Email = request.Email,
                Password = request.Password,
                PhoneNumber = "",
                FullName = request.Email,

                //JobRole = JobRole.User,
                GroupIds = [permissionGroup.Id],
            };
            var result = await _identityService.CreateUserAsync(createUserRequest, cancellationToken);
            if (!result.Result.Succeeded)
            {
                //StringBuilder sb = new StringBuilder();
                //sb.AppendLine("Add user goes wrongly:");
                //foreach (var error in result.Result.Errors)
                //{
                //    sb.AppendLine(error);
                //}
                throw new Exception();
            }
            var authenticateResponse = await _identityService.AuthenticateWithRefreshAsync(new AuthenticationRequest
            {
                Email = request.Email,
                Password = request.Password
            });

            LoginResponse response = new LoginResponse
            {
                Token = authenticateResponse.Token,
                RefreshToken = authenticateResponse.RefreshToken
            };
            return response;
        }
    }
}
