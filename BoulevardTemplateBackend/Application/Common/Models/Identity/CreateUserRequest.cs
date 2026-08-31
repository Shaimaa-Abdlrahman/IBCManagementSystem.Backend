using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.Assets;
using Application.Common.Models.Enums;
using Domain.Enums;

namespace Application.Common.Models.Identity
{
    public class CreateUserRequest
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? PhoneNumber { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public FileDto? Photo { get; set; }
        public JobRole JobRole { get; set; }
        public List<string> GroupIds { get; set; } = new List<string>();
        public List<string> NotificationGroupIds { get; set; } = new List<string>();
        public bool IsActive { get; set; }
    }
}
