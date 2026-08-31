using System.Security.Claims;
using Application.Common.Interfaces.Identity;

namespace Api.Services
{
    /// <summary>
    /// this service to catch the user 
    /// </summary>
    public class CurrentUser : IUser
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUser(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        //public string? Id => _httpContextAccessor.HttpContext?.User?.FindFirstValue("user_id");
        public string? Id => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.SerialNumber);
    }
}
