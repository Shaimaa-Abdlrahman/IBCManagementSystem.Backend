namespace Api.NeededDto.Language
{
    public class GetLanguagesWithPaginationQueryDto : FilterableRequestDto
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SearchText { get; set; }
    }
}
