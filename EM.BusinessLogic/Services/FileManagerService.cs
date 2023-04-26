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
        private readonly IFileManagerRepository _fileManagerRepository;
        private readonly IPhysicalFileProviderBase _physicalFileProvider;

        public FileManagerService(IFileManagerRepository fileManagerRepository, IPhysicalFileProviderBase physicalFileProvider)
        {
            _fileManagerRepository = fileManagerRepository;
            _physicalFileProvider = physicalFileProvider;
        }

        private void SetRootFolder(int companyId, string basePath)
        {
            var rootFolder = _fileManagerRepository.GetRootFolder(companyId);
            var path = Path.Combine(basePath, rootFolder);
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
            _physicalFileProvider.RootFolder(path);
        }

        [Transaction]
        public FileManagerResponse FileOperations(int companyId, string basePath, FileManagerDirectoryContent args)
        {
            if (args.Action is FileOperation.Delete or FileOperation.Rename
                && string.IsNullOrEmpty(args.TargetPath) && string.IsNullOrEmpty(args.Path))
            {
                return new FileManagerResponse
                {
                    Error = new ErrorDetails { Code = "401", Message = "Restricted to modify the root folder." }
                };
            }

            SetRootFolder(companyId, basePath);

            return args.Action switch
            {
                FileOperation.Read =>
                    // reads the file(s) or folder(s) from the given path.
                    _physicalFileProvider.GetFiles(args.Path, args.ShowHiddenItems),
                FileOperation.Delete =>
                    // deletes the selected file(s) or folder(s) from the given path.
                    _physicalFileProvider.Delete(args.Path, args.Names),
                FileOperation.Copy =>
                    // copies the selected file(s) or folder(s) from a path and then pastes them into a given target path.
                    _physicalFileProvider.Copy(args.Path, args.TargetPath, args.Names, args.RenameFiles,
                        args.TargetData),
                FileOperation.Move =>
                    // cuts the selected file(s) or folder(s) from a path and then pastes them into a given target path.
                    _physicalFileProvider.Move(args.Path, args.TargetPath, args.Names, args.RenameFiles,
                        args.TargetData),
                FileOperation.Details =>
                    // gets the details of the selected file(s) or folder(s).
                    _physicalFileProvider.Details(args.Path, args.Names, args.Data),
                FileOperation.Create =>
                    // creates a new folder in a given path.
                    _physicalFileProvider.Create(args.Path, args.Name),
                FileOperation.Search =>
                    // gets the list of file(s) or folder(s) from a given path based on the searched key string.
                    _physicalFileProvider.Search(args.Path, args.SearchString, args.ShowHiddenItems,
                        args.CaseSensitive),
                FileOperation.Rename =>
                    // renames a file or folder.
                    _physicalFileProvider.Rename(args.Path, args.Name, args.NewName, false, true, args.Data),
                _ => new FileManagerResponse { Error = new ErrorDetails { Code = "400", Message = "Invalid action." } }
            };
        }

        [Transaction]
        public FileManagerResponse Upload(int companyId, string basePath, HttpFileCollection uploadFiles, string path, string action)
        {
            SetRootFolder(companyId, basePath);
            for (var fileIndex = 0; fileIndex < uploadFiles.Count; fileIndex++)
            {
                var file = uploadFiles[fileIndex];
                var folders = (file.FileName).Split('/');
                // checking the folder upload
                if (folders.Length > 1)
                {
                    for (var i = 0; i < folders.Length - 1; i++)
                    {
                        var newDirectoryPath = Path.Combine(basePath + path, folders[i]);
                        if (!Directory.Exists(newDirectoryPath))
                        {
                            _physicalFileProvider.Create(path, folders[i]);
                        }

                        path += folders[i] + "/";
                    }
                }
            }

            return _physicalFileProvider.Upload(path, uploadFiles, action, null);
        }

        [Transaction]
        public (FileStream, string) Download(int companyId, string basePath, FileManagerDirectoryContent request)
        {
            SetRootFolder(companyId, basePath);
            return _physicalFileProvider.Download(request.Path, request.Names, request.Data);
        }
    }
}
