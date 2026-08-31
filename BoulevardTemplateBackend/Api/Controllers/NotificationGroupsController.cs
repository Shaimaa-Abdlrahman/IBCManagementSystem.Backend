using Api.Helpers;
using Api.NeededDto.NotificationGroup;
using Api.Utilities;
using Application.Common.Models.Identity;
using Application.NotificationGroups.Commands.CreateNotificationGroup;
using Application.NotificationGroups.Commands.DeleteNotificationGroup;
using Application.NotificationGroups.Commands.UpdateNotificationGroup;
using Application.NotificationGroups.Queries.GetNotificationGroup;
using Application.NotificationGroups.Queries.GetNotificationGroupsWithPagination;
using Application.NotificationGroups.Queries.GetNotificationObjectTypes;
using Application.NotificationGroups.Queries.GetNotifications;
using Application.UserGroups.Queries.GetGroup;
using Application.UserGroups.Queries.GetGroupsWithPagination;
using Application.UserGroups.Queries.GetRoles;
using Infrastructure.Utilities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    public class NotificationGroupsController : ControllerBase
    {
        private readonly ILogger<NotificationGroupsController> _logger;
        private readonly ISender _sender;

        public NotificationGroupsController(ILogger<NotificationGroupsController> logger,
                                            ISender sender)
        {
            _logger = logger;
            _sender = sender;
        }
        [Route(ApiRoutes.NotificationGroup.Create)]
        [HttpPost]
        [Permission(RoleConsistent.NotificationGroup.Add)]
        public async Task<IActionResult> CreateNotificationGroup([FromBody] CreateNotificationGroupCommand command)
        {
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

        [Route(ApiRoutes.NotificationGroup.Update)]
        [HttpPut]
        [Permission(RoleConsistent.NotificationGroup.Edit)]
        public async Task<IActionResult> UpdateNotificationGroup([FromBody] UpdateNotificationGroupDto dto, [FromRoute] Guid notificationGroupId)
        {
            try
            {
                UpdateNotificationGroupCommand command = new UpdateNotificationGroupCommand
                {
                    Id = notificationGroupId,
                    Name = dto.Name,
                    NotificationsIds = dto.NotificationsIds,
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

        [Route(ApiRoutes.NotificationGroup.Delete)]
        [HttpDelete]
        [Permission(RoleConsistent.NotificationGroup.Delete)]
        public async Task<IActionResult> DeleteNotificationGroup([FromRoute] DeleteNotificationGroupCommand command)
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
        [HttpGet(ApiRoutes.NotificationGroup.Get)]
        [Permission(RoleConsistent.NotificationGroup.View)]
        public async Task<IActionResult> Get([FromRoute] GetNotificationGroupQuery query)
        {
            try
            {
                var result = await _sender.Send(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages }); ;
            }

        }

        [HttpGet(ApiRoutes.NotificationGroup.GetAll)]
        [Permission(RoleConsistent.NotificationGroup.Browse)]
        public async Task<IActionResult> GetAll([FromQuery] GetNotificationGroupsWithPaginationQueryDto dto)
        {
            try
            {
                GetNotificationGroupsWithPaginationQuery query = new GetNotificationGroupsWithPaginationQuery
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

        [HttpGet(ApiRoutes.Notification.GetAll)]
        [Permission(RoleConsistent.NotificationGroup.BrowseNotifications)]
        public async Task<IActionResult> GetAllNotifications()
        {
            try
            {
                GetNotificationsQuery getNotificationsQuery = new GetNotificationsQuery();
                var result = await _sender.Send(getNotificationsQuery);

                return Ok(result.ToList().BuildTree(new List<GetNotificationsDto>()));
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }

        [HttpGet(ApiRoutes.Notification.GetNotificationObjectTypes)]
        [Authorize]
        public async Task<IActionResult> GetNotificationObjectTypes()
        {
            try
            {
                GetNotificationObjectTypesQuery query = new GetNotificationObjectTypesQuery();
                var result = await _sender.Send(query);

                return Ok(result);
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }
    }
}
