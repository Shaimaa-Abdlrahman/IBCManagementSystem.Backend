using Api.Utilities;
using Application.Common.Exceptions;
using Application.Common.Interfaces.Assets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly IFileService _fileService;
        private readonly ILogger<FilesController> _logger;

        public FilesController(IFileService fileService, ILogger<FilesController> logger)
        {
            _fileService = fileService;
            _logger = logger;
        }
        [Route(ApiRoutes.FileRoutes.Download)]
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> DownloadFile([FromQuery] string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path))
                    return BadRequest(new { error = "مسار الملف مطلوب" });

                var result = await _fileService.GetFileAsync(path);

                return File(result.Stream, result.ContentType, result.OriginalFileName);
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (FileNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ في تنزيل الملف");
                return StatusCode(500, new { error = "حدث خطأ أثناء تنزيل الملف" });
            }
        }
    }
}
