using System;
using System.Configuration;
using EM.BusinessLogic.FileManager.Base;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using NewRelic.Api.Agent;
using System.IO;
using System.Web;

namespace EM.BusinessLogic.Services
{
    public class FileManagerService : IFileManagerService
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<FileManagerService>();
        private readonly IFileManagerRepository _fileManagerRepository;
        private readonly IPhysicalFileProviderBase _physicalFileProvider;

        public FileManagerService(IFileManagerRepository fileManagerRepository, IPhysicalFileProviderBase physicalFileProvider)
        {
            _fileManagerRepository = fileManagerRepository;
            _physicalFileProvider = physicalFileProvider;
        }

        private void SetRootFolder(int companyId)
        {
            try
            {
                var basePath = ConfigurationManager.AppSettings["File_Manager_Root_Dir"];
                var rootFolder = _fileManagerRepository.GetRootFolder(companyId);
                var contentRootPath = Path.Combine(basePath, rootFolder);
                _physicalFileProvider.RootFolder(contentRootPath);
            }
            catch(Exception ex) 
            {
                log.Error(ex, "File Manager: Error occurred while setting the root folder.");
            }
        }

        [Transaction]
        public FileManagerResponse FileOperations(int companyId, FileManagerDirectoryContent args)
        {
            if ((args.Action == FileOperation.Delete || args.Action == FileOperation.Rename)
                && string.IsNullOrEmpty(args.TargetPath) && string.IsNullOrEmpty(args.Path))
            {
                return new FileManagerResponse
                {
                    Error = new ErrorDetails { Code = 401, Message = "Restricted to modify the root folder." }
                };
            }

            SetRootFolder(companyId);

            switch (args.Action)
            {
                case FileOperation.Read:
                    // reads the file(s) or folder(s) from the given path.
                    return _physicalFileProvider.GetFiles(args.Path, args.ShowHiddenItems);
                case FileOperation.Delete:
                    // deletes the selected file(s) or folder(s) from the given path.
                    return _physicalFileProvider.Delete(args.Path, args.Names);
                case FileOperation.Copy:
                    // copies the selected file(s) or folder(s) from a path and then pastes them into a given target path.
                    return _physicalFileProvider.Copy(args.Path, args.TargetPath, args.Names, args.RenameFiles,
                        args.TargetData);
                case FileOperation.Move:
                    // cuts the selected file(s) or folder(s) from a path and then pastes them into a given target path.
                    return _physicalFileProvider.Move(args.Path, args.TargetPath, args.Names, args.RenameFiles,
                        args.TargetData);
                case FileOperation.Details:
                    // gets the details of the selected file(s) or folder(s).
                    return _physicalFileProvider.Details(args.Path, args.Names, args.Data);
                case FileOperation.Create:
                    // creates a new folder in a given path.
                    return _physicalFileProvider.Create(args.Path, args.Name);
                case FileOperation.Search:
                    // gets the list of file(s) or folder(s) from a given path based on the searched key string.
                    return _physicalFileProvider.Search(args.Path, args.SearchString, args.ShowHiddenItems,
                        args.CaseSensitive);
                case FileOperation.Rename:
                    // renames a file or folder.
                    return _physicalFileProvider.Rename(args.Path, args.Name, args.NewName, false, true, args.Data);

                default:
                    return new FileManagerResponse
                    {
                        Error = new ErrorDetails { Code = 400, Message = "Invalid action." }
                    };
            }
        }

        [Transaction]
        public FileManagerResponse Upload(int companyId, HttpFileCollection uploadFiles, string path, string action)
        {
            SetRootFolder(companyId);
            return _physicalFileProvider.Upload(path, uploadFiles, action, null);
        }

        [Transaction]
        public FileManagerResponse Download(int companyId, FileManagerDirectoryContent request)
        {
            SetRootFolder(companyId);
            return _physicalFileProvider.Download(request.Path, request.Names, request.Data);
        }
    }
}
