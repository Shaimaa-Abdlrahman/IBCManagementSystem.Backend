using Api.Helpers;
using Api.NeededDto.Identity;
using Api.PollyHandling;
using Api.Utilities;
using Application.Common.Interfaces.Identity;
using Application.Common.Models.Enums;
using Application.Identity.Commands.CreateUser;
using Application.Identity.Commands.DeleteUser;
using Application.Identity.Commands.ForgotPassword;
using Application.Identity.Commands.Login;
using Application.Identity.Commands.RefreshToken;
using Application.Identity.Commands.ResetMyPasswordCommand;
using Application.Identity.Commands.ResetPasswordByAdminCommand;
using Application.Identity.Commands.Revoke;
using Application.Identity.Commands.RevokeAll;
using Application.Identity.Commands.SignUp;
using Application.Identity.Commands.UpdateProfile;
using Application.Identity.Commands.UpdateUserCommand;
using Application.Identity.Queries.GetJobRoles;
using Application.Identity.Queries.GetProfile;
using Application.Identity.Queries.GetUser;
using Application.Identity.Queries.GetUsersWithPagination;
using Domain.Enums;
using Infrastructure.Identity;
using Infrastructure.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Polly;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
namespace Api.Controllers
{
    [ApiController]
    public class IdentityController : ControllerBase
    {
        readonly private ISender _sender;
        private readonly IUser _user;
        private readonly ILogger<IdentityController> _logger;
        private readonly PollyPolicy _pollyPolicy;

        //private readonly ResiliencePipeline<HttpResponseMessage> _pipeline;

        public IdentityController(ISender sender,
                                  IUser user,
                                  ILogger<IdentityController> logger,
                                  //[FromKeyedServices("retry-pipe")] ResiliencePipeline<HttpResponseMessage> pipeline
                                  PollyPolicy pollyPolicy
                                  )
        {
            _sender = sender;
            _user = user;
            _logger = logger;
            _pollyPolicy = pollyPolicy;
            //_pipeline = pipeline;
        }
        [AllowAnonymous]
        [Route(ApiRoutes.Identity.Login)]
        [HttpPost]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {
            /*
            var response = await _pollyPolicy.RetryObjectResultFife.ExecuteAsync(
               async () =>
               {
                   try
                   {
                       var result = await _sender.Send(command);
                       return Ok(result);
                   }
                   catch (Exception ex)
                   {

                       return BadRequest(ex.Message);
                   }
               });
            return response;
            */
            try
            {
                var result = await _sender.Send(command);
                return Ok(result);
            }
            catch (Exception ex)
            {

                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }


        //[Route(ApiRoutes.Identity.SignUp)]
        //[HttpPost]
        //public async Task<IActionResult> SignUp([FromBody] SignUpCommand command)
        //{
        //    try
        //    {
        //        var result = await _sender.Send(command);
        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        List<string> messages = JsonParser.ParseMessages(ex.Message);
        //        return BadRequest(new { Errors = messages });
        //    }
        //}

        [Route(ApiRoutes.Identity.GetMyProfile)]
        [HttpGet]
        [Authorize]

        public async Task<IActionResult> GetProfile()
        {
            try
            {
                GetProfileQuery query = new GetProfileQuery { UserId = _user.Id };
                var result = await _sender.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }

        [Route(ApiRoutes.Identity.UpdateMyProfile)]
        [HttpPut]
        [Authorize]

        public async Task<IActionResult> UpdateProfile([FromForm] UpdateProfileDto dto)
        {
            try
            {
                UpdateProfileCommand command = new UpdateProfileCommand
                {
                    UserId = _user.Id,
                    Photo = dto.Photo != null ? dto.Photo.ToFileDto() : null,
                    DeletePhoto = dto.DeletePhoto,
                    FullName = dto.FullName,
                    PhoneNumber = dto.PhoneNumber,
                    Email = dto.Email,
                };
                await _sender.Send(command);
                return NoContent();
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }
        [Route(ApiRoutes.Identity.Create)]
        [HttpPost]
        [Permission(RoleConsistent.Identity.Add)]
        public async Task<IActionResult> CreateUserByAdmin([FromForm] CreateUserDto dto)
        {
            try
            {
                CreateUserCommand command = new CreateUserCommand
                {
                    Email = dto.Email,
                    Password = dto.Password,
                    FullName = dto.FullName,
                    PhoneNumber = dto.PhoneNumber,
                    JobRole = dto.JobRole.ToEnum<JobRole>(),
                    GroupIds = dto.GroupIds,
                    NotificationGroupIds = dto.NotificationGroupIds.ToStringList(),
                    Photo = dto.Photo != null ? dto.Photo.ToFileDto() : null,
                    IsActive = dto.IsActive
                };
                var result = await _sender.Send(command);
                return Ok(result);
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }

        [Route(ApiRoutes.Identity.GetAll)]
        [HttpGet]
        [Permission(RoleConsistent.Identity.BrowseUsers)]
        public async Task<IActionResult> GetUsersWithPagination([FromQuery] GetUsersWithPaginationQueryDto dto)
        {
            try
            {
                var query = new GetUsersWithPaginationQuery
                {
                    PageNumber = dto.PageNumber,
                    PageSize = dto.PageSize,
                    SearchText = dto.SearchText,
                    Sort = dto.Sort,
                    Filters = dto.Filters.ToFilterRequest()
                };
                var result = await _sender.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }

        [Route(ApiRoutes.Identity.Get)]
        [HttpGet]
        [Permission(RoleConsistent.Identity.ViewUser)]
        public async Task<IActionResult> GetUser([FromRoute] GetUserQuery query)
        {
            try
            {
                var result = await _sender.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }

        [Route(ApiRoutes.Identity.Delete)]
        [HttpDelete]
        [Permission(RoleConsistent.Identity.Delete)]
        public async Task<IActionResult> DeleteUser([FromRoute] DeleteUserCommand command)
        {
            try
            {
                await _sender.Send(command);
                return NoContent();
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }

        [Route(ApiRoutes.Identity.Update)]
        [HttpPut]
        [Permission(RoleConsistent.Identity.Edit)]
        public async Task<IActionResult> UpdateUser([FromRoute] string userId, [FromForm] UpdateUserByAdminDto dto)
        {
            UpdateUserCommand command = new UpdateUserCommand
            {
                Email = dto.Email,
                FullName = dto.FullName,
                UserId = userId,
                PhoneNumber = dto.PhoneNumber,
                JobRole = dto.JobRole.ToEnum<JobRole>(),
                GroupIds = dto.GroupIds,
                NotificationGroupIds = dto.NotificationGroupIds.ToStringList(),
                Photo = dto.Photo != null ? dto.Photo.ToFileDto() : null,
                DeletePhoto = dto.DeletePhoto,
                IsActive = dto.IsActive
            };

            try
            {
                await _sender.Send(command);
                return NoContent();
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }

        [Route(ApiRoutes.Identity.ResetMyPassword)]
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ResetMyPassword([FromBody] ResetMyPasswordDto dto)
        {
            try
            {
                ResetMyPasswordCommand command = new ResetMyPasswordCommand
                {
                    UserId = _user.Id,
                    Password = dto.Password,
                    PasswordConfirmation = dto.PasswordConfirmation,
                };
                var token = await _sender.Send(command);
                return Ok(token);
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }

        [Route(ApiRoutes.Identity.ResetPassword)]
        [HttpPost]
        [Permission(RoleConsistent.Identity.ResetPasswordByAdmin)]
        [EnableRateLimiting("forgotpassword")]
        public async Task<IActionResult> ResetPasswordByAdmin([FromBody] ResetPasswordByAdminDto dto, [FromRoute] string userId)
        {
            try
            {
                ResetPasswordByAdminCommand command = new ResetPasswordByAdminCommand
                {
                    UserId = userId,
                    Password = dto.NewPassword,
                };
                await _sender.Send(command);
                return NoContent();
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }

        [Route(ApiRoutes.Identity.GetJobRoles)]
        [HttpGet]
        public async Task<IActionResult> GetJobRoles()
        {
            try
            {
                GetJobRolesQuery query = new GetJobRolesQuery();
                var result = await _sender.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }
        [HttpPost(ApiRoutes.Identity.RefreshToken)]
        [AllowAnonymous]
        [EnableRateLimiting("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenCommand command)
        {
            try
            {
                var response = await _sender.Send(command);
                return Ok(response);
            }
            catch (Exception ex)
            {
                var message = ex.Message;

                if (string.IsNullOrEmpty(message))
                {
                    return BadRequest(new { Errors = message });
                }

                // ناخد أول حرف بأمان
                var firstChar = message[0];

                switch (firstChar)
                {
                    case '1':
                        return StatusCode(422, new { Errors = "Invalid refresh token" });

                    case '2':
                        return StatusCode(422, new { Errors = "Refresh token has already been used - possible attack detected, All tokens revoked" });

                    case '3':
                        return StatusCode(422, new { Errors = "Refresh token has been revoked" });

                    case '4':
                        return StatusCode(422, new { Errors = "Refresh token expired" });

                    case '5':
                        return StatusCode(422, new { Errors = "User not found or inactive" });

                    default:
                        return BadRequest(new { Errors = message });
                }
            }
        }

        [HttpPost(ApiRoutes.Identity.RevokeToken)]
        [Authorize]
        public async Task<IActionResult> Revoke([FromBody] RevokeTokenCommand command)
        {
            try
            {
                var response = await _sender.Send(command);
                if (response)
                    return Ok();
                else
                    return BadRequest(new { Errors = new List<string>(["Refresh token is not found"]) });
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }

        [HttpPost(ApiRoutes.Identity.RevokeAll)]// unused, we don't have logout from all devices
        [Authorize]
        public async Task<IActionResult> RevokeAll()
        {
            try
            {
                var userId = _user.Id;
                if (string.IsNullOrEmpty(userId))
                    return BadRequest(new { Errors = new List<string>(["User is not found"]) });
                RevokeAllUserByTokenCommand command = new RevokeAllUserByTokenCommand { UserId = userId };
                var response = await _sender.Send(command);
                return Ok(response);
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }

        [HttpPost(ApiRoutes.Identity.ForgotPassword)]
        [EnableRateLimiting("forgotpassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand command)
        {
            try
            {
                var res = await _sender.Send(command);
                return Ok(res);
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }
    }
}
