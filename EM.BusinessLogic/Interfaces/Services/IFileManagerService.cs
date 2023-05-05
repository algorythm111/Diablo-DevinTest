using EM.BusinessLogic.FileManager.Base;
using System.IO;
using System.Web;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface IFileManagerService
    {
        FileManagerResponse FileOperations(int companyId, string basePath, FileManagerDirectoryContent args);
        FileManagerResponse Upload(int companyId, string basePath, HttpFileCollection uploadFiles, string path, string action);
        FileManagerResponse Download(int companyId, string basePath, FileManagerDirectoryContent request);
    }
}
