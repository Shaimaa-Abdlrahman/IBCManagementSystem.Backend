using Domain.Enums;

namespace Api.NeededDto.UserAction
{
    public class GetUserActionsWithPaginationQueryDto : FilterableRequestDto
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public DateTimeOffset? From { get; set; }
        public DateTimeOffset? To { get; set; }
        public string? UserId { get; set; } = null!;
        public int? EntityType { get; set; }
        public int? UserActionType { get; set; }
        public string? ObjectId { get; set; }
        public string? Sorts { get; set; }
    }
}
