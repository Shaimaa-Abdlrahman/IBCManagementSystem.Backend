namespace Api.NeededDto
{
    public class FilterableRequestDto
    {
        public List<FilterCriteriaDto> Filters { get; set; } = new();
    }
}
