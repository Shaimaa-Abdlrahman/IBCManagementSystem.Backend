using System.Text.Json.Serialization;
using Application.Common.Models.Enums;
using Application.Common.Models.Identity;
using Application.Identity.HelperClasses;
using Domain.Enums;
using Newtonsoft.Json;


namespace Application.Common.Models.Identity
{
    public interface IApplicationUser
    {
        public string Id { get; set; }

        public string? UserName { get; set; }

        public string? Email { get; set; }

        public bool EmailConfirmed { get; set; }

        public string? PhoneNumber { get; set; }

        public bool PhoneNumberConfirmed { get; set; }

        public bool TwoFactorEnabled { get; set; }

        public DateTimeOffset? LockoutEnd { get; set; }

        public bool LockoutEnabled { get; set; }

        public int AccessFailedCount { get; set; }

        ////
        public bool IsActive { get; set; }
        public bool HasPhoto { get; set; }
        public JobRole JobRole { get; set; }
        public string FullName { get; set; }
        public string? PhotoUrl { get; set; }
        public string? TokenVersion { get; set; }


        public List<string>? NotificationGroupIds { get; set; }
        public List<string>? UserNotificationIds { get; set; }

        //public ICollection<IApplicationUserGroup> Groups { get; set; }
        //[JsonPropertyName("userGroups")]

        public ICollection<ApplicationGroupHelper> UserGroups { get; set; }
    }

}
