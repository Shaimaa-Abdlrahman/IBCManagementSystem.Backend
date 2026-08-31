using Application.Common.Models;

namespace Api.NeededDto.Identity
{
    public class GetUsersWithPaginationQueryDto : FilterableRequestDto
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SearchText { get; init; }
        public string? Sort { get; set; }
    }
}
