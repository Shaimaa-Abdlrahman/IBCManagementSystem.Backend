using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.Enums;
using Application.Identity.HelperClasses;

namespace Application.Identity.Queries.GetUsersWithPagination
{
    public class UserBaseDto
    {
        public string Id { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? PhotoUrl { get; set; }
        public JobRole JobRole { get; set; }

    }
}
