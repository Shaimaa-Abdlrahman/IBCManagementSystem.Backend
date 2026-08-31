using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Events.Identity
{
    public class LoginEvent : BaseEvent
    {
        public LoginEvent(string userId)
        {
            UserId = userId;
        }
        public string UserId { get; }
    }
}
