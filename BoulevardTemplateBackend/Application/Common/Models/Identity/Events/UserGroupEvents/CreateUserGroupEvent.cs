using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Models.Identity.Events.UserGroupEvents
{
    public class CreateUserGroupEvent : INotification
    {
        public CreateUserGroupEvent(CreateGroupRequest groupRequest)
        {

            GroupRequest = groupRequest;

        }
        public CreateGroupRequest GroupRequest { get; set; }
    }
}
