namespace Api.NeededDto.Language
{
    public class GetLanguagesWithGlossariesWithPaginationQueryDto : FilterableRequestDto
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SearchText { get; set; }
    }
}
