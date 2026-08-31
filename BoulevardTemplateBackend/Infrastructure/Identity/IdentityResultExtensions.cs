using Application.Common.Models;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity
{
    public static class IdentityResultExtensions
    {
        public static Result ToApplicationResult(this IdentityResult result, bool? needNewToken = false)
        {
            return result.Succeeded
                ? Result.Success(needNewToken)
                : Result.Failure(result.Errors.Select(e => e.Description));
        }
    }
}
