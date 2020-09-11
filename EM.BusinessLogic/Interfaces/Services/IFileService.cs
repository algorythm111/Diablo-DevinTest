using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface IFileService
    {
        (byte[] content, string fileName, string contentType) GetOrCompressContent(int companyId, List<(byte[] content, string fileName, string contentType)> files);
    }
}
