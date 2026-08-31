using Api.Helpers;
using Api.NeededDto.Versions;
using Api.Utilities;
using Application.Versions.Commands.RestoreVersion;
using Application.Versions.Queries.GetVersion;
using Application.Versions.Queries.GetVersionDetails;
using Application.Versions.Queries.GetVersionsWithPagination;
using Application.Versions.Queries.GetViewVersion;
using Domain.Enums;
using Infrastructure.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    public class VersionsController : ControllerBase
    {
        private readonly ILogger<VersionsController> _logger;
        private readonly ISender _sender;

        public VersionsController(ILogger<VersionsController> logger,
                                  ISender sender)
        {
            _logger = logger;
            _sender = sender;
        }

        [Route(ApiRoutes.Versions.Restore)]
        [HttpPost]
        [Permission(RoleConsistent.Version.Restore)]
        public async Task<IActionResult> RestoreMongoVersion([FromRoute] string versionId)
        {
            try
            {
                RestoreVersionCommand command = new RestoreVersionCommand
                {
                    VersionId = versionId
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


        [Route(ApiRoutes.Versions.GetAll)]
        [HttpGet]
        [Permission(RoleConsistent.Version.Browse)]
        public async Task<IActionResult> GetVersionsWithPagination([FromQuery] GetVersionsWithPaginationQueryDto dto)
        {
            try
            {
                GetVersionsWithPaginationQuery query = new GetVersionsWithPaginationQuery
                {
                    PageNumber = dto.PageNumber,
                    PageSize = dto.PageSize,
                    From = dto.From,
                    To = dto.To,
                    Sorts = dto.Sorts,
                    UserId = dto.UserId,
                    EntityType = dto.EntityType != null ? dto.EntityType.ToEnum<VersionEntityType>() : null,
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

        [Route(ApiRoutes.Versions.Get)]
        [HttpGet]
        [Permission(RoleConsistent.Version.View)]
        public async Task<IActionResult> GetVersion([FromRoute] GetVersionQuery query)
        {
            try
            {
                return Ok(await _sender.Send(query));
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }

        [Route(ApiRoutes.Versions.ViewGet)]
        [HttpGet]
        [Permission(RoleConsistent.Version.Browse)]
        public async Task<IActionResult> GetViewVersion([FromRoute] GetViewVersionQuery query)
        {
            try
            {
                return Ok(await _sender.Send(query));
            }
            catch (Exception ex)
            {
                List<string> messages = JsonParser.ParseMessages(ex.Message);
                return BadRequest(new { Errors = messages });
            }
        }

        [Route(ApiRoutes.Versions.GetVersionDetails)]
        [HttpGet]
        [Permission(RoleConsistent.Version.Browse)]
        public async Task<IActionResult> GetVersionDetails([FromRoute] GetVersionDetailsQuery query)
        {
            try
            {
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
