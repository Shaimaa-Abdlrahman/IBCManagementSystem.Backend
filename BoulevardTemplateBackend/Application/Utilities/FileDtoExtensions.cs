using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.Assets;

namespace Application.Utilities
{
    public static class FileDtoExtensions
    {
        private static readonly List<string> AllowedVideoExtensions = new List<string>
        {
            ".mp4", ".avi", ".mov", ".wmv", ".flv", ".m4v", ".webm"
        };

        private static readonly List<string> AllowedAudioExtensions = new List<string>
        {
            ".mp3", ".wav", ".ogg", ".aac", ".wma", ".flac", ".m4a", ".opus"
        };

        private static readonly List<string> AllowedImageExtensions = new List<string>
        {
            ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".svg", ".webp"
        };

        public static bool IsVideoFile(this FileDto file)
        {
            var extension = Path.GetExtension(file.FileName).ToLower();
            return AllowedVideoExtensions.Contains(extension);
        }

        public static bool IsAudioFile(this FileDto file)
        {
            var extension = Path.GetExtension(file.FileName).ToLower();
            return AllowedAudioExtensions.Contains(extension);
        }

        public static bool IsImageFile(this FileDto file)
        {
            var extension = Path.GetExtension(file.FileName).ToLower();
            return AllowedImageExtensions.Contains(extension);
        }

        public static bool IsFile(this FileDto file)
        {
            var extension = Path.GetExtension(file.FileName).ToLower();
            if (!AllowedImageExtensions.Contains(extension)
                && !AllowedAudioExtensions.Contains(extension)
                && !AllowedVideoExtensions.Contains(extension)
                && extension != ".exe"
                && extension != ".bat")
                return true;

            return false;
        }
    }
}
