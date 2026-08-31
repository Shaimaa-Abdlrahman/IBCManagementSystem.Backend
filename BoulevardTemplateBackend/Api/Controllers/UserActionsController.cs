using Api.Helpers;
using Api.NeededDto.UserAction;
using Api.Utilities;
using Application.UserActions.Queries.GetUserAction;
using Application.UserActions.Queries.GetUserActionsWithPagination;
using Domain.Enums;
using Infrastructure.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Api.Controllers
{
    [ApiController]
    public class UserActionsController : ControllerBase
    {
        private readonly ILogger<UserActionsController> _logger;
        private readonly ISender _sender;

        public UserActionsController(ILogger<UserActionsController> logger,
                                     ISender sender)
        {
            _logger = logger;
            _sender = sender;
        }

        [Route(ApiRoutes.UserAction.Get)]
        [HttpGet]
        [Permission(RoleConsistent.UserAction.View)]
        public async Task<IActionResult> GetUserAction([FromRoute] string userActionId)
        {
            try
            {
                GetMongoUserActionQuery query = new GetMongoUserActionQuery
                {
                    UserActionId = userActionId
                };
                return Ok(await _sender.Send(query));
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }

        [Route(ApiRoutes.UserAction.GetAll)]
        [HttpGet]
        [Permission(RoleConsistent.UserAction.Browse)]
        public async Task<IActionResult> GetUserActions([FromQuery] GetUserActionsWithPaginationQueryDto dto)
        {
            try
            {
                GetUserActionsWithPaginationQuery query = new GetUserActionsWithPaginationQuery
                {
                    From = dto.From,
                    PageSize = dto.PageSize,
                    PageNumber = dto.PageNumber,
                    Sorts = dto.Sorts,
                    To = dto.To,
                    ObjectId = dto.ObjectId,
                    UserId = dto.UserId,
                    EntityType = dto.EntityType != null ? dto.EntityType.ToEnum<UserActionEntityType>() : null,
                    UserActionType = dto.UserActionType != null ? dto.UserActionType.ToEnum<UserActionType>() : null,
                    Filters = dto.Filters.ToFilterRequest()
                };
                return Ok(await _sender.Send(query));
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }
    }
}
