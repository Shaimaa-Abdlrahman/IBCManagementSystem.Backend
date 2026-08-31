using Newtonsoft.Json;

namespace Api.NeededDto.UserGroup
{
    public class UpdateGroupCommandDto
    {
        [JsonProperty(PropertyName = "name")]
        public string Name { get; set; }

        [JsonProperty(PropertyName = "name")]
        public string Description { get; set; }

        public List<string> RolesIds { get; set; }
    }
}
