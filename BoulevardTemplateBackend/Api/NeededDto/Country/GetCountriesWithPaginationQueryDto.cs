using Api.NeededDto;

namespace Api.NeededDto.Country
{
    public class GetCountriesWithPaginationQueryDto : FilterableRequestDto
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SearchText { get; set; }
        public string? Sorts { get; set; }
    }
}
