using Syncfusion.EJ2.FileManager.Base;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface IFileManagerService
    {
        FileManagerResponse FileOperations(int companyId, string basePath, FileManagerDirectoryContent args);
        FileManagerResponse Upload(int companyId, string basePath, HttpFileCollection uploadFiles, string path, string action);
        (FileStream, string) Download(int companyId, string basePath, FileManagerDirectoryContent request);
    }
}
