using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Files
{
    public class FileDownloadResult(string filePath, string contentType, string fileName)
    {
        public string FilePath { get; } = filePath;
        public string ContentType { get; } = contentType;
        public string FileName { get; } = fileName;
    }
}
