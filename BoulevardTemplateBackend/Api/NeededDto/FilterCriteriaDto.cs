using System.Text.Json.Serialization;
using Application.Common.Models;

namespace Api.NeededDto
{
    public class FilterCriteriaDto
    {
        public string FN { get; set; }
        public string O { get; set; }
        public string V { get; set; }

        public FilterCriteria ToFilterRequest()
        {
            return new FilterCriteria { FieldName = FN, Operation = O, Value = V };
        }
    }
}
