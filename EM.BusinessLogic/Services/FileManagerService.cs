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
        private string _contentRootPath;

        public FileManagerService(IFileManagerRepository fileManagerRepository, IPhysicalFileProviderBase physicalFileProvider)
        {
            _fileManagerRepository = fileManagerRepository;
            _physicalFileProvider = physicalFileProvider;
        }

        private void SetRootFolder(int companyId, string basePath)
        {
            var rootFolder = _fileManagerRepository.GetRootFolder(companyId);
            var path = Path.Combine(basePath, rootFolder);
            _contentRootPath = path;
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
            _physicalFileProvider.RootFolder(_contentRootPath);
        }

        private bool IsValidPath(FileManagerDirectoryContent args)
        {
            var path = Path.Combine(_contentRootPath + Path.DirectorySeparatorChar,
                args.Path == "/" ? string.Empty : args.Path);
            var canonicalDestinationPath = Path.GetFullPath(path);

            if (!canonicalDestinationPath.StartsWith(_contentRootPath, StringComparison.Ordinal))
                return false;
            if (args.Names != null)
                foreach (var name in args.Names)
                {
                    path = Path.Combine(path + Path.DirectorySeparatorChar, name);
                    canonicalDestinationPath = Path.GetFullPath(path);
                    if (!canonicalDestinationPath.StartsWith(_contentRootPath, StringComparison.Ordinal))
                        return false;
                }

            if (args.RenameFiles != null)
                foreach (var name in args.RenameFiles)
                {
                    path = Path.Combine(path + Path.DirectorySeparatorChar, name);
                    canonicalDestinationPath = Path.GetFullPath(path);
                    if (!canonicalDestinationPath.StartsWith(_contentRootPath, StringComparison.Ordinal))
                        return false;
                }

            return true;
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

            SetRootFolder(companyId, basePath);
            if (!IsValidPath(args))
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
            SetRootFolder(companyId, basePath);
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
            SetRootFolder(companyId, basePath);
            return _physicalFileProvider.Download(request.Path, request.Names, request.Data);
        }
    }
}
