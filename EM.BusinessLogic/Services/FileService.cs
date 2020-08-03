using EM.BusinessLogic.Interfaces.Services;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace EM.BusinessLogic.Services
{
    public class FileService : IFileService
    {
        public (byte[] content, string fileName, string contentType) GetOrCompressContent(List<(byte[] content, string fileName, string contentType)> files)
        {
            if (!files.Skip(1).Any())
            {
                var first = files.FirstOrDefault();
                if (string.IsNullOrEmpty(first.contentType))
                {
                    return (first.content, first.fileName, "application/octet-stream");
                }
                else
                {
                    return first;
                }
            }

            using (var ms = new MemoryStream())
            {
                using (var za = new ZipArchive(ms, ZipArchiveMode.Create))
                {
                    foreach ((byte[] data, string fileName, string contentType) file in files)
                    {
                        using (var zeStream = za.CreateEntry(file.fileName).Open())
                        using (var ms2 = new MemoryStream(file.data))
                        {
                            ms2.CopyTo(zeStream);
                        }
                    }
                }

                return (ms.ToArray(), "download.zip", "application/zip");
            }
        }
    }
}
