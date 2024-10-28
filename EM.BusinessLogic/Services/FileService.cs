using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Services
{
    public class FileService : IFileService
    {
        private readonly ICompanyRepository _companyRepository;

        public FileService(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }

        [Trace]
        public (byte[] content, string fileName, string contentType) GetOrCompressContent(int companyId, List<(byte[] content, string fileName, string contentType)> files)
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

            var company = _companyRepository.GetCompanyById(companyId);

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

                return (ms.ToArray(), $"{company.ClientCompanyId}_Documents_{DateTimeOffset.Now: yyyyMMdd}.zip", "application/zip");
            }
        }
    }
}
