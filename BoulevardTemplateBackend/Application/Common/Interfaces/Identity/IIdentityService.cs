using Application.Common.Models;
using Application.Common.Models.Identity;
using Application.Identity.Commands.ResetMyPasswordCommand;
using Domain.Enums;
using Domain.Enums;

namespace Application.Common.Interfaces.Identity
{
    public interface IIdentityService
    {

        IQueryable<IApplicationUser> GetAllUsers();
        IQueryable<IApplicationUser> GetAllUsersWithUserGroups(string operation, string value);
        Task<string?> GetUserNameAsync(string userId);
        Task<IApplicationUser?> GetUserByIdAsync(string userId);
        Task<IApplicationUser?> GetUserByEmailAsync(string email);

        Task<bool> IsInRoleAsync(string userId, string role);

        Task<bool> AuthorizeAsync(string userId, string policyName);

        Task<(Result Result, string UserId)> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken);
        Task<RegistrationResponse> RegisterAsync(RegistrationAppRequest request);
        Task<Result> DeleteUserAsync(string userId, CancellationToken cancellationToken);
        Task<Result> UpdateUserAsync(UpdateUserRequest request, CancellationToken cancellationToken);
        Task<AuthenticationResponse> AuthenticateAsync(AuthenticationRequest request);
        Task<AuthenticationResponse> ResetPasswordAsync(string userId, string newPassword);
        Task<Result> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken);

        Task<List<string>> GetUserRoles(string userId);

        List<string> GetUsersIdsBySearchText(string searchText);
        Task<IEnumerable<IApplicationUser>> GetAllUsersWithUserGroups();

        //RefreshToken Func
        Task<AuthenticationResponse> AuthenticateWithRefreshAsync(AuthenticationRequest request);
        Task<AuthenticationResponse> RefreshTokenAsync(string refreshToken);
        Task<bool> RevokeTokenAsync(string refreshToken);
        Task<bool> RevokeAllUserTokensAsync(string userId);
        Task<bool> ForgotPasswordAsync(string email, string resetUrlBase);

    }
}
