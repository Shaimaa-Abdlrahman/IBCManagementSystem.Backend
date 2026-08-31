using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Utilities.Attributes;
using Newtonsoft.Json;

namespace Application.Common.Models
{
    public class EntityDTO
    {
        //[JsonIgnore]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [IgnoreVersioning]
        public Guid Id { get; set; }

    }
}
