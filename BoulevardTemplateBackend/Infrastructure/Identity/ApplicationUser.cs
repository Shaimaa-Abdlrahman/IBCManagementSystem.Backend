using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Application.Common.Models.Enums;
using Application.Common.Models.Identity;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;


namespace Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser, IApplicationUser
    {
        public bool HasPhoto { get; set; }
        public JobRole JobRole { get; set; }
        public string FullName { get; set; } = null!;

        [System.Text.Json.Serialization.JsonIgnore]
        public virtual ICollection<ApplicationGroup> Groups { get; set; } = new List<ApplicationGroup>();

        [NotMapped]
        public ICollection<Application.Identity.HelperClasses.ApplicationGroupHelper> UserGroups { get; set; } =
            new List<Application.Identity.HelperClasses.ApplicationGroupHelper>();

        public string? TokenVersion { get; set; }
        public List<string>? NotificationGroupIds { get; set; } = new List<string>();
        public List<string>? UserNotificationIds { get; set; } = new List<string>();
        public bool IsActive { get; set; } = true;
        public string? PhotoUrl { get; set; }
    }
}
