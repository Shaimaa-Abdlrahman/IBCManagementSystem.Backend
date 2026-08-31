using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.Assets;
using Application.Common.Models.Enums;
using Domain.Enums;
using Domain.Enums;

namespace Application.Common.Models.Identity
{
    public class UpdateUserRequest
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public FileDto? Photo { get; set; }
        public bool? DeletePhoto { get; set; }
        public JobRole JobRole { get; set; }
        public List<string> GroupIds { get; set; } = new List<string>();
        public List<string> NotificationGroupIds { get; set; } = new List<string>();
        public bool IsActive { get; set; }

    }
}
