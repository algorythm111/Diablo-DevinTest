using System;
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

        private string SetRootFolder(int companyId, string basePath)
        {
            var rootFolder = _fileManagerRepository.GetRootFolder(companyId);
            var contentRootPath = Path.Combine(basePath, rootFolder);
            _physicalFileProvider.RootFolder(contentRootPath);
            return contentRootPath;
        }

        private bool IsValidPath(string contentRootPath, string pathToValidate)
        {
            contentRootPath = contentRootPath + Path.DirectorySeparatorChar;
            var path = contentRootPath + (pathToValidate == "/" ? string.Empty : pathToValidate);
            var canonicalDestinationPath = Path.GetFullPath(path);

            return canonicalDestinationPath.StartsWith(contentRootPath, StringComparison.Ordinal);
        }

        [Transaction]
        public FileManagerResponse FileOperations(int companyId, string basePath, FileManagerDirectoryContent args)
        {
            if ((args.Action == FileOperation.Delete || args.Action == FileOperation.Rename)
                && string.IsNullOrEmpty(args.TargetPath) && string.IsNullOrEmpty(args.Path))
            {
                return new FileManagerResponse
                {
                    Error = new ErrorDetails { Code = "401", Message = "Restricted to modify the root folder." }
                };
            }

            var contentRootPath = SetRootFolder(companyId, basePath);
            if (!IsValidPath(contentRootPath, args.Path))
                return new FileManagerResponse
                {
                    Error = new ErrorDetails { Code = "401", Message = "Invalid Path." }
                };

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
                        Error = new ErrorDetails { Code = "400", Message = "Invalid action." }
                    };
            }
        }

        [Transaction]
        public FileManagerResponse Upload(int companyId, string basePath, HttpFileCollection uploadFiles, string path, string action)
        {
            var contentRootPath = SetRootFolder(companyId, basePath);
            if (!IsValidPath(contentRootPath, path))
                return new FileManagerResponse
                {
                    Error = new ErrorDetails { Code = "401", Message = "Invalid Path." }
                };

            for (var fileIndex = 0; fileIndex < uploadFiles.Count; fileIndex++)
            {
                var file = uploadFiles[fileIndex];
                var folders = file.FileName.Split('/');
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

                        path += $"{folders[i]}/";
                    }
                }
            }

            return _physicalFileProvider.Upload(path, uploadFiles, action, null);
        }

        [Transaction]
        public (FileStream, string) Download(int companyId, string basePath, FileManagerDirectoryContent request)
        {
            var contentRootPath = SetRootFolder(companyId, basePath);
            if (!IsValidPath(contentRootPath, request.Path))
                throw new UnauthorizedAccessException("Invalid Path.");
            return _physicalFileProvider.Download(request.Path, request.Names, request.Data);
        }
    }
}
