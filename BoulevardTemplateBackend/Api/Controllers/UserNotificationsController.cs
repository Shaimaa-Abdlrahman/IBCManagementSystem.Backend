using Api.Helpers;
using Api.NeededDto.UserNotification;
using Api.Utilities;
using Application.UserGroups.Queries.GetGroupsWithPagination;
using Application.UserNotifications.Commands.MakeAllAsReadNotification;
using Application.UserNotifications.Commands.MakeAsReadNotification;
using Application.UserNotifications.Commands.MakeAsUnReadNotification;
using Application.UserNotifications.Queries.GetAllUserNotifications;
using Domain.Enums;
using Infrastructure.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Api.Controllers
{
    [ApiController]
    public class UserNotificationsController : ControllerBase
    {
        private readonly ILogger<UserNotificationsController> _logger;
        private readonly ISender _sender;

        public UserNotificationsController(ILogger<UserNotificationsController> logger,
                                           ISender sender)
        {
            _logger = logger;
            _sender = sender;
        }

        [HttpGet(ApiRoutes.UserNotification.GetAll)]
        [Permission(RoleConsistent.UserNotification.Browse)]
        public async Task<IActionResult> GetAll([FromQuery] GetAllUserNotificationsQueryDto dto)
        {
            try
            {
                GetAllUserNotificationsQuery query = new GetAllUserNotificationsQuery
                {
                    PageNumber = dto.PageNumber,
                    PageSize = dto.PageSize,
                    IsRead = dto.IsRead,
                    From = dto.From,
                    To = dto.To,
                    ObjectId = dto.ObjectId,
                    ObjectType = dto.ObjectType != null ? dto.ObjectType.ToEnum<NotificationObjectTypes>() : null,
                    Sorts = dto.Sorts,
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

        [HttpPut(ApiRoutes.UserNotification.MakeAsRead)]
        [Permission(RoleConsistent.UserNotification.MakeAsRead)]
        public async Task<IActionResult> MakeAsReadNotification([FromRoute] MakeAsReadNotificationCommand command)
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

        [HttpPut(ApiRoutes.UserNotification.MakeAsUnRead)]
        [Permission(RoleConsistent.UserNotification.MakeAsUnRead)]
        public async Task<IActionResult> MakeAsUnReadNotification([FromRoute] MakeAsUnReadNotificationCommand command)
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

        [HttpPut(ApiRoutes.UserNotification.MakeAllAsRead)]
        [Permission(RoleConsistent.UserNotification.MakeAsRead)]
        public async Task<IActionResult> MakeAllAsReadNotification([FromRoute] MakeAllAsReadNotificationCommand command)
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
    }
}
