using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Application.Common.Models.Assets;
using Application.Common.Models.Identity;
using Microsoft.Extensions.Logging;

namespace Application.Identity.Commands.UpdateProfile
{
    public class UpdateProfileCommand : IRequest
    {
        public string UserId { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? PhoneNumber { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public FileDto? Photo { get; set; }
        public bool? DeletePhoto { get; set; }
    }

    public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand>
    {
        private readonly ILogger<UpdateProfileCommandHandler> _logger;
        private readonly IIdentityService _identityService;

        public UpdateProfileCommandHandler(ILogger<UpdateProfileCommandHandler> logger,
                                           IIdentityService identityService)
        {
            _logger = logger;
            _identityService = identityService;
        }

        public async Task Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
        {
            UpdateProfileRequest profileRequest = new UpdateProfileRequest
            {
                UserId = request.UserId,
                Email = request.Email,
                Photo = request.Photo,
                FullName = request.FullName,
                DeletePhoto = request.DeletePhoto,
                PhoneNumber = request.PhoneNumber,
            };
            var result = await _identityService.UpdateProfileAsync(profileRequest, cancellationToken);
        }
    }

}
