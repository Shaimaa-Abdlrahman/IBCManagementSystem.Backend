using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Exceptions;
using Application.Common.Interfaces.Assets;
using Application.Common.Interfaces.Identity;
using Application.Common.Models.Assets;
using Application.Common.Models.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.VisualBasic;

namespace Infrastructure.Repositories.Assets
{
    public class LocalFileService : IFileService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string _privateStoragePath;
        private readonly IUser _user;
        private readonly IFileValidationService _fileValidationService;

        public LocalFileService(IWebHostEnvironment webHostEnvironment,
                           IUser user,
                           IFileValidationService fileValidationService)
        {
            _webHostEnvironment = webHostEnvironment;
            _user = user;
            _fileValidationService = fileValidationService;

            // تخزين خارج wwwroot
            _privateStoragePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "PrivateFiles"
            );
        }

        public async Task DeleteFileAsync(string filePath)
        {
            var cleanPath = filePath.TrimStart('/', '\\');

            string fullPath;

            fullPath = ValidateAndGetFullPath(_privateStoragePath, cleanPath);

            System.IO.File.Delete(fullPath);

            await Task.CompletedTask;
        }

        public async Task<FileDownloadResult> GetFileAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ValidationException("مسار الملف مطلوب");


            // 2. تنظيف المسار
            var cleanPath = filePath.TrimStart('/', '\\');


            // 4. بناء المسار الكامل
            string fullPath;

            fullPath = ValidateAndGetFullPath(_privateStoragePath, cleanPath);

            // 5. التحقق من وجود الملف
            if (!System.IO.File.Exists(fullPath))
            {
                throw new FileNotFoundException("الملف غير موجود");
            }

            // 6. استخراج الاسم الأصلي
            var fileName = Path.GetFileName(fullPath);
            var originalFileName = fileName.Contains('_')
                ? fileName[(fileName.IndexOf('_') + 1)..]
                : fileName;

            var contentType = GetContentType(Path.GetExtension(fileName));

            var memoryStream = new MemoryStream();
            using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
            {
                await stream.CopyToAsync(memoryStream);
            }
            memoryStream.Position = 0;

            return new FileDownloadResult
            {
                Stream = memoryStream,
                ContentType = contentType,
                OriginalFileName = originalFileName
            };
        }

        public async Task<string> UploadFileAsync(FileDto file)
        {
            var userId = _user.Id;

            // 1. التحقق من صحة الملف
            var validationResult = await _fileValidationService.ValidateAsync(file);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Message);

            // 2. بناء مسار التخزين (سنة/شهر فقط)
            var year = DateTime.Now.Year.ToString();
            var month = DateTime.Now.Month.ToString("D2");
            var storageFolder = Path.Combine(_privateStoragePath, "Uploads", year, month);

            // 3. التحقق من وجود المجلد - الطريقة الصحيحة
            if (!Directory.Exists(storageFolder))
                Directory.CreateDirectory(storageFolder);

            // 4. توليد اسم فريد مع الحفاظ على الاسم الأصلي
            var originalFileName = Path.GetFileName(file.FileName);
            var uniqueFileName = $"{Guid.NewGuid()}_{originalFileName}";
            var fullPath = Path.Combine(storageFolder, uniqueFileName);


            // 5. حفظ الملف
            using (var fileStream = new FileStream(fullPath, FileMode.Create))
            {
                await file.Content.CopyToAsync(fileStream);
                await fileStream.FlushAsync();
            }

            // 6. التحقق من توقيع الملف بعد الحفظ (أمان إضافي)
            var signatureValidation = await _fileValidationService.ValidateFileSignatureAsync(fullPath);
            if (!signatureValidation.IsValid)
            {
                System.IO.File.Delete(fullPath);
                throw new ValidationException(signatureValidation.Message ?? "نوع الملف غير مسموح به (توقيع غير صحيح)");
            }

            // 7. إرجاع المسار النسبي
            var relativePath = Path.Combine("Uploads", year, month, uniqueFileName)
             .Replace("\\", "/");

            return relativePath;
        }

        private string GetContentType(string extension)
        {
            return extension.ToLower() switch
            {
                // المستندات
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".ppt" => "application/vnd.ms-powerpoint",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",

                // الصور
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".webp" => "image/webp",
                ".tiff" or ".tif" => "image/tiff",
                ".ico" => "image/x-icon",

                // الملفات المضغوطة
                //".zip" => "application/zip",
                //".rar" => "application/vnd.rar",
                //".7z" => "application/x-7z-compressed",
                //".tar" => "application/x-tar",
                //".gz" => "application/gzip",

                // النصوص
                ".txt" => "text/plain",
                ".csv" => "text/csv",
                ".json" => "application/json",
                ".xml" => "application/xml",
                ".md" => "text/markdown",
                ".rtf" => "application/rtf",

                // الفيديو
                ".mp4" => "video/mp4",
                ".avi" => "video/x-msvideo",
                ".mov" => "video/quicktime",
                ".wmv" => "video/x-ms-wmv",
                ".flv" => "video/x-flv",
                ".mkv" => "video/x-matroska",
                ".webm" => "video/webm",

                // الصوت
                ".mp3" => "audio/mpeg",
                ".wav" => "audio/wav",
                ".flac" => "audio/flac",
                ".aac" => "audio/aac",
                ".ogg" => "audio/ogg",
                ".wma" => "audio/x-ms-wma",

                // البريد الإلكتروني
                ".eml" => "message/rfc822",
                ".msg" => "application/vnd.ms-outlook",

                // أي نوع آخر
                _ => "application/octet-stream"
            };
        }

        /// <summary>
        /// التحقق من أمان المسار ومنع Path Traversal
        /// </summary>
        private string ValidateAndGetFullPath(string basePath, string relativePath)
        {
            // 1. تنظيف المسار من / أو \ في البداية
            var cleanPath = relativePath.TrimStart('/', '\\');

            // 2. منع المسارات المطلقة (Windows)
            if (Path.IsPathRooted(cleanPath))
                throw new ValidationException("مسار غير صحيح: لا يمكن استخدام مسار مطلق");

            // 3. منع الـ Path Traversal
            if (cleanPath.Contains(".."))
                throw new ValidationException("مسار غير صحيح: لا يمكن استخدام ..");

            // 4. منع الأحرف غير المسموحة
            var invalidChars = Path.GetInvalidPathChars();
            if (cleanPath.Any(c => invalidChars.Contains(c)))
                throw new ValidationException("مسار غير صحيح: يحتوي على أحرف غير مسموحة");

            // 5. بناء المسار الكامل
            var fullPath = Path.Combine(basePath, cleanPath.Replace("/", "\\"));

            // 6. الحصول على المسار الكامل (توسيع الـ .. و .)
            try
            {
                fullPath = Path.GetFullPath(fullPath);
            }
            catch (Exception ex)
            {
                throw new ValidationException($"مسار غير صحيح: {ex.Message}");
            }

            // 7. التأكد أن المسار النهائي يقع داخل المجلد المسموح
            var baseDirectory = Path.GetFullPath(basePath);
            if (!fullPath.StartsWith(baseDirectory, StringComparison.OrdinalIgnoreCase))
                throw new ValidationException("مسار غير صحيح: محاولة الوصول إلى خارج المجلد المسموح");

            return fullPath;
        }
    }
}