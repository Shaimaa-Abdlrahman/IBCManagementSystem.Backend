
using Application.Common.Exceptions;
using Application.Common.Interfaces.Assets;
using Application.Common.Interfaces.Db;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.IRepositories;
using Application.Common.Interfaces.Services;
using Application.Common.Models;
using Application.Common.Models.Enums;
using Application.Common.Models.Identity;
using Application.Identity.Commands.ResetMyPasswordCommand;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Data.Common;
using System.Diagnostics.Metrics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;
using static Lucene.Net.Util.Fst.Util;

namespace Infrastructure.Identity
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserClaimsPrincipalFactory<ApplicationUser> _userClaimsPrincipalFactory;
        private readonly IOptions<JwtSettings> _jwtSettings1;
        private readonly IAuthorizationService _authorizationService;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IApplicationGroupManager _applicationGroupManager;
        private readonly IFileService _fileService;
        private readonly INotificationGroupRepository _notificationGroupRepository;
        private readonly IUserNotificationGroupRepository _userNotificationGroupRepository;
        private readonly IUnitOfWorkAsync _unitOfWork;
        private readonly CleanArchitectureIdentityDbContext _context;
        private readonly ILogger<IdentityService> _logger;
        private readonly IMemoryCache _cache;
        private readonly IEmailService _emailService;
        private readonly JwtSettings _jwtSettings;

        public IdentityService(UserManager<ApplicationUser> userManager,
                               IUserClaimsPrincipalFactory<ApplicationUser> userClaimsPrincipalFactory,
                               IOptions<JwtSettings> jwtSettings,
                               IAuthorizationService authorizationService,
                               SignInManager<ApplicationUser> signInManager,
                               IApplicationGroupManager applicationGroupManager,
                               IFileService fileService,
                               INotificationGroupRepository notificationGroupRepository,
                               IUserNotificationGroupRepository userNotificationGroupRepository,
                               IUnitOfWorkAsync unitOfWork,
                               CleanArchitectureIdentityDbContext dbContext,
                               ILogger<IdentityService> logger,
                               IMemoryCache cache,
                               IEmailService emailService
            )
        {
            _userManager = userManager;
            _userClaimsPrincipalFactory = userClaimsPrincipalFactory;
            _jwtSettings1 = jwtSettings;
            _authorizationService = authorizationService;
            _jwtSettings = jwtSettings.Value;
            _signInManager = signInManager;
            _applicationGroupManager = applicationGroupManager;
            _fileService = fileService;
            _notificationGroupRepository = notificationGroupRepository;
            _userNotificationGroupRepository = userNotificationGroupRepository;
            _unitOfWork = unitOfWork;
            _context = dbContext;
            _logger = logger;
            _cache = cache;
            _emailService = emailService;
        }

        public async Task<(Result Result, string UserId)> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken)
        {
            // Add User
            //JobRole jobRole = request.JobRole ?? JobRole.None;
            var user = new ApplicationUser
            {
                Email = request.Email,
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber,
                JobRole = request.JobRole,
                PhotoUrl = request.Photo != null ? await _fileService.UploadFileAsync(request.Photo) : null,
                HasPhoto = request.Photo != null ? true : false,
                NotificationGroupIds = request.NotificationGroupIds,
                TokenVersion = Guid.NewGuid().ToString(),
                IsActive = request.IsActive,
                UserName = request.Email
            };
            var addUserResponse = await _userManager.CreateAsync(user, request.Password);
            if (!addUserResponse.Succeeded)
            {
                return (addUserResponse.ToApplicationResult(), "");
            }
            //Join User With Groups
            await _applicationGroupManager.SetUserGroupsAsync(user.Id, request.GroupIds.ToArray());

            //Join User With Notification Groups
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                foreach (var notificationGroupId in request.NotificationGroupIds)
                {
                    var notificationGroup = await _notificationGroupRepository.GetByIdAsync(Guid.Parse(notificationGroupId));
                    UserNotificationGroup userNotificationGroup = new UserNotificationGroup
                    {
                        NotificationGroup = notificationGroup,
                        UserId = user.Id
                    };
                    await _userNotificationGroupRepository.AddAsync(userNotificationGroup);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }
                await _unitOfWork.CommitAsync();
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }


            return (IdentityResult.Success.ToApplicationResult(), user.Id);
        }


        public async Task<bool> IsInRoleAsync(string userId, string role)
        {
            var user = _userManager.Users.SingleOrDefault(u => u.Id == userId);

            return user != null && await _userManager.IsInRoleAsync(user, role);
        }



        public async Task<bool> AuthorizeAsync(string userId, string policyName)
        {
            var user = _userManager.Users.SingleOrDefault(u => u.Id == userId);

            if (user == null)
            {
                return false;
            }

            var principal = await _userClaimsPrincipalFactory.CreateAsync(user);

            var result = await _authorizationService.AuthorizeAsync(principal, policyName);

            return result.Succeeded;
        }

        public async Task<Result> DeleteUserAsync(string userId, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(userId);

            var result = await _userManager.DeleteAsync(user!);
            // Delete user notification groups of the user
            if (result.Succeeded)
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();
                    var userNotificationGroups = await _userNotificationGroupRepository.GetAllAsTracking()
                        .Where(un => un.UserId == userId)
                        .ToListAsync();
                    foreach (var userNotificationGroup in userNotificationGroups)
                    {
                        //var userNotificationGroupToDelete = await _userNotificationGroupRepository.GetByIdAsync(userNotificationGroupId);
                        await _userNotificationGroupRepository.DeleteAsync(userNotificationGroup);
                        await _unitOfWork.SaveChangesAsync(cancellationToken);
                    }
                    await _unitOfWork.CommitAsync();
                }
                catch
                {
                    await _unitOfWork.RollbackAsync();
                    throw;
                }
            }

            return result.ToApplicationResult();
        }


        public async Task<AuthenticationResponse> AuthenticateAsync(AuthenticationRequest request)//deprecated => we use AuthenticateWithRefreshAsync now
        {
            /* test successful
            Random rnd = new Random();
            var testRandomNum = rnd.Next(1,100);
            switch (testRandomNum)
            {
                case < 20: 
                    throw new Exception("DB exception");

                case >= 20 and < 40 :
                    throw new Exception("server exception");

                case >= 40 and < 90:
                    throw new Exception("something exception");
                default:
                    try
                    {
                        var user = await _userManager.FindByEmailAsync(request.Email);

                        if (user == null)
                        {
                            throw new Exception($"User with {request.Email} not found.");
                        }

                        //var result = await _signInManager.PasswordSignInAsync(user.UserName!, request.Password, false, lockoutOnFailure: false);
                        var result = await _signInManager.PasswordSignInAsync(user!, request.Password, false, lockoutOnFailure: false);

                        if (!result.Succeeded)
                        {
                            throw new Exception($"Credentials for '{request.Email} aren't valid'.");
                        }

                        JwtSecurityToken jwtSecurityToken = await GenerateToken(user);

                        AuthenticationResponse response = new AuthenticationResponse
                        {
                            Id = user.Id,
                            Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                            Email = user.Email!,
                            //UserName = user.UserName!
                        };

                        return response;
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }

            }*/

            try
            {
                var user = await _userManager.FindByEmailAsync(request.Email);

                if (user == null)
                {
                    throw new Exception($"User with {request.Email} not found.");
                }

                //var result = await _signInManager.PasswordSignInAsync(user.UserName!, request.Password, false, lockoutOnFailure: false);
                var result = await _signInManager.PasswordSignInAsync(user!, request.Password, false, lockoutOnFailure: false);

                if (!result.Succeeded)
                {
                    throw new Exception($"Credentials for '{request.Email} aren't valid'.");
                }
                if (string.IsNullOrWhiteSpace(user.TokenVersion))
                    user.TokenVersion = Guid.NewGuid().ToString();
                await _userManager.UpdateAsync(user);

                JwtSecurityToken jwtSecurityToken = await GenerateToken(user);

                AuthenticationResponse response = new AuthenticationResponse
                {
                    Id = user.Id,
                    Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                    Email = user.Email!,
                    //UserName = user.UserName!
                };

                return response;
            }
            catch (Exception ex)
            {
                throw;

                //throw new Exception("canNotLogin");
            }
        }

        public async Task<AuthenticationResponse> AuthenticateWithRefreshAsync(AuthenticationRequest request)
        {
            // 🔒 منع Timing Attack: تأخير عشوائي
            await Task.Delay(Random.Shared.Next(100, 500));

            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
                throw new Exception($"Invalid credentials.");

            // 🔒 التحقق من Lockout
            if (await _userManager.IsLockedOutAsync(user))
            {
                var lockoutEnd = await _userManager.GetLockoutEndDateAsync(user);
                throw new Exception($"Account is locked. Try again after {lockoutEnd?.LocalDateTime}");
            }


            var result = await _signInManager.PasswordSignInAsync(user, request.Password, false, lockoutOnFailure: true);
            if (!result.Succeeded)
            {
                if (result.IsLockedOut)
                {
                    _logger.LogWarning($"Account locked for user: {user.Email} after multiple failures");
                }
                throw new Exception("Invalid credentials"); // رسالة عامة
            }
            // ✅ نجاح - إعادة تعيين عدادات المحاولات
            await _userManager.ResetAccessFailedCountAsync(user);

            // تحديث TokenVersion
            if (string.IsNullOrWhiteSpace(user.TokenVersion))
            {
                user.TokenVersion = Guid.NewGuid().ToString();
                await _userManager.UpdateAsync(user);
            }

            var (accessToken, refreshToken) = await GenerateTokensAsync(user);

            return new AuthenticationResponse
            {
                Id = user.Id,
                Email = user.Email!,
                Token = accessToken,
                RefreshToken = refreshToken
            };
        }

        public async Task<RegistrationResponse> RegisterAsync(RegistrationAppRequest request)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);

            if (existingUser != null)
            {
                throw new Exception($"Email '{request.Email}' already exists.");
            }

            var user = new ApplicationUser
            {
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (result.Succeeded)
            {
                return new RegistrationResponse() { UserId = user.Id };
            }
            else
            {
                throw new Exception($"{result.Errors}");
            }

        }

        public IQueryable<IApplicationUser> GetAllUsers()
        {
            var users = _userManager.Users.AsQueryable();
            return users;
        }

        public IQueryable<IApplicationUser> GetAllUsersWithUserGroups(string operation, string value)
        {
            // this function take operation param, but it always "contains" here cause it filter on list prop
            IQueryable<IApplicationUser> users;
            switch (operation.ToLower())
            {
                case "equals":
                    users = _userManager.Users.Include(u => u.Groups)
               .Where(u => u.Groups.Any(g => g.Name == value))
               .AsQueryable();
                    return users;

                case "notequals":
                    users = _userManager.Users.Include(u => u.Groups)
                .Where(u => !u.Groups.Any(g => g.Name == value))
                .AsQueryable();
                    return users;

                case "contains":
                    users = _userManager.Users.Include(u => u.Groups)
               .Where(u => u.Groups.Any(g => g.Name == value))
               .AsQueryable();
                    return users;

                case "notcontains":
                    users = _userManager.Users.Include(u => u.Groups)
               .Where(u => !u.Groups.Any(g => g.Name == value))
               .AsQueryable();
                    return users;

                case "startswith":
                    users = _userManager.Users.Include(u => u.Groups)
               .Where(u => u.Groups.Any(g => g.Name.StartsWith(value)))
               .AsQueryable();
                    return users;
                case "endswith":
                    users = _userManager.Users.Include(u => u.Groups)
               .Where(u => u.Groups.Any(g => g.Name.EndsWith(value)))
               .AsQueryable();
                    return users;

                default:
                    return _userManager.Users.AsQueryable();
            }
        }

        public async Task<IEnumerable<IApplicationUser>> GetAllUsersWithUserGroups()
        {
            var users = await _userManager.Users.Include(u => u.Groups)
                .ToListAsync();
            return users;
        }
        public async Task<string?> GetUserNameAsync(string userId)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);

            return user?.UserName ?? "";
        }

        async Task<IApplicationUser?> IIdentityService.GetUserByIdAsync(string userId)
        {
            return await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<IApplicationUser?> GetUserByEmailAsync(string email)
        {
            return await _userManager.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<Result> UpdateUserAsync(UpdateUserRequest request, CancellationToken cancellationToken)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == request.UserId);

            //get user group Ids and JobRole to determine if we need to change TokenVersion
            var userGroup = await _applicationGroupManager.GetUserGroupsAsync(user.Id);
            var userGroupIds = userGroup.Select(g => g.Id);
            var oldJobRole = user.JobRole;
            var oldEmail = user.Email;

            user.FullName = request.FullName;
            user.PhoneNumber = request.PhoneNumber;
            user.JobRole = request.JobRole;
            user.IsActive = request.IsActive;
            user.Email = request.Email;

            string? oldPhotoUrl = user.PhotoUrl;
            if (request.DeletePhoto != null && request.DeletePhoto == true)
            {
                user.PhotoUrl = null;
                if (oldPhotoUrl != null)
                    await _fileService.DeleteFileAsync(oldPhotoUrl);
            }
            if (request.Photo != null)
            {
                user.PhotoUrl = await _fileService.UploadFileAsync(request.Photo);
                if (oldPhotoUrl != null)
                    await _fileService.DeleteFileAsync(oldPhotoUrl);
            }


            // Update Groups of user
            var updateUserGroupResult = await _applicationGroupManager.SetUserGroupsAsync(user.Id, request.GroupIds.ToArray());
            if (!updateUserGroupResult.Succeeded)
            {
                throw new Exception("update fail");
            }

            // check if we need to change TokenVersion
            var x = userGroupIds.Count() == request.GroupIds.Count;
            var allMatches = userGroupIds.All(id => request.GroupIds.Contains(id));



            //Update NotificationGroups 
            var userNotificationGroups = await _userNotificationGroupRepository.GetAllAsTracking()
                    .Where(un => un.UserId == user.Id)
                    .ToListAsync();
            var currentNotificationGroupsIds = userNotificationGroups.Select(un => un.NotificationGroupId.ToString()).ToList();
            var newNotificationGroupsIds = request.NotificationGroupIds;

            //add new NotificationGroups
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                //add new UserNotificationGroups
                foreach (var notificationGroupId in newNotificationGroupsIds)
                {
                    if (!currentNotificationGroupsIds.Contains(notificationGroupId))
                    {
                        var notificationGroup = await _notificationGroupRepository.GetByIdAsync(Guid.Parse(notificationGroupId));
                        UserNotificationGroup userNotificationGroup = new UserNotificationGroup
                        {
                            NotificationGroup = notificationGroup,
                            UserId = user.Id
                        };
                        await _userNotificationGroupRepository.AddAsync(userNotificationGroup);
                    }

                }
                //Delete  that are no longer in the updated list
                foreach (var userNotificationGroup in userNotificationGroups)
                {
                    if (!newNotificationGroupsIds.Contains(userNotificationGroup.NotificationGroupId.ToString()))
                    {
                        await _userNotificationGroupRepository.DeleteAsync(userNotificationGroup);
                    }
                }
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitAsync();
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
            user.NotificationGroupIds = newNotificationGroupsIds;
            var updateUserInfoResult = await _userManager.UpdateAsync(user);
            if (!updateUserInfoResult.Succeeded)
            {
                //TODO:  Logging errors and return message instead of Errors
                //_logger.LogError($"userManager => update user Fail for the userId : {user.Id}", res.Errors.ToString());
                throw new Exception("update fail");
            }
            if (oldJobRole != request.JobRole || !(allMatches && userGroupIds.Count() == request.GroupIds.Count) || oldEmail != request.Email)
            {
                user.TokenVersion = Guid.NewGuid().ToString();
                await _userManager.UpdateAsync(user);
            }
            return IdentityResult.Success.ToApplicationResult();
        }

        public async Task<Result> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == request.UserId);
            var oldEmail = user.Email;
            string? oldPhotoUrl = user.PhotoUrl;

            user.FullName = request.FullName;
            user.PhoneNumber = request.PhoneNumber;
            user.Email = request.Email;

            if (request.DeletePhoto != null && request.DeletePhoto == true)
            {
                user.PhotoUrl = null;
                if (oldPhotoUrl != null)
                    await _fileService.DeleteFileAsync(oldPhotoUrl);
            }
            if (request.Photo != null)
            {
                user.PhotoUrl = await _fileService.UploadFileAsync(request.Photo);
                if (oldPhotoUrl != null)
                    await _fileService.DeleteFileAsync(oldPhotoUrl);
            }
            if (oldEmail != request.Email)
            {
                user.TokenVersion = Guid.NewGuid().ToString();
            }
            var updateUserInfoResult = await _userManager.UpdateAsync(user);
            if (!updateUserInfoResult.Succeeded)
            {
                throw new Exception("update fail");
            }
            return IdentityResult.Success.ToApplicationResult();
        }
        public async Task<AuthenticationResponse> ResetPasswordAsync(string userId, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            // 1. تغيير كلمة المرور
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetResult = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (!resetResult.Succeeded)
            {
                throw new Exception("Reset password failed");
            }

            // 2. تغيير TokenVersion - هذا يبطل كل الـ Access Tokens القديمة فوراً
            user.TokenVersion = Guid.NewGuid().ToString();
            await _userManager.UpdateAsync(user);

            // 3. إلغاء كل Refresh Tokens القديمة (الأهم)
            await RevokeAllUserTokensAsync(userId);

            // 4. توليد Tokens جديدة
            var (accessToken, refreshToken) = await GenerateTokensAsync(user);

            return new AuthenticationResponse
            {
                Id = user.Id,
                Email = user.Email!,
                Token = accessToken,
                RefreshToken = refreshToken    // إضافة هذا الحقل
            };


        }

        public async Task<List<string>> GetUserRoles(string userId)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);
            var roles = await _userManager.GetRolesAsync(user);
            return roles.ToList();
        }

        public List<string> GetUsersIdsBySearchText(string searchText)
        {
            var users = _userManager.Users.AsEnumerable();

            var validUserIds = users
                .Where(x => x.FullName.ToLower().Contains(searchText.ToLower()) || x.JobRole.ToString().ToLower().Contains(searchText.ToLower()))
                .Select(x => x.Id)
                .ToList();


            return validUserIds;
        }

        ////////////////
        public async Task<AuthenticationResponse> RefreshTokenAsync(string refreshToken)
        {
            // 🔒 Rate Limiting على مستوى كل مستخدم (حماية إضافية)
            var userId = await GetUserIdFromRefreshToken(refreshToken);
            if (userId != null)
            {
                var cacheKey = $"RefreshToken_{userId}_{DateTime.UtcNow.Minute}";
                if (_cache.TryGetValue(cacheKey, out int count) && count > 5)
                {
                    throw new Exception("Too many refresh attempts. Try again later.");
                }
                _cache.Set(cacheKey, (count + 1), TimeSpan.FromMinutes(1));
            }
            // 1. البحث عن الـ Refresh Token
            var storedToken = await _context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

            if (storedToken == null)
                throw new Exception("1-Invalid refresh token");

            if (storedToken.IsUsed)
            {
                // إلغاء كل التوكنات الخاصة بهذا المستخدم فوراً
                await RevokeAllUserTokensAsync(storedToken.UserId);

                throw new Exception("2-Refresh token has already been used - possible attack detected, All tokens revoked");
            }

            if (storedToken.IsRevoked)
                throw new Exception("3-Refresh token has been revoked");

            if (storedToken.ExpiryDate < DateTime.UtcNow)
                throw new Exception("4-Refresh token expired");

            var user = storedToken.User;
            if (user == null || !user.IsActive)
                throw new Exception("5-User not found or inactive");

            // 2. **نقطة الأمان الرئيسية**: نلغي التوكن القديم (Rotation)
            storedToken.IsUsed = true;
            _context.RefreshTokens.Update(storedToken);

            // 3. تحديث TokenVersion لمزيد من الأمان
            //user.TokenVersion = Guid.NewGuid().ToString();
            // await _userManager.UpdateAsync(user);

            // 4. توليد توكنات جديدة
            var (newAccessToken, newRefreshToken) = await GenerateTokensAsync(user);

            await _context.SaveChangesAsync();

            return new AuthenticationResponse
            {
                Id = user.Id,
                Email = user.Email!,
                Token = newAccessToken,
                RefreshToken = newRefreshToken
            };
        }
        public async Task<bool> RevokeTokenAsync(string refreshToken)
        {
            try
            {
                var storedToken = await _context.RefreshTokens
                    .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

                if (storedToken == null)
                    return false;

                if (storedToken.IsRevoked)
                    return true; // ملغي بالفعل

                storedToken.IsRevoked = true;
                _context.RefreshTokens.Update(storedToken);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> RevokeAllUserTokensAsync(string userId)
        {
            try
            {
                var userTokens = await _context.RefreshTokens
                    .Where(rt => rt.UserId == userId && !rt.IsRevoked)
                    .ToListAsync();

                if (!userTokens.Any())
                    return true; // ما في شي نلغيه

                foreach (var token in userTokens)
                {
                    token.IsRevoked = true;
                }

                _context.RefreshTokens.UpdateRange(userTokens);

                // تحديث TokenVersion للمستخدم عشان تبطل كل التوكنات القديمة
                //var user = await _userManager.FindByIdAsync(userId);
                //if (user != null)
                //{
                //    user.TokenVersion = Guid.NewGuid().ToString();
                //    await _userManager.UpdateAsync(user);
                //}

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> ForgotPasswordAsync(string email, string resetUrlBase)
        {
            // 🔒 منع Timing Attack
            await Task.Delay(Random.Shared.Next(200, 800));

            // 1. Find user by email
            var user = await _userManager.FindByEmailAsync(email);

            // 2. Security reason: return true even if email doesn't exist (don't leak user info)
            if (user == null)
            {
                _logger.LogWarning($"Password reset requested for non-existent email: {email}");
                return true;
            }

            // 3. Optional: Check if email is confirmed (if you have this feature enabled)
            // if (!await _userManager.IsEmailConfirmedAsync(user))
            //     return true;

            // 🔒 منع إغراق البريد
            var cacheKey = $"ForgotPassword_{user.Id}_{DateTime.UtcNow.Date.DayOfYear}";
            if (_cache.TryGetValue(cacheKey, out int requestCount) && requestCount >= 3)
            {
                _logger.LogWarning($"Too many password reset requests for: {email}");
                return false; // أو true - حسب تفضيلك
            }
            // تحديث العداد
            _cache.Set(cacheKey, (requestCount + 1), TimeSpan.FromHours(24));

            // 4. Generate password reset token
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // 5. Encode token to make it URL-safe
            var encodedToken = Uri.EscapeDataString(token);
            //var encodedUserId = Uri.EscapeDataString(user.Id);

            // 6. Build the reset link
            // resetUrlBase example: "myapp://reset-password" or "https://yourapp.com/reset"
            var resetLink = $"{resetUrlBase}?userId={user.Id}&token={encodedToken}";

            // 7. Send email with the reset link
            await _emailService.SendEmailAsync(
                to: email,
                subject: "Password Reset Request",
                body: $"Hello {user.UserName},\n\n" +
                      $"Click the link below to reset your password:\n\n" +
                      $"{resetLink}\n\n" +
                      $"This link is valid for a limited time.\n\n" +
                      $"If you didn't request a password reset, please ignore this email."
            );

            return true;
        }

        private async Task<(string AccessToken, string RefreshToken)> GenerateTokensAsync(ApplicationUser user)
        {
            // 1. توليد Access Token
            var jwtSecurityToken = await GenerateToken(user);
            var accessToken = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);

            // 2. توليد Refresh Token عشوائي
            var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var jwtId = jwtSecurityToken.Id;
            if (string.IsNullOrEmpty(jwtId))
                jwtId = Guid.NewGuid().ToString();

            // 3. حفظ Refresh Token في قاعدة البيانات
            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.Id,
                Token = refreshToken,
                JwtId = jwtId,
                IsUsed = false,
                IsRevoked = false,
                AddedDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays)
            };

            _context.RefreshTokens.Add(refreshTokenEntity);
            await _context.SaveChangesAsync();

            return (accessToken, refreshToken);
        }
        private async Task<JwtSecurityToken> GenerateToken(ApplicationUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);

            var claims = new[]
            {
        new Claim(ClaimTypes.SerialNumber, user.Id),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(ClaimTypes.MobilePhone, user.PhoneNumber ?? ""),
        new Claim("jobrole", user.JobRole.ToString()),
        new Claim("PhotoURL", user.PhotoUrl?.ToString() ?? ""),
        new Claim("TokenVersion", user.TokenVersion ?? ""),
    }
            .Union(userClaims);

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes),  // تغيير مهم
                signingCredentials: signingCredentials);

            return jwtSecurityToken;
        }
        // دالة مساعدة
        private async Task<string?> GetUserIdFromRefreshToken(string refreshToken)
        {
            var storedToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken);
            return storedToken?.UserId;
        }
    }
}
