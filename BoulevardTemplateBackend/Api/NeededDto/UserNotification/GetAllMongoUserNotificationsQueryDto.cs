using Domain.Enums;

namespace Api.NeededDto.UserNotification
{
    public class GetAllUserNotificationsQueryDto : FilterableRequestDto
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public bool? IsRead { get; set; }
        public DateTimeOffset? From { get; set; }
        public DateTimeOffset? To { get; set; }
        public int? ObjectType { get; set; }
        public string? ObjectId { get; set; }
        public string? Sorts { get; set; }
    }
}
