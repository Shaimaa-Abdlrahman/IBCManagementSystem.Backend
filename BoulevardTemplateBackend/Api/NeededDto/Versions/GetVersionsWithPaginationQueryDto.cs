using Domain.Enums;

namespace Api.NeededDto.Versions
{
    public class GetVersionsWithPaginationQueryDto : FilterableRequestDto
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public DateTimeOffset? From { get; set; }
        public DateTimeOffset? To { get; set; }
        public int? EntityType { get; set; } = null!;
        public string? UserId { get; set; } = null!;
        public string? Sorts { get; set; }
    }
}
