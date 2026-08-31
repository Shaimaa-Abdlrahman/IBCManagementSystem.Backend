using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Models.Identity
{
    public class JwtSettings
    {
        public string Key { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public double AccessTokenExpiryMinutes { get; set; }  // جديد: 60 دقيقة
        public double RefreshTokenExpiryDays { get; set; }     // جديد: 7 أيام
        public double DurationInMinutes { get; set; }
    }
}
