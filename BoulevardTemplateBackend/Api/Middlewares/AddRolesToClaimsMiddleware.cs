using System.Security.Claims;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace Api.Middlewares
{
    public class AddRolesToClaimsMiddleware
    {
        private readonly RequestDelegate _next;

        public AddRolesToClaimsMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, UserManager<ApplicationUser> userManager)
        {
            if (context.User.Identity is not null && context.User.Identity.IsAuthenticated)
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(userId))
                {
                    var user = await userManager.FindByIdAsync(userId);
                    if (user != null)
                    {
                        var roles = await userManager.GetRolesAsync(user);
                        var claimsIdentity = context.User.Identity as ClaimsIdentity;

                        if (claimsIdentity != null)
                        {
                            foreach (var role in roles)
                            {
                                claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, role));
                            }
                        }
                    }
                }
            }

            await _next(context);
        }
    }
}
