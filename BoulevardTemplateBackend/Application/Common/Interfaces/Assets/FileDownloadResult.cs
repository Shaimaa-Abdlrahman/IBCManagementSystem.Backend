using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Interfaces.Assets
{
    public class FileDownloadResult
    {
        public Stream Stream { get; set; }
        public string ContentType { get; set; }
        public string OriginalFileName { get; set; }
    }
}