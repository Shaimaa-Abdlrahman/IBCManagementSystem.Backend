namespace Api.NeededDto.UserGroup
{
    public class GetGroupsWithPaginationQueryDto : FilterableRequestDto
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SearchText { get; set; }
        public string? Sort { get; set; }
    }
}
