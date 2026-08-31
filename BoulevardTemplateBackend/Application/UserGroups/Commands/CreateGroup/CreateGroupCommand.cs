using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces.Identity;
using Application.Common.Models.Identity;
using Application.Common.Models.Identity.Events.UserGroupEvents;
using Application.Identity.Commands.Login;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Application.UserGroups.Commands.CreateGroup
{
    public class CreateGroupCommand : IRequest<string>
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public List<string> RolesIds { get; set; }

    }

    public class CreateGroupCommandHandler : IRequestHandler<CreateGroupCommand, string>
    {
        private readonly IApplicationGroupManager _applicationGroupManager;
        private readonly ILogger<CreateGroupCommandHandler> _logger;
        private readonly IMediator _mediator;

        public CreateGroupCommandHandler(IApplicationGroupManager applicationGroupManager,
                                         ILogger<CreateGroupCommandHandler> logger,
                                         IMediator mediator)
        {
            _applicationGroupManager = applicationGroupManager;
            _logger = logger;
            _mediator = mediator;
        }

        public async Task<string> Handle(CreateGroupCommand request, CancellationToken cancellationToken)
        {
            var groupToAddInfo = new CreateGroupRequest
            {
                Name = request.Name,
                Description = request.Description
            };
            var idAdded = await _applicationGroupManager.CreateGroupAsync(groupToAddInfo);
            var group = await _applicationGroupManager.FindByIdAsync(idAdded);
            if (group != null)
            {
                await _applicationGroupManager.SetGroupRolesByRolesIdsAsync(idAdded, request.RolesIds.ToArray());
                groupToAddInfo.GroupId = idAdded;
                CreateUserGroupEvent groupEvent = new CreateUserGroupEvent(groupToAddInfo);
                await _mediator.Publish(groupEvent);
                return idAdded;
            }
            else
                throw new Exception("Group dosn't created succssesfuly");

        }
    }


}
