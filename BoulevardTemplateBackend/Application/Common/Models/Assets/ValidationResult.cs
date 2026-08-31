using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Models.Assets
{
    public class ValidationResult
    {
        public ValidationResult(bool v1, string? v2 = null)
        {
            IsValid = v1;
            Message = v2;
        }

        public bool IsValid { get; set; }
        public string? Message { get; set; } = null!;
    }
}