using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Application.Common.Models
{
    public class FilterCriteria
    {
        public string FieldName { get; set; }
        public string Operation { get; set; }
        public string Value { get; set; }

    }
}
