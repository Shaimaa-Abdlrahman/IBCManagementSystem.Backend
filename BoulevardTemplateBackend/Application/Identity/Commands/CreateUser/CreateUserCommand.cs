using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Application.Common.Models.Assets;
using Application.Common.Models.Enums;
using Application.Common.Models.Identity;
using Domain.Entities;
using Domain.Enums;
using Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Application.Identity.Commands.CreateUser
{
    public class CreateUserCommand : IRequest<LoginResponse>
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string FullName { get; set; } = null!;
        public FileDto? Photo { get; set; }
        public JobRole JobRole { get; set; }
        public List<string> GroupIds { get; set; } = new List<string>();
        public List<string> NotificationGroupIds { get; set; } = new List<string>();
        public bool IsActive { get; set; } = true;

        public class Mapping : Profile
        {
            public Mapping()
            {
                CreateMap<CreateUserCommand, CreateUserRequest>();
            }
        }
    }
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, LoginResponse>
    {
        private readonly IIdentityService _identityService;
        private readonly IApplicationGroupManager _applicationGroupManager;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateUserCommandHandler> _logger;

        public CreateUserCommandHandler(IIdentityService identityService,
                                        IApplicationGroupManager applicationGroupManager,
                                        IMapper mapper,
                                        ILogger<CreateUserCommandHandler> logger)
        {
            _identityService = identityService;
            _applicationGroupManager = applicationGroupManager;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<LoginResponse> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var createUserRequest = _mapper.Map<CreateUserRequest>(request);
            var result = await _identityService.CreateUserAsync(createUserRequest, cancellationToken);
            if (!result.Result.Succeeded)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Add user goes wrongly:");
                foreach (var error in result.Result.Errors)
                {
                    sb.AppendLine(error);
                }
                throw new Exception(sb.ToString());
            }
            var authenticateResponse = await _identityService.AuthenticateWithRefreshAsync(new AuthenticationRequest
            {
                Email = request.Email,
                Password = request.Password
            });
            LoginResponse response = new LoginResponse
            {
                Token = authenticateResponse.Token,
                RefreshToken = authenticateResponse.RefreshToken,
            };
            return response;
        }
    }
}
