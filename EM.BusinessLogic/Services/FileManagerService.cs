using EM.BusinessLogic.FileManager;
using EM.BusinessLogic.FileManager.Base;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using NewRelic.Api.Agent;
using System.Collections.Generic;
using System.IO;
using System.Web;

namespace EM.BusinessLogic.Services
{
    public class FileManagerService : IFileManagerService
    {
        private readonly IFileManagerRepository _fileManagerRepository;
        private readonly IPhysicalFileProviderBase _physicalFileProvider;
        private string _basePath;

        public FileManagerService(IFileManagerRepository fileManagerRepository, IPhysicalFileProviderBase physicalFileProvider)
        {
            _fileManagerRepository = fileManagerRepository;
            _physicalFileProvider = physicalFileProvider;
        }

        private void SetRootFolder(int companyId, string basePath)
        {
            _basePath = basePath;
            var rootFolder = _fileManagerRepository.GetRootFolder(companyId);
            var path = Path.Combine(_basePath, rootFolder);
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
            _physicalFileProvider.RootFolder(path);
        }

        [Transaction]
        public FileManagerResponse FileOperations(int companyId, string basePath, FileManagerDirectoryContent args)
        {
            SetRootFolder(companyId, basePath);
            switch (args.Action)
            {
                case "read":
                    // reads the file(s) or folder(s) from the given path.
                    return _physicalFileProvider.GetFiles(args.Path, args.ShowHiddenItems);
                case "delete":
                    // deletes the selected file(s) or folder(s) from the given path.
                    return _physicalFileProvider.Delete(args.Path, args.Names);
                case "copy":
                    // copies the selected file(s) or folder(s) from a path and then pastes them into a given target path.
                    return _physicalFileProvider.Copy(args.Path, args.TargetPath, args.Names, args.RenameFiles, args.TargetData);
                case "move":
                    // cuts the selected file(s) or folder(s) from a path and then pastes them into a given target path.
                    return _physicalFileProvider.Move(args.Path, args.TargetPath, args.Names, args.RenameFiles, args.TargetData);
                case "details":
                    // gets the details of the selected file(s) or folder(s).
                    return _physicalFileProvider.Details(args.Path, args.Names, args.Data);
                case "create":
                    // creates a new folder in a given path.
                    return _physicalFileProvider.Create(args.Path, args.Name);
                case "search":
                    // gets the list of file(s) or folder(s) from a given path based on the searched key string.
                    return _physicalFileProvider.Search(args.Path, args.SearchString, args.ShowHiddenItems, args.CaseSensitive);
                case "rename":
                    // renames a file or folder.
                    return _physicalFileProvider.Rename(args.Path, args.Name, args.NewName, false, true, args.Data);
            }

            return new FileManagerResponse
            {
                Error = new ErrorDetails { Code = "400", Message = "Invalid action." }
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
                        var newDirectoryPath = Path.Combine(_basePath + path, folders[i]);
                        if (!Directory.Exists(newDirectoryPath))
                        {
                            _physicalFileProvider.Create(path, folders[i]);
                        }

                        path += folders[i] + "/";
                    }
                }
            }

            var files = new List<HttpPostedFileBase>();
            for (var i = 0; i < uploadFiles.Count; i++)
            {
                files.Add(new HttpPostedFileWrapper(uploadFiles[i]));
            }

            return _physicalFileProvider.Upload(path, files, action, null);
        }

        [Transaction]
        public (FileStream, string) Download(int companyId, string basePath, FileManagerDirectoryContent request)
        {
            SetRootFolder(companyId, basePath);
            return _physicalFileProvider.Download(request.Path, request.Names, request.Data);
        }
    }
}
