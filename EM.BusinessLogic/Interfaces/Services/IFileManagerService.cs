using EM.BusinessLogic.FileManager.Base;
using System.IO;
using System.Web;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface IFileManagerService
    {
        FileManagerResponse FileOperations(int companyId, FileManagerDirectoryContent args);
        FileManagerResponse Upload(int companyId, HttpFileCollection uploadFiles, string path, string action);
        FileManagerResponse Download(int companyId, FileManagerDirectoryContent request);
    }
}
