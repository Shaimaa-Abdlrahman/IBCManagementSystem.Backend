using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Application.Common.Models.Assets;
using Application.Common.Models.Enums;
using Application.Common.Models.Identity;
using Application.Identity.Commands.ResetPasswordByAdminCommand;
using Domain.Enums;
using Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Application.Identity.Commands.UpdateUserCommand
{
    public class UpdateUserCommand : IRequest
    {
        public string UserId { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? PhoneNumber { get; set; } = null!;
        public JobRole JobRole { get; set; }
        public FileDto? Photo { get; set; }
        public bool? DeletePhoto { get; set; }
        public List<string> GroupIds { get; set; } = new List<string>();
        public List<string> NotificationGroupIds { get; set; } = new List<string>();
        public bool IsActive { get; set; } = true;

    }

    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand>
    {
        private readonly IIdentityService _identityService;
        private readonly IApplicationGroupManager _applicationGroupManager;
        private readonly ILogger<UpdateUserCommandHandler> _logger;

        public UpdateUserCommandHandler(IIdentityService identityService,
                                        IApplicationGroupManager applicationGroupManager,
                                        ILogger<UpdateUserCommandHandler> logger)
        {
            _identityService = identityService;
            _applicationGroupManager = applicationGroupManager;
            _logger = logger;
        }
        public async Task Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            //var user = await _identityService.GetUserByIdAsync(request.UserId);
            UpdateUserRequest userRequest = new UpdateUserRequest
            {
                UserId = request.UserId,
                Email = request.Email,
                FullName = request.FullName,
                Photo = request.Photo,
                PhoneNumber = request.PhoneNumber,
                JobRole = request.JobRole,
                GroupIds = request.GroupIds,
                NotificationGroupIds = request.NotificationGroupIds,
                DeletePhoto = request.DeletePhoto,
                IsActive = request.IsActive,
            };
            var result = await _identityService.UpdateUserAsync(userRequest, cancellationToken);
        }
    }
}
