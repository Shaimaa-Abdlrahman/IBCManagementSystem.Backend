using Application.Common.Exceptions;
using Application.Common.Interfaces.Assets;
using Application.Common.Models.Assets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace Infrastructure.Repositories.Assets
{
    public class FileValidationService : IFileValidationService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<FileValidationService> _logger;
        private readonly Dictionary<string, byte[]> _fileSignatures;
        private readonly List<byte[]> _executableSignatures;

        public FileValidationService(IConfiguration configuration, ILogger<FileValidationService> logger)
        {
            _configuration = configuration;
            _logger = logger;

            // تواقيع الملفات المعروفة (للتحقق من التلاعب)
            _fileSignatures = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase)
            {
                // ملفات PDF
                { ".pdf", new byte[] { 0x25, 0x50, 0x44, 0x46 } }, // %PDF
                
                // الصور
                { ".jpg", new byte[] { 0xFF, 0xD8, 0xFF } },
                { ".jpeg", new byte[] { 0xFF, 0xD8, 0xFF } },
                { ".png", new byte[] { 0x89, 0x50, 0x4E, 0x47 } }, // ‰PNG
                { ".gif", new byte[] { 0x47, 0x49, 0x46, 0x38 } }, // GIF8
                { ".bmp", new byte[] { 0x42, 0x4D } }, // BM
                { ".webp", new byte[] { 0x52, 0x49, 0x46, 0x46 } }, // RIFF
                { ".tiff", new byte[] { 0x49, 0x49, 0x2A, 0x00 } }, // II*.
                { ".tif", new byte[] { 0x49, 0x49, 0x2A, 0x00 } }, // II*.
                
                // مستندات Microsoft Office القديمة
                { ".doc", new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 } },
                { ".xls", new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 } },
                { ".ppt", new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 } },
                
                // مستندات Microsoft Office الجديدة (ZIP-based)
                { ".docx", new byte[] { 0x50, 0x4B, 0x03, 0x04 } },
                { ".xlsx", new byte[] { 0x50, 0x4B, 0x03, 0x04 } },
                { ".pptx", new byte[] { 0x50, 0x4B, 0x03, 0x04 } },
                
                // ملفات مضغوطة
                { ".zip", new byte[] { 0x50, 0x4B, 0x03, 0x04 } },
                { ".rar", new byte[] { 0x52, 0x61, 0x72, 0x21 } }, // Rar!
                { ".7z", new byte[] { 0x37, 0x7A, 0xBC, 0xAF, 0x27, 0x1C } }, // 7z¼¯'
                
                // ملفات الفيديو
                { ".mp4", new byte[] { 0x00, 0x00, 0x00, 0x18, 0x66, 0x74, 0x79, 0x70 } }, // ....ftyp
                { ".avi", new byte[] { 0x52, 0x49, 0x46, 0x46 } }, // RIFF
                { ".webm", new byte[] { 0x1A, 0x45, 0xDF, 0xA3 } }, // .Eß£
                { ".mov", new byte[] { 0x6D, 0x6F, 0x6F, 0x76 } }, // moov
                
                // ملفات الصوت
                { ".mp3", new byte[] { 0x49, 0x44, 0x33 } }, // ID3
                { ".wav", new byte[] { 0x52, 0x49, 0x46, 0x46 } }, // RIFF
                { ".flac", new byte[] { 0x66, 0x4C, 0x61, 0x43 } }, // fLaC
                { ".aac", new byte[] { 0xFF, 0xF1 } }, // ÿñ
                { ".ogg", new byte[] { 0x4F, 0x67, 0x67, 0x53 } }, // OggS
                
                // الملفات النصية سيتم التعامل معها بشكل منفصل
               
            };
            _executableSignatures = new List<byte[]>
            {
                new byte[] { 0x4D, 0x5A },                         // MZ (EXE, DLL, OCX, SYS)
                new byte[] { 0x7F, 0x45, 0x4C, 0x46 },             // ELF (Linux executables)
                new byte[] { 0xCA, 0xFE, 0xBA, 0xBE },             // Mach-O (Mac executables)
                new byte[] { 0xCF, 0xFA, 0xED, 0xFE },             // Mach-O 64-bit
                new byte[] { 0x23, 0x21 },                         // #! (Shebang scripts)
                new byte[] { 0x3C, 0x3F, 0x78, 0x6D, 0x6C },       // <?xml (قد يكون خطير)
                new byte[] { 0x3C, 0x68, 0x74, 0x6D, 0x6C }        // <html (قد يكون خطير)
            };
        }

        public async Task<ValidationResult> ValidateAsync(FileDto file)
        {
            var errors = new List<string>();

            // 1. التحقق من الحجم
            var maxSize = _configuration.GetValue<long>("FileUpload:MaxFileSizeMB", 10) * 1024 * 1024;
            if (file.Content.Length > maxSize)
            {
                errors.Add($"حجم الملف يتجاوز {maxSize / 1024 / 1024} ميجابايت");
                return new ValidationResult(false, errors.First());
            }

            // 2. التحقق من الامتداد - منع الممنوع فقط
            var extension = Path.GetExtension(file.FileName);
            var forbiddenExtensions = _configuration.GetSection("FileUpload:ForbiddenExtensions")
                .Get<string[]>() ?? new[] {
                ".exe", ".bat", ".cmd", ".sh", ".com", ".scr",
                ".html", ".htm", ".svg", ".js", ".vbs", ".ps1",
                ".msi", ".dll", ".so", ".jar", ".app", ".deb", ".rpm",
                ".zip"
                };

            if (forbiddenExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
            {
                errors.Add($"نوع الملف {extension} غير مسموح به للأمان");
                return new ValidationResult(false, errors.First());
            }

            // 3.1 التحقق من Content-Type - منع الأنواع الخطيرة فقط
            if (!IsValidContentType(file.ContentType))
            {
                errors.Add("نوع المحتوى غير صحيح أو غير آمن");
                return new ValidationResult(false, errors.First());
            }

            // 3.2 فحص الملف للكشف عن الملفات التنفيذية (حتى لو غيرت الامتداد)
            if (await IsExecutableFileAsync(file.Content))
            {
                errors.Add("الملف يحتوي على محتوى تنفيذي غير مسموح به");
                return new ValidationResult(false, errors.First());
            }
            // 4. فحص المحتوى للبحث عن أكواد خبيثة (للملفات النصية)
            if (await IsTextFileWithMaliciousContentAsync(file))
            {
                errors.Add("المحتوى غير آمن ويحتوي على أكواد خبيثة");
                return new ValidationResult(false, errors.First());
            }
            //if (errors.Any())
            //    throw new ValidationException(errors.First());

            return new ValidationResult(true, "الملف صحيح");
        }

        private bool IsValidContentType(string contentType)
        {
            if (string.IsNullOrEmpty(contentType))
                return false;

            // الأنواع الخطيرة الممنوعة
            var forbiddenContentTypes = new[]
            {
            "text/html",
            "text/javascript",
            "application/javascript",
            "application/x-javascript",
            "application/ecmascript",
            "text/ecmascript",
            "application/x-msdownload",
            "application/x-msdos-program",
            "application/x-msi",
            "application/x-executable",
            "application/x-sh",
            "application/x-bat",
            "application/x-csh",
            "application/x-shellscript",
            "application/x-java-applet",
            "application/x-java-jnlp-file",
            "image/svg+xml"
            };

            return !forbiddenContentTypes.Contains(contentType.ToLower());
        }

        private async Task<bool> IsTextFileWithMaliciousContentAsync(FileDto file)
        {
            // تحديد إذا كان الملف نصي
            var textContentTypes = new[]
            {
            "text/plain",
            "text/xml",
            "application/xml",
            "application/json",
            "text/csv",
            "text/markdown"
        };

            if (!textContentTypes.Contains(file.ContentType.ToLower()))
                return false;

            // فحص أول 2000 بايت للبحث عن أكواد خبيثة
            var buffer = new byte[2000];
            var bytesRead = await file.Content.ReadAsync(buffer, 0, buffer.Length);
            file.Content.Position = 0; // إعادة تعيين Position

            if (bytesRead > 0)
            {
                var content = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                // الأنماط الخبيثة
                var maliciousPatterns = new[]
                {
                "<script",
                "javascript:",
                "onerror=",
                "onload=",
                "onclick=",
                "onmouseover=",
                "<?php",
                "<%",
                "<%@",
                "eval(",
                "document.cookie",
                "window.location",
                "alert(",
                "confirm(",
                "prompt(",
                "setTimeout(",
                "setInterval(",
                "Function(",
                "importScripts(",
                "createElement('script')",
                "innerHTML",
                "outerHTML"
            };

                return maliciousPatterns.Any(pattern =>
                    content.Contains(pattern, StringComparison.OrdinalIgnoreCase));
            }

            return false;
        }
        /// <summary>
        /// فحص الملف للكشف عن التواقيع التنفيذية حتى لو تغير الامتداد
        /// </summary>
        private async Task<bool> IsExecutableFileAsync(Stream fileStream)
        {
            try
            {
                // قراءة أول 512 بايت للفحص
                var buffer = new byte[512];
                var bytesRead = await fileStream.ReadAsync(buffer, 0, buffer.Length);

                // إعادة تعيين Position للقراءة لاحقاً
                fileStream.Position = 0;

                if (bytesRead < 2)
                    return false; // الملف صغير جداً

                // فحص التواقيع التنفيذية
                foreach (var signature in _executableSignatures)
                {
                    if (bytesRead >= signature.Length)
                    {
                        var fileSignature = buffer.Take(signature.Length).ToArray();
                        if (fileSignature.SequenceEqual(signature))
                        {
                            // تسجيل تحذير
                            _logger.LogWarning($"⚠️ تم اكتشاف ملف تنفيذي بتوقيع: {BitConverter.ToString(signature)}");
                            return true;
                        }
                    }
                }

                // فحص إضافي: البحث عن أنماط خطيرة في النص
                if (bytesRead > 10)
                {
                    var content = Encoding.UTF8.GetString(buffer, 0, Math.Min(bytesRead, 200));
                    var dangerousPatterns = new[]
                    {
                    "MZ",           // DOS executable
                    "ELF",          // Linux executable
                    "Mach-O",       // Mac executable
                    "#!/bin/",      // Shell script
                    "#!/usr/bin/",  // Shell script
                    "PowerShell",   // PowerShell script
                    "WScript",      // VBScript
                    "CreateObject", // ActiveX
                    "ShellExecute", // Dangerous
                    "RunDLL",       // Dangerous
                    "cmd.exe",
                    "rundll32",
                    "regsvr32"
                };

                    if (dangerousPatterns.Any(pattern =>
                        content.Contains(pattern, StringComparison.OrdinalIgnoreCase)))
                    {
                        _logger.LogWarning($"⚠️ تم اكتشاف أنماط خطيرة في الملف");
                        return true;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                // في حال الخطأ، نسمح (أو تفضل رفضه حسب سياسة الأمان)
                _logger.LogWarning($"❌ خطأ في فحص الملف التنفيذي: {ex.Message}");
                return false;
            }
        }
        public async Task<ValidationResult> ValidateFileSignatureAsync(string filePath)
        {
            var extension = Path.GetExtension(filePath);

            // 1. الملفات النصية - تحقق خاص
            var textExtensions = new[] { ".txt", ".csv", ".json", ".xml", ".md", ".log", ".rtf" };
            if (textExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
            {
                return await ValidateTextFileContentAsync(filePath);
            }

            // 2. إذا كان الامتداد له توقيع معروف، تحقق منه
            if (_fileSignatures.ContainsKey(extension))
            {
                try
                {
                    using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                    var expectedSignature = _fileSignatures[extension];
                    var headerBytes = new byte[expectedSignature.Length];

                    var bytesRead = await stream.ReadAsync(headerBytes, 0, headerBytes.Length);
                    if (bytesRead < expectedSignature.Length)
                    {
                        //_logger.LogWarning($"⚠️ ملف تالف: {Path.GetFileName(filePath)}");
                        return new ValidationResult(false, "الملف تالف أو غير مكتمل");
                    }

                    var isValid = headerBytes.SequenceEqual(expectedSignature);

                    if (!isValid)
                    {
                        //_logger.LogWarning($"🚨 توقيع غير صحيح! الملف: {Path.GetFileName(filePath)}, الامتداد: {extension}");
                        return new ValidationResult(false, $"توقيع الملف غير صحيح لنوع {extension}");
                    }

                    return new ValidationResult(true, "التوقيع صحيح");
                }
                catch (Exception ex)
                {
                    //_logger.LogError(ex, $"❌ خطأ في فحص التوقيع: {Path.GetFileName(filePath)}");
                    return new ValidationResult(false, "حدث خطأ أثناء التحقق من الملف");
                }
            }

            // 3. الامتداد ليس له توقيع معروف، ولكن تم فحصه مسبقاً (امتداد مسموح، ليس تنفيذياً، ليس نصياً خبيثاً)
            // لذلك نسمح به
            _logger.LogWarning($"✅ ملف من نوع غير معروف التوقيع: {extension} - {Path.GetFileName(filePath)} (تم السماح)");
            return new ValidationResult(true, "الملف آمن (لا يمكن التحقق من التوقيع)");
        }

        /// <summary>
        /// التحقق من صحة الملفات النصية (JSON, XML, TXT, CSV)
        /// </summary>
        private async Task<ValidationResult> ValidateTextFileContentAsync(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLower();
            var content = await System.IO.File.ReadAllTextAsync(filePath, Encoding.UTF8);

            // تحديد الـ Encoding المسموح
            var allowedEncodings = new[] { "utf-8", "utf-16", "windows-1256", "iso-8859-1" };
            // يمكنك تحديد الـ Encoding الفعلي باستخدام مكتبة مثل Ude.CharsetDetector

            try
            {
                switch (extension)
                {
                    case ".json":
                        return await ValidateJsonAsync(content);
                    case ".xml":
                        return await ValidateXmlAsync(content);
                    case ".csv":
                        return await ValidateCsvAsync(content);
                    case ".txt":
                    case ".md":
                    case ".log":
                        return await ValidateTextAsync(content);
                    default:
                        // إذا كان امتداداً نصياً غير معروف، نسمح به
                        return new ValidationResult(true, "ملف نصي صالح");
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"❌ خطأ في فحص الملف النصي: {Path.GetFileName(filePath)}");
                return new ValidationResult(true, "الملف النصي مقبول ولم يتم فحص التوقيع");
            }
        }

        /// <summary>
        /// التحقق من صحة JSON
        /// </summary>
        private async Task<ValidationResult> ValidateJsonAsync(string content)
        {
            try
            {
                // 1. فحص JSON باستخدام parser
                //using var document = JsonDocument.Parse(content);

                // 2. فحص الحجم (منع JSON كبير جداً)
                if (content.Length > 10 * 1024 * 1024) // 10 MB
                {
                    return new ValidationResult(false, "ملف JSON كبير جداً");
                }

                // 2. فحص JSON باستخدام parser (مع منع العمق الزائد)
                using var document = JsonDocument.Parse(content, new JsonDocumentOptions
                {
                    MaxDepth = 100, // منع هجمات Recursion (متوفر في .NET Core 3.0+)
                    AllowTrailingCommas = true,
                    CommentHandling = JsonCommentHandling.Skip
                });

                // 4. فحص المحتوى الخبيث
                var contentLower = content.ToLower();
                var maliciousPatterns = new[]
                {
                    "javascript:", "eval(", "function(", "alert(",
                    "document.cookie", "window.location", "setTimeout(",
                    "setInterval(", "innerHTML", "outerHTML", "createelement"
                };

                if (maliciousPatterns.Any(p => contentLower.Contains(p)))
                {
                    //_logger.LogWarning($"🚨 محتوى خبيث في JSON");
                    return new ValidationResult(false, "JSON يحتوي على محتوى غير مسموح");
                }

                // 4. فحص حجم JSON (عدد العناصر)
                var elementCount = CountJsonElements(document.RootElement);
                if (elementCount > 10000)
                {
                    //_logger.LogWarning($"⚠️ JSON كبير جداً: {elementCount} عنصر");
                    return new ValidationResult(false, "JSON يحتوي على عدد كبير جداً من العناصر");
                }

                return new ValidationResult(true, "JSON صالح");
            }
            catch (JsonException ex)
            {
                //_logger.LogWarning($"⚠️ JSON غير صالح: {ex.Message}");
                return new ValidationResult(false, $"تنسيق JSON غير صحيح: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"ولكن مسموح JSON غير صالح: {ex.Message}");
                return new ValidationResult(true, "قبول الملف ولم يتم فحص توقع جيسون");
            }
        }

        /// <summary>
        /// التحقق من صحة XML
        /// </summary>
        private async Task<ValidationResult> ValidateXmlAsync(string content)
        {
            try
            {
                // 1. فحص الحجم
                if (content.Length > 10 * 1024 * 1024) // 10 MB
                {
                    return new ValidationResult(false, "ملف XML كبير جداً");
                }

                var depth = GetXmlDepth(content);
                if (depth > 100)
                {
                    //_logger.LogWarning($"⚠️ عمق XML كبير جداً: {depth}");
                    return new ValidationResult(false, "عمق XML كبير جداً");
                }
                // 2. إعدادات آمنة لـ XML
                var settings = new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,           // منع DTD (XXE attacks)
                    XmlResolver = null,                               // منع الـ External Entities
                    MaxCharactersFromEntities = 1000,                 // منع هجمات Entities Expansion
                    CheckCharacters = true,
                    IgnoreWhitespace = true,
                    IgnoreComments = true,
                    IgnoreProcessingInstructions = true
                };

                // 3. فحص XML باستخدام parser
                using var stringReader = new StringReader(content);
                using var xmlReader = XmlReader.Create(stringReader, settings);

                var document = XDocument.Load(xmlReader);



                // 4. فحص وجود عناصر خطيرة
                var dangerousElements = new[] { "script", "iframe", "object", "embed", "applet" };
                foreach (var elem in dangerousElements)
                {
                    if (document.Descendants(elem).Any())
                    {
                        //_logger.LogWarning($"🚨 عنصر خطير في XML: {elem}");
                        return new ValidationResult(false, $"XML يحتوي على عنصر غير مسموح: {elem}");
                    }
                }

                // 5. فحص الـ Attributes الخطيرة
                var dangerousAttributes = new[] { "onclick", "onload", "onerror", "onmouseover" };
                foreach (var attr in dangerousAttributes)
                {
                    if (document.Descendants().Any(e => e.Attribute(attr) != null))
                    {
                        //_logger.LogWarning($"🚨 Attribute خطير في XML: {attr}");
                        return new ValidationResult(false, $"XML يحتوي على Attribute غير مسموح: {attr}");
                    }
                }

                // 6. فحص عدد العناصر (منع هجمات Billion Laughs)
                var elementCount = document.Descendants().Count();
                if (elementCount > 10000)
                {
                    //_logger.LogWarning($"⚠️ XML كبير جداً: {elementCount} عنصر");
                    return new ValidationResult(false, "XML يحتوي على عدد كبير جداً من العناصر");
                }
                return new ValidationResult(true, "XML صالح");
            }
            catch (XmlException ex)
            {
                //_logger.LogWarning($"⚠️ XML غير صالح: {ex.Message}");
                return new ValidationResult(false, "تنسيق XML غير صحيح");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $" خطأ في فحص XML");
                return new ValidationResult(true, "قبول ملف xml بدون تحقق التوقيع");
            }
        }

        /// <summary>
        /// التحقق من صحة CSV
        /// </summary>
        private async Task<ValidationResult> ValidateCsvAsync(string content)
        {
            try
            {
                // 1. فحص الحجم
                if (content.Length > 10 * 1024 * 1024) // 10 MB
                {
                    return new ValidationResult(false, "ملف CSV كبير جداً");
                }

                // 2. فحص الأحرف غير المسموحة
                var invalidChars = new[] { '\0', '\x1A' };
                if (content.Any(c => invalidChars.Contains(c)))
                {
                    return new ValidationResult(false, "CSV يحتوي على أحرف غير مسموحة");
                }

                // 3. فحص المحتوى الخبيث
                var contentLower = content.ToLower();
                var maliciousPatterns = new[]
                {
                    "javascript:", "eval(", "function(", "alert(",
                    "cmd.exe", "powershell", "wscript", "cscript",
                    "createobject", "shell", "exec"
                };

                if (maliciousPatterns.Any(p => contentLower.Contains(p)))
                {
                    //_logger.LogWarning($"🚨 محتوى خبيث في CSV");
                    return new ValidationResult(false, "CSV يحتوي على محتوى غير مسموح");
                }

                // 4. فحص عدد الأعمدة (اختياري)
                var lines = content.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                if (lines.Length > 0)
                {
                    var firstLineColumns = lines[0].Split(',').Length;
                    foreach (var line in lines.Skip(1).Take(Math.Min(10, lines.Length - 1)))
                    {
                        var columns = line.Split(',').Length;
                        if (columns != firstLineColumns)
                        {
                            _logger.LogWarning($"⚠️ عدد الأعمدة غير متسق في CSV");
                            // نسمح به لكن نسجل تحذير
                        }
                    }
                }

                return new ValidationResult(true, "CSV صالح");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $" خطأ في فحص CSV");
                return new ValidationResult(true, "قبول ملف csv مع عدم التحقق من التوقيع");
            }
        }

        /// <summary>
        /// التحقق من الملفات النصية العادية
        /// </summary>
        private async Task<ValidationResult> ValidateTextAsync(string content)
        {
            try
            {
                // 1. فحص الحجم
                if (content.Length > 10 * 1024 * 1024) // 10 MB
                {
                    return new ValidationResult(false, "الملف النصي كبير جداً");
                }

                // 2. فحص المحتوى الخبيث
                var contentLower = content.ToLower();
                var maliciousPatterns = new[]
                {
                    "javascript:", "eval(", "function(", "alert(",
                    "document.cookie", "window.location", "setTimeout(",
                    "setInterval(", "innerHTML", "outerHTML", "createelement",
                    "cmd.exe", "powershell", "wscript", "cscript",
                    "createobject", "shell", "exec", "system(",
                    "<?php", "<%", "<%@", "import ", "require "
                };

                if (maliciousPatterns.Any(p => contentLower.Contains(p)))
                {
                    //_logger.LogWarning($"🚨 محتوى خبيث في الملف النصي");
                    return new ValidationResult(false, "الملف النصي يحتوي على محتوى غير مسموح");
                }

                return new ValidationResult(true, "ملف نصي صالح");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $" خطأ في فحص الملف النصي");
                return new ValidationResult(true, "قبول الملف النصي مع عدم التحقق من التوقيع");
            }
        }

        /// <summary>
        /// حساب عمق XML يدوياً (بدلاً من MaxDepth)
        /// </summary>
        private int GetXmlDepth(string content)
        {
            var maxDepth = 0;
            var currentDepth = 0;
            var inTag = false;
            var isClosing = false;

            for (int i = 0; i < content.Length; i++)
            {
                if (content[i] == '<')
                {
                    inTag = true;
                    isClosing = content.Length > i + 1 && content[i + 1] == '/';
                }
                else if (content[i] == '>' && inTag)
                {
                    inTag = false;
                    if (!isClosing && content.Length > i && content[i - 1] != '/')
                    {
                        currentDepth++;
                        maxDepth = Math.Max(maxDepth, currentDepth);
                    }
                    else if (isClosing)
                    {
                        currentDepth--;
                        isClosing = false;
                    }
                }
            }

            return maxDepth;
        }

        /// <summary>
        /// حساب عدد العناصر في JSON (لمنع JSON كبير جداً)
        /// </summary>
        private int CountJsonElements(JsonElement element)
        {
            var count = 0;

            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    count++;
                    foreach (var property in element.EnumerateObject())
                    {
                        count += CountJsonElements(property.Value);
                    }
                    break;

                case JsonValueKind.Array:
                    count++;
                    foreach (var item in element.EnumerateArray())
                    {
                        count += CountJsonElements(item);
                    }
                    break;

                default:
                    count++;
                    break;
            }

            return count;
        }
    }
}