using Application.Common.Models.Assets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Interfaces.Assets
{
    public interface IFileValidationService
    {
        Task<ValidationResult> ValidateAsync(FileDto file);
        Task<ValidationResult> ValidateFileSignatureAsync(string filePath);
    }
}