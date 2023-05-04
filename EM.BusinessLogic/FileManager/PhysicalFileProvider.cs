using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using EM.BusinessLogic.FileManager.Base;

namespace EM.BusinessLogic.FileManager
{
    public class PhysicalFileProvider : IPhysicalFileProviderBase
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<PhysicalFileProvider>();
        private string _contentRootPath;
        private readonly string[] _allowedExtension = new string[] { "*" };
        private readonly AccessDetails _accessDetails = new AccessDetails();
        private string _hostPath;
        private string _hostName;
        private string _accessMessage = string.Empty;

        #region Public APIs
        public void RootFolder(string contentRootPath)
        {
            if (string.IsNullOrEmpty(contentRootPath))
                throw new ArgumentNullException(nameof(contentRootPath));

            Directory.CreateDirectory(contentRootPath);

            _contentRootPath = contentRootPath;
            _hostName = new Uri(_contentRootPath).Host;
            if (!string.IsNullOrEmpty(_hostName))
            {
                _hostPath = Path.DirectorySeparatorChar + _hostName + Path.DirectorySeparatorChar +
                           _contentRootPath.Substring(
                               _contentRootPath.ToLower().IndexOf(_hostName, StringComparison.Ordinal) + _hostName.Length + 1);
            }
        }
        public FileManagerResponse GetFiles(string path, bool showHiddenItems, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            try
            {
                if (path == null) path = string.Empty;

                var fullPath = _contentRootPath + path;
                fullPath = fullPath.Replace("../", "");
                var directory = new DirectoryInfo(fullPath);
                var extensions = _allowedExtension;
                var cwd = new FileManagerDirectoryContent();
                var rootPath = string.IsNullOrEmpty(_hostPath) ? _contentRootPath : new DirectoryInfo(_hostPath).FullName;
                var parentPath = string.IsNullOrEmpty(_hostPath)
                    ? directory.Parent.FullName
                    : new DirectoryInfo(_hostPath + (path != "/" ? path : "")).Parent.FullName;
                cwd.Name = string.IsNullOrEmpty(_hostPath) ? directory.Name : new DirectoryInfo(_hostPath + path).Name;
                cwd.Size = 0;
                cwd.IsFile = false;
                cwd.DateModified = directory.LastWriteTime;
                cwd.DateCreated = directory.CreationTime;
                cwd.HasChild = CheckChild(directory.FullName);
                cwd.Type = directory.Extension;
                cwd.FilterPath = GetRelativePath(rootPath, parentPath + Path.DirectorySeparatorChar);
                cwd.Permission = GetPathPermission(path);
                fileManagerResponse.CWD = cwd;
                if (!HasAccess(directory.FullName) || (cwd.Permission != null && !cwd.Permission.Read))
                {
                    fileManagerResponse.Files = null;
                    _accessMessage = cwd.Permission.Message;
                    throw new UnauthorizedAccessException("'" + cwd.Name + "' is not accessible. You need permission to perform the read action.");
                }
                fileManagerResponse.Files = ReadDirectories(directory, showHiddenItems);
                fileManagerResponse.Files = fileManagerResponse.Files.Concat(ReadFiles(directory, extensions, showHiddenItems));
                return fileManagerResponse;
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while retrieving file(s) or Folder(s).";
                log.Error(ex, msgTemplate);

                var errorDetails = new ErrorDetails { Code = 417, Message = msgTemplate };

                if (ex.GetType().Name == nameof(UnauthorizedAccessException))
                {
                    errorDetails.Code = 401;
                    errorDetails.Message = ex.Message;
                    if (errorDetails.Code == 401 && !string.IsNullOrEmpty(_accessMessage)) errorDetails.Message = _accessMessage;
                }

                fileManagerResponse.Error = errorDetails;
                return fileManagerResponse;
            }
        }
        public FileManagerResponse Create(string path, string name, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            try
            {

                var pathPermission = GetPathPermission(path);
                if (pathPermission != null && (!pathPermission.Read || !pathPermission.WriteContents))
                {
                    _accessMessage = pathPermission.Message;
                    throw new UnauthorizedAccessException("'" + GetFileNameFromPath(path) + "' is not accessible. You need permission to perform the writeContents action.");
                }

                var newDirectoryPath = Path.Combine(_contentRootPath + path, name);
                newDirectoryPath = newDirectoryPath.Replace("../", "");

                bool directoryExist = Directory.Exists(newDirectoryPath);

                if (directoryExist)
                {
                    var exist = new DirectoryInfo(newDirectoryPath);
                    var er = new ErrorDetails();
                    er.Code = 400;
                    er.Message = "A file or folder with the name " + exist.Name.ToString() + " already exists.";
                    fileManagerResponse.Error = er;

                    return fileManagerResponse;
                }

                var physicalPath = GetPath(path);
                Directory.CreateDirectory(newDirectoryPath);
                var directory = new DirectoryInfo(newDirectoryPath);
                var createData = new FileManagerDirectoryContent();
                createData.Name = directory.Name;
                createData.IsFile = false;
                createData.Size = 0;
                createData.DateModified = directory.LastWriteTime;
                createData.DateCreated = directory.CreationTime;
                createData.HasChild = CheckChild(directory.FullName);
                createData.Type = directory.Extension;
                createData.Permission = GetPermission(physicalPath, directory.Name, false);
                var newData = new FileManagerDirectoryContent[] { createData };
                fileManagerResponse.Files = newData;
                return fileManagerResponse;
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while creating a folder.";
                log.Error(ex, msgTemplate);

                var errorDetails = new ErrorDetails { Code = 417, Message = msgTemplate };

                if (ex.GetType().Name == nameof(UnauthorizedAccessException))
                {
                    errorDetails.Code = 401;
                    errorDetails.Message = ex.Message;
                    if (errorDetails.Code == 401 && !string.IsNullOrEmpty(_accessMessage)) errorDetails.Message = _accessMessage;
                }

                fileManagerResponse.Error = errorDetails;
                return fileManagerResponse;
            }
        }
        public FileManagerResponse Details(string path, string[] names, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            try
            {
                FileDetails detailFiles;
                if (names.Length == 0 || names.Length == 1)
                {
                    if (path == null) path = string.Empty;
                    string fullPath;
                    if (names.Length == 0)
                    {
                        fullPath = (_contentRootPath + path.Substring(0, path.Length - 1));
                    }
                    else if (string.IsNullOrEmpty(names[0]))
                    {
                        fullPath = (_contentRootPath + path);
                    }
                    else
                    {
                        fullPath = Path.Combine(_contentRootPath + path, names[0]);
                        fullPath = fullPath.Replace("../", "");
                    }
                    var physicalPath = GetPath(path);
                    var directory = new DirectoryInfo(fullPath);
                    var info = new FileInfo(fullPath);
                    var fileDetails = new FileDetails();
                    var baseDirectory = new DirectoryInfo(string.IsNullOrEmpty(_hostPath) ? _contentRootPath : _hostPath);
                    fileDetails.Name = info.Name == "" ? directory.Name : info.Name;
                    fileDetails.IsFile = (File.GetAttributes(fullPath) & FileAttributes.Directory) != FileAttributes.Directory;
                    fileDetails.Size = (File.GetAttributes(fullPath) & FileAttributes.Directory) != FileAttributes.Directory ? ByteConversion(info.Length).ToString() : ByteConversion(GetDirectorySize(new DirectoryInfo(fullPath), 0)).ToString();
                    fileDetails.Created = info.CreationTime;
                    fileDetails.Location = GetRelativePath(string.IsNullOrEmpty(_hostName) ? baseDirectory.Parent.FullName : baseDirectory.Parent.FullName + Path.DirectorySeparatorChar, info.FullName).Substring(1);
                    fileDetails.Modified = info.LastWriteTime;
                    fileDetails.Permission = GetPermission(physicalPath, fileDetails.Name, fileDetails.IsFile);
                    detailFiles = fileDetails;
                }
                else
                {
                    bool isVariousFolders = false;
                    string relativePath = "";
                    string previousPath = "";
                    string previousName = "";
                    FileDetails fileDetails = new FileDetails();
                    fileDetails.Size = "0";
                    DirectoryInfo baseDirectory = new DirectoryInfo(string.IsNullOrEmpty(_hostPath) ? _contentRootPath : _hostPath);
                    string parentPath = baseDirectory.Parent.FullName;
                    string baseDirectoryParentPath = string.IsNullOrEmpty(_hostName) ? parentPath : parentPath + Path.DirectorySeparatorChar;
                    for (int i = 0; i < names.Length; i++)
                    {
                        string fullPath = "";
                        if (names[i] == null)
                        {
                            fullPath = (_contentRootPath + path);
                        }
                        else
                        {
                            fullPath = Path.Combine(_contentRootPath + path, names[i]);
                            fullPath = fullPath.Replace("../", "");
                        }
                        FileInfo info = new FileInfo(fullPath);
                        fileDetails.Name = previousName == "" ? previousName = data[i].Name : previousName = previousName + ", " + data[i].Name;
                        fileDetails.Size = (long.Parse(fileDetails.Size) + (((File.GetAttributes(fullPath) & FileAttributes.Directory) != FileAttributes.Directory) ? info.Length : GetDirectorySize(new DirectoryInfo(fullPath), 0))).ToString();
                        relativePath = GetRelativePath(baseDirectoryParentPath, info.Directory.FullName);
                        previousPath = previousPath == "" ? relativePath : previousPath;
                        if (previousPath == relativePath && !isVariousFolders)
                        {
                            previousPath = relativePath;
                        }
                        else
                        {
                            isVariousFolders = true;
                        }
                    }
                    fileDetails.Size = ByteConversion(long.Parse(fileDetails.Size)).ToString();
                    fileDetails.MultipleFiles = true;
                    detailFiles = fileDetails;
                }
                fileManagerResponse.Details = detailFiles;
                return fileManagerResponse;
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while retrieving file(s) or Folder(s) details.";
                log.Error(ex, msgTemplate);

                var errorDetails = new ErrorDetails { Code = 417, Message = msgTemplate };

                if (ex.GetType().Name == nameof(UnauthorizedAccessException))
                {
                    errorDetails.Code = 401;
                    errorDetails.Message = ex.Message;
                    if (errorDetails.Code == 401 && !string.IsNullOrEmpty(_accessMessage)) errorDetails.Message = _accessMessage;
                }

                fileManagerResponse.Error = errorDetails;
                return fileManagerResponse;
            }
        }
        public FileManagerResponse Delete(string path, string[] names, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            List<FileManagerDirectoryContent> removedFiles = new List<FileManagerDirectoryContent>();
            try
            {
                string physicalPath = GetPath(path);
                string result = String.Empty;
                for (int i = 0; i < names.Length; i++)
                {
                    bool IsFile = !IsDirectory(physicalPath, names[i]);
                    AccessPermission permission = GetPermission(physicalPath, names[i], IsFile);
                    if (permission != null && (!permission.Read || !permission.Write))
                    {
                        _accessMessage = permission.Message;
                        throw new UnauthorizedAccessException("'" + GetFileNameFromPath(path + names[i]) + "' is not accessible.  you need permission to perform the write action.");
                    }
                }
                FileManagerDirectoryContent removingFile;
                for (int i = 0; i < names.Length; i++)
                {
                    string fullPath = Path.Combine((_contentRootPath + path), names[i]);
                    fullPath = fullPath.Replace("../", "");
                    DirectoryInfo directory = new DirectoryInfo(fullPath);
                    if (!string.IsNullOrEmpty(names[i]))
                    {
                        FileAttributes attr = File.GetAttributes(fullPath);
                        removingFile = GetFileDetails(fullPath);
                        //detect whether its a directory or file
                        if ((attr & FileAttributes.Directory) == FileAttributes.Directory)
                        {
                            result = DeleteDirectory(fullPath);
                        }
                        else
                        {
                            try
                            {
                                File.Delete(fullPath);
                            }
                            catch (Exception e)
                            {
                                if (e.GetType().Name == "UnauthorizedAccessException")
                                {
                                    result = fullPath;
                                }
                                else
                                {
                                    throw;
                                }
                            }
                        }
                        if (result != String.Empty)
                        {
                            break;

                        }
                        removedFiles.Add(removingFile);
                    }
                    else
                    {
                        throw new ArgumentNullException("name should not be null");
                    }
                }
                fileManagerResponse.Files = removedFiles;
                if (result != String.Empty)
                {
                    string deniedPath = result.Substring(_contentRootPath.Length);
                    ErrorDetails er = new ErrorDetails();
                    er.Message = "'" + GetFileNameFromPath(deniedPath) + "' is not accessible.  you need permission to perform the write action.";
                    er.Code = 401;
                    if ((er.Code == 401) && !string.IsNullOrEmpty(_accessMessage)) { er.Message = _accessMessage; }
                    fileManagerResponse.Error = er;
                    return fileManagerResponse;
                }
                else
                {
                    return fileManagerResponse;
                }
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while deleting file(s) or Folder(s).";
                log.Error(ex, msgTemplate);

                var errorDetails = new ErrorDetails { Code = 417, Message = msgTemplate };

                if (ex.GetType().Name == nameof(UnauthorizedAccessException))
                {
                    errorDetails.Code = 401;
                    errorDetails.Message = ex.Message;
                    if (errorDetails.Code == 401 && !string.IsNullOrEmpty(_accessMessage)) errorDetails.Message = _accessMessage;
                }

                fileManagerResponse.Error = errorDetails;
                return fileManagerResponse;
            }
        }
        public FileManagerResponse Rename(string path, string name, string newName, bool replace = false, bool showFileExtension = true, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            try
            {
                string physicalPath = GetPath(path);
                if (!showFileExtension)
                {
                    name = name + data[0].Type;
                    newName = newName + data[0].Type;
                }
                bool IsFile = !IsDirectory(physicalPath, name);
                AccessPermission permission = GetPermission(physicalPath, name, IsFile);
                if (permission != null && (!permission.Read || !permission.Write))
                {
                    _accessMessage = permission.Message;
                    throw new UnauthorizedAccessException();
                }

                string tempPath = (_contentRootPath + path);
                tempPath = tempPath.Replace("../", "");
                string oldPath = Path.Combine(tempPath, name);
                string newPath = Path.Combine(tempPath, newName);
                FileAttributes attr = File.GetAttributes(oldPath);

                FileInfo info = new FileInfo(oldPath);
                bool isFile = (File.GetAttributes(oldPath) & FileAttributes.Directory) != FileAttributes.Directory;
                if (isFile)
                {
                    if (File.Exists(newPath) && !oldPath.Equals(newPath, StringComparison.OrdinalIgnoreCase))
                    {
                        FileInfo exist = new FileInfo(newPath);
                        ErrorDetails er = new ErrorDetails();
                        er.Code = 400;
                        er.Message = "Cannot rename " + exist.Name.ToString() + " to " + newName + ": destination already exists.";
                        fileManagerResponse.Error = er;
                        return fileManagerResponse;
                    }
                    info.MoveTo(newPath);
                }
                else
                {
                    bool directoryExist = Directory.Exists(newPath);
                    if (directoryExist && !oldPath.Equals(newPath, StringComparison.OrdinalIgnoreCase))
                    {
                        DirectoryInfo exist = new DirectoryInfo(newPath);
                        ErrorDetails er = new ErrorDetails();
                        er.Code = 400;
                        er.Message = "Cannot rename " + exist.Name.ToString() + " to " + newName + ": destination already exists.";
                        fileManagerResponse.Error = er;

                        return fileManagerResponse;
                    }
                    else if (oldPath.Equals(newPath, StringComparison.OrdinalIgnoreCase))
                    {
                        tempPath = Path.Combine(tempPath + "Syncfusion_TempFolder");
                        Directory.Move(oldPath, tempPath);
                        Directory.Move(tempPath, newPath);
                    }
                    else
                    {
                        Directory.Move(oldPath, newPath);
                    }
                }
                FileManagerDirectoryContent[] addedData = new[]{
                        GetFileDetails(newPath)
                    };
                fileManagerResponse.Files = addedData;
                return fileManagerResponse;
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while renaming file(s) or Folder(s).";
                log.Error(ex, msgTemplate);

                var errorDetails = new ErrorDetails { Code = 417, Message = msgTemplate };

                if (ex.GetType().Name == nameof(UnauthorizedAccessException))
                {
                    errorDetails.Code = 401;
                    errorDetails.Message = ex.Message;
                    if (errorDetails.Code == 401 && !string.IsNullOrEmpty(_accessMessage)) errorDetails.Message = _accessMessage;
                }

                fileManagerResponse.Error = errorDetails;
                return fileManagerResponse;
            }
        }
        public FileManagerResponse Copy(string path, string targetPath, string[] names, string[] renameFiles, FileManagerDirectoryContent targetData, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            try
            {
                string result = String.Empty;
                if (renameFiles == null)
                {
                    renameFiles = new string[0];
                }
                string physicalPath = GetPath(path);
                for (int i = 0; i < names.Length; i++)
                {
                    bool IsFile = !IsDirectory(physicalPath, names[i]);
                    AccessPermission permission = GetPermission(physicalPath, names[i], IsFile);
                    if (permission != null && (!permission.Read || !permission.Copy))
                    {
                        _accessMessage = permission.Message;
                        throw new UnauthorizedAccessException("'" + GetFileNameFromPath(path + names[i]) + "' is not accessible. You need permission to perform the copy action.");
                    }
                }
                AccessPermission PathPermission = GetPathPermission(targetPath);
                if (PathPermission != null && (!PathPermission.Read || !PathPermission.WriteContents))
                {
                    _accessMessage = PathPermission.Message;
                    throw new UnauthorizedAccessException("'" + GetFileNameFromPath(targetPath) + "' is not accessible. You need permission to perform the writeContents action.");
                }


                List<string> existFiles = new List<string>();
                List<string> missingFiles = new List<string>();
                List<FileManagerDirectoryContent> copiedFiles = new List<FileManagerDirectoryContent>();
                string tempPath = path;
                for (int i = 0; i < names.Length; i++)
                {
                    string fullname = names[i];
                    int name = names[i].LastIndexOf("/");
                    if (name >= 0)
                    {
                        path = tempPath + names[i].Substring(0, name + 1);
                        names[i] = names[i].Substring(name + 1);
                    }
                    else
                    {
                        path = tempPath;
                    }
                    string itemPath = Path.Combine(_contentRootPath + path, names[i]);
                    itemPath = itemPath.Replace("../", "");
                    if (Directory.Exists(itemPath) || File.Exists(itemPath))
                    {
                        if ((File.GetAttributes(itemPath) & FileAttributes.Directory) == FileAttributes.Directory)
                        {
                            string directoryName = names[i];
                            string oldPath = Path.Combine(_contentRootPath + path, directoryName);
                            oldPath = oldPath.Replace("../", "");
                            string newPath = Path.Combine(_contentRootPath + targetPath, directoryName);
                            newPath = newPath.Replace("../", "");
                            bool exist = Directory.Exists(newPath);
                            if (exist)
                            {
                                int index = -1;
                                if (renameFiles.Length > 0)
                                {
                                    index = Array.FindIndex(renameFiles, row => row.Contains(directoryName));
                                }
                                if ((newPath == oldPath) || (index != -1))
                                {
                                    newPath = DirectoryRename(newPath);
                                    result = DirectoryCopy(oldPath, newPath);
                                    if (result != String.Empty) { break; }
                                    FileManagerDirectoryContent detail = GetFileDetails(newPath);
                                    detail.PreviousName = names[i];
                                    copiedFiles.Add(detail);
                                }
                                else
                                {
                                    existFiles.Add(fullname);
                                }
                            }
                            else
                            {
                                result = DirectoryCopy(oldPath, newPath);
                                if (result != String.Empty) { break; }
                                FileManagerDirectoryContent detail = GetFileDetails(newPath);
                                detail.PreviousName = names[i];
                                copiedFiles.Add(detail);
                            }
                        }
                        else
                        {
                            string fileName = names[i];
                            string oldPath = Path.Combine(_contentRootPath + path, fileName);
                            oldPath = oldPath.Replace("../", "");
                            string newPath = Path.Combine(_contentRootPath + targetPath, fileName);
                            newPath = newPath.Replace("../", "");
                            bool fileExist = System.IO.File.Exists(newPath);
                            try
                            {

                                if (fileExist)
                                {
                                    int index = -1;
                                    if (renameFiles.Length > 0)
                                    {
                                        index = Array.FindIndex(renameFiles, row => row.Contains(fileName));
                                    }
                                    if ((newPath == oldPath) || (index != -1))
                                    {
                                        newPath = FileRename(newPath, fileName);
                                        File.Copy(oldPath, newPath);
                                        FileManagerDirectoryContent detail = GetFileDetails(newPath);
                                        detail.PreviousName = names[i];
                                        copiedFiles.Add(detail);
                                    }
                                    else
                                    {
                                        existFiles.Add(fullname);
                                    }
                                }
                                else
                                {
                                    if (renameFiles.Length > 0)
                                    {
                                        File.Delete(newPath);
                                    }
                                    File.Copy(oldPath, newPath);
                                    FileManagerDirectoryContent detail = GetFileDetails(newPath);
                                    detail.PreviousName = names[i];
                                    copiedFiles.Add(detail);
                                }
                            }
                            catch (Exception e)
                            {
                                if (e.GetType().Name == "UnauthorizedAccessException")
                                {
                                    result = newPath;
                                    break;
                                }
                                else
                                {
                                    throw;
                                }
                            }
                        }
                    }
                    else
                    {
                        missingFiles.Add(names[i]);
                    }
                }
                fileManagerResponse.Files = copiedFiles;
                if (result != String.Empty)
                {
                    string deniedPath = result.Substring(_contentRootPath.Length);
                    ErrorDetails er = new ErrorDetails();
                    er.Message = "'" + GetFileNameFromPath(deniedPath) + "' is not accessible. You need permission to perform the copy action.";
                    er.Code = 401;
                    fileManagerResponse.Error = er;
                    return fileManagerResponse;
                }

                if (existFiles.Count > 0)
                {
                    ErrorDetails er = new ErrorDetails();
                    er.FileExists = existFiles;
                    er.Code = 400;
                    er.Message = "File Already Exists";
                    fileManagerResponse.Error = er;
                }
                if (missingFiles.Count == 0)
                {
                    return fileManagerResponse;
                }
                else
                {
                    string namelist = missingFiles[0];
                    for (int k = 1; k < missingFiles.Count; k++)
                    {
                        namelist = namelist + ", " + missingFiles[k];
                    }
                    throw new FileNotFoundException(namelist + " not found in given location.");
                }
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while copying file(s) or Folder(s).";
                log.Error(ex, msgTemplate);

                var errorDetails = new ErrorDetails { Code = 417, Message = msgTemplate };

                if (ex.GetType().Name == nameof(UnauthorizedAccessException))
                {
                    errorDetails.Code = 401;
                    errorDetails.Message = ex.Message;
                    if (errorDetails.Code == 401 && !string.IsNullOrEmpty(_accessMessage)) errorDetails.Message = _accessMessage;
                }

                fileManagerResponse.Error = errorDetails;
                return fileManagerResponse;
            }
        }
        public FileManagerResponse Move(string path, string targetPath, string[] names, string[] renameFiles, FileManagerDirectoryContent targetData, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            try
            {
                string result = String.Empty;
                if (renameFiles == null)
                {
                    renameFiles = new string[0];
                }
                string physicalPath = GetPath(path);
                for (int i = 0; i < names.Length; i++)
                {
                    bool IsFile = !IsDirectory(physicalPath, names[i]);
                    AccessPermission permission = GetPermission(physicalPath, names[i], IsFile);
                    if (permission != null && (!permission.Read || !permission.Write))
                    {
                        _accessMessage = permission.Message;
                        throw new UnauthorizedAccessException("'" + GetFileNameFromPath(path + names[i]) + "' is not accessible. You need permission to perform the write action.");
                    }
                }
                AccessPermission PathPermission = GetPathPermission(targetPath);
                if (PathPermission != null && (!PathPermission.Read || !PathPermission.WriteContents))
                {
                    _accessMessage = PathPermission.Message;
                    throw new UnauthorizedAccessException("'" + GetFileNameFromPath(targetPath) + "' is not accessible. You need permission to perform the writeContents action.");
                }

                List<string> existFiles = new List<string>();
                List<string> missingFiles = new List<string>();
                List<FileManagerDirectoryContent> movedFiles = new List<FileManagerDirectoryContent>();
                string tempPath = path;
                for (int i = 0; i < names.Length; i++)
                {
                    string fullName = names[i];
                    int name = names[i].LastIndexOf("/");
                    if (name >= 0)
                    {
                        path = tempPath + names[i].Substring(0, name + 1);
                        names[i] = names[i].Substring(name + 1);
                    }
                    else
                    {
                        path = tempPath;
                    }
                    string itemPath = Path.Combine(_contentRootPath + path, names[i]);
                    itemPath = itemPath.Replace("../", "");
                    if (Directory.Exists(itemPath) || File.Exists(itemPath))
                    {
                        if ((File.GetAttributes(itemPath) & FileAttributes.Directory) == FileAttributes.Directory)
                        {
                            string directoryName = names[i];
                            string oldPath = Path.Combine(_contentRootPath + path, directoryName);
                            oldPath = oldPath.Replace("../", "");
                            string newPath = Path.Combine(_contentRootPath + targetPath, directoryName);
                            newPath = newPath.Replace("../", "");
                            bool exist = Directory.Exists(newPath);
                            if (exist)
                            {
                                int index = -1;
                                if (renameFiles.Length > 0)
                                {
                                    index = Array.FindIndex(renameFiles, row => row.Contains(directoryName));
                                }
                                if ((newPath == oldPath) || (index != -1))
                                {
                                    newPath = DirectoryRename(newPath);
                                    result = DirectoryCopy(oldPath, newPath);
                                    if (result != String.Empty) { break; }
                                    bool isExist = Directory.Exists(oldPath);
                                    if (isExist)
                                    {
                                        result = DeleteDirectory(oldPath);
                                        if (result != String.Empty) { break; }
                                    }
                                    FileManagerDirectoryContent detail = GetFileDetails(newPath);
                                    detail.PreviousName = names[i];
                                    movedFiles.Add(detail);
                                }
                                else
                                {
                                    existFiles.Add(fullName);
                                }
                            }
                            else
                            {
                                result = DirectoryCopy(oldPath, newPath);
                                if (result != String.Empty) { break; }
                                bool isExist = Directory.Exists(oldPath);
                                if (isExist)
                                {
                                    result = DeleteDirectory(oldPath);
                                    if (result != String.Empty) { break; }
                                }
                                FileManagerDirectoryContent detail = GetFileDetails(newPath);
                                detail.PreviousName = names[i];
                                movedFiles.Add(detail);
                            }
                        }
                        else
                        {
                            string fileName = names[i];
                            string oldPath = Path.Combine(_contentRootPath + path, fileName);
                            oldPath = oldPath.Replace("../", "");
                            string newPath = Path.Combine(_contentRootPath + targetPath, fileName);
                            newPath = newPath.Replace("../", "");
                            bool fileExist = File.Exists(newPath);
                            try
                            {

                                if (fileExist)
                                {
                                    int index = -1;
                                    if (renameFiles.Length > 0)
                                    {
                                        index = Array.FindIndex(renameFiles, row => row.Contains(fileName));
                                    }
                                    if ((newPath == oldPath) || (index != -1))
                                    {
                                        newPath = FileRename(newPath, fileName);
                                        File.Copy(oldPath, newPath);
                                        bool isExist = File.Exists(oldPath);
                                        if (isExist)
                                        {
                                            File.Delete(oldPath);
                                        }
                                        FileManagerDirectoryContent detail = GetFileDetails(newPath);
                                        detail.PreviousName = names[i];
                                        movedFiles.Add(detail);
                                    }
                                    else
                                    {
                                        existFiles.Add(fullName);
                                    }
                                }
                                else
                                {
                                    File.Copy(oldPath, newPath);
                                    bool isExist = File.Exists(oldPath);
                                    if (isExist)
                                    {
                                        File.Delete(oldPath);
                                    }
                                    FileManagerDirectoryContent detail = GetFileDetails(newPath);
                                    detail.PreviousName = names[i];
                                    movedFiles.Add(detail);
                                }

                            }
                            catch (Exception e)
                            {
                                if (e.GetType().Name == "UnauthorizedAccessException")
                                {
                                    result = newPath;
                                    break;
                                }
                                else
                                {
                                    throw;
                                }
                            }
                        }
                    }
                    else
                    {
                        missingFiles.Add(names[i]);
                    }
                }
                fileManagerResponse.Files = movedFiles;
                if (result != String.Empty)
                {
                    string deniedPath = result.Substring(_contentRootPath.Length);
                    ErrorDetails er = new ErrorDetails();
                    er.Message = "'" + GetFileNameFromPath(deniedPath) + "' is not accessible. You need permission to perform this action.";
                    er.Code = 401;
                    fileManagerResponse.Error = er;
                    return fileManagerResponse;
                }
                if (existFiles.Count > 0)
                {
                    ErrorDetails er = new ErrorDetails();
                    er.FileExists = existFiles;
                    er.Code = 400;
                    er.Message = "File Already Exists";
                    fileManagerResponse.Error = er;
                }
                if (missingFiles.Count == 0)
                {
                    return fileManagerResponse;
                }
                else
                {
                    string namelist = missingFiles[0];
                    for (int k = 1; k < missingFiles.Count; k++)
                    {
                        namelist = namelist + ", " + missingFiles[k];
                    }
                    throw new FileNotFoundException(namelist + " not found in given location.");
                }
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while moving file(s) or Folder(s).";
                log.Error(ex, msgTemplate);

                var errorDetails = new ErrorDetails { Code = 417, Message = msgTemplate };

                if (ex.GetType().Name == nameof(UnauthorizedAccessException))
                {
                    errorDetails.Code = 401;
                    errorDetails.Message = ex.Message;
                    if (errorDetails.Code == 401 && !string.IsNullOrEmpty(_accessMessage)) errorDetails.Message = _accessMessage;
                }

                fileManagerResponse.Error = errorDetails;
                return fileManagerResponse;
            }
        }
        public FileManagerResponse Search(string path, string searchString, bool showHiddenItems = false, bool caseSensitive = false, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            try
            {
                if (path == null) { path = string.Empty; };
                string searchWord = searchString;
                string searchPath = (_contentRootPath + path);
                DirectoryInfo directory = new DirectoryInfo(_contentRootPath + path);
                FileManagerDirectoryContent cwd = new FileManagerDirectoryContent();
                cwd.Name = directory.Name;
                cwd.Size = 0;
                cwd.IsFile = false;
                cwd.DateModified = directory.LastWriteTime;
                cwd.DateCreated = directory.CreationTime;
                string rootPath = string.IsNullOrEmpty(_hostPath) ? _contentRootPath : new DirectoryInfo(_hostPath).FullName;
                string parentPath = string.IsNullOrEmpty(_hostPath) ? directory.Parent.FullName : new DirectoryInfo(_hostPath + (path != "/" ? path : "")).Parent.FullName;
                cwd.HasChild = CheckChild(directory.FullName);
                cwd.Type = directory.Extension;
                cwd.FilterPath = GetRelativePath(rootPath, parentPath + Path.DirectorySeparatorChar);
                cwd.Permission = GetPathPermission(path);
                if (cwd.Permission != null && !cwd.Permission.Read)
                {
                    _accessMessage = cwd.Permission.Message;
                    throw new UnauthorizedAccessException("'" + GetFileNameFromPath(path) + "' is not accessible. You need permission to perform the read action.");
                }
                fileManagerResponse.CWD = cwd;

                List<FileManagerDirectoryContent> foundedFiles = new List<FileManagerDirectoryContent>();
                string[] extensions = _allowedExtension;
                DirectoryInfo searchDirectory = new DirectoryInfo(searchPath);
                List<FileInfo> files = new List<FileInfo>();
                List<DirectoryInfo> directories = new List<DirectoryInfo>();
                if (showHiddenItems)
                {
                    IEnumerable<FileInfo> filteredFileList = GetDirectoryFiles(searchDirectory, files).
                        Where(item => new Regex(WildcardToRegex(searchString), (caseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase)).IsMatch(item.Name));
                    IEnumerable<DirectoryInfo> filteredDirectoryList = GetDirectoryFolders(searchDirectory, directories).
                        Where(item => new Regex(WildcardToRegex(searchString), (caseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase)).IsMatch(item.Name));
                    foreach (FileInfo file in filteredFileList)
                    {
                        FileManagerDirectoryContent fileDetails = GetFileDetails(Path.Combine(_contentRootPath, file.DirectoryName, file.Name));
                        bool hasPermission = ParentsHavePermission(fileDetails);
                        if (hasPermission)
                        {
                            foundedFiles.Add(fileDetails);
                        }
                    }
                    foreach (DirectoryInfo dir in filteredDirectoryList)
                    {
                        FileManagerDirectoryContent dirDetails = GetFileDetails(Path.Combine(_contentRootPath, dir.FullName));
                        bool hasPermission = ParentsHavePermission(dirDetails);
                        if (hasPermission)
                        {
                            foundedFiles.Add(dirDetails);
                        }
                    }
                }
                else
                {
                    IEnumerable<FileInfo> filteredFileList = GetDirectoryFiles(searchDirectory, files).
                       Where(item => new Regex(WildcardToRegex(searchString), (caseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase)).IsMatch(item.Name) && (item.Attributes & FileAttributes.Hidden) == 0);
                    IEnumerable<DirectoryInfo> filteredDirectoryList = GetDirectoryFolders(searchDirectory, directories).
                        Where(item => new Regex(WildcardToRegex(searchString), (caseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase)).IsMatch(item.Name) && (item.Attributes & FileAttributes.Hidden) == 0);
                    foreach (FileInfo file in filteredFileList)
                    {
                        FileManagerDirectoryContent fileDetails = GetFileDetails(Path.Combine(_contentRootPath, file.DirectoryName, file.Name));
                        bool hasPermission = ParentsHavePermission(fileDetails);
                        if (hasPermission)
                        {
                            foundedFiles.Add(fileDetails);
                        }
                    }
                    foreach (DirectoryInfo dir in filteredDirectoryList)
                    {
                        FileManagerDirectoryContent dirDetails = GetFileDetails(Path.Combine(_contentRootPath, dir.FullName));
                        bool hasPermission = ParentsHavePermission(dirDetails);
                        if (hasPermission)
                        {
                            foundedFiles.Add(dirDetails);
                        }
                    }
                }
                fileManagerResponse.Files = (IEnumerable<FileManagerDirectoryContent>)foundedFiles;
                return fileManagerResponse;
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while searching file(s) or Folder(s).";
                log.Error(ex, msgTemplate);

                var errorDetails = new ErrorDetails { Code = 417, Message = msgTemplate };

                if (ex.GetType().Name == nameof(UnauthorizedAccessException))
                {
                    errorDetails.Code = 401;
                    errorDetails.Message = ex.Message;
                    if (errorDetails.Code == 401 && !string.IsNullOrEmpty(_accessMessage)) errorDetails.Message = _accessMessage;
                }

                fileManagerResponse.Error = errorDetails;
                return fileManagerResponse;
            }
        }
        public FileManagerResponse Upload(string path, HttpFileCollection uploadFiles, string action, params FileManagerDirectoryContent[] data)

        {
            var fileManagerResponse = new FileManagerResponse();
            try
            {
                AccessPermission PathPermission = GetPathPermission(path);
                if (PathPermission != null && (!PathPermission.Read || !PathPermission.Upload))
                {
                    _accessMessage = PathPermission.Message;
                    throw new UnauthorizedAccessException("'" + GetFileNameFromPath(path) + "' is not accessible. You need permission to perform the upload action.");
                }

                List<string> existFiles = new List<string>();

                for (int idx = 0; idx < uploadFiles.Count; idx++)
                {
                    var file = uploadFiles[idx];
                    if (uploadFiles != null)
                    {

                        var name = System.IO.Path.GetFileName(file.FileName);
                        var fullName = Path.Combine((_contentRootPath + path), name);

                        if (action == "save")
                        {
                            if (!System.IO.File.Exists(fullName))
                            {

                                file.SaveAs(fullName);

                            }
                            else
                            {
                                existFiles.Add(fullName);
                            }
                        }
                        else if (action == "remove")
                        {
                            if (System.IO.File.Exists(fullName))
                            {
                                System.IO.File.Delete(fullName);
                            }
                            else
                            {
                                ErrorDetails er = new ErrorDetails();
                                er.Code = 404;
                                er.Message = "File not found.";
                                fileManagerResponse.Error = er;
                            }
                        }
                        else if (action == "replace")
                        {
                            if (System.IO.File.Exists(fullName))
                            {
                                System.IO.File.Delete(fullName);
                            }

                            file.SaveAs(fullName);

                        }
                        else if (action == "keepboth")
                        {
                            string newName = fullName;
                            int index = newName.LastIndexOf(".");
                            if (index >= 0)
                                newName = newName.Substring(0, index);
                            int fileCount = 0;
                            while (System.IO.File.Exists(newName + (fileCount > 0 ? "(" + fileCount.ToString() + ")" + Path.GetExtension(name) : Path.GetExtension(name))))
                            {
                                fileCount++;
                            }
                            newName = newName + (fileCount > 0 ? "(" + fileCount.ToString() + ")" : "") + Path.GetExtension(name);

                            file.SaveAs(newName);

                        }
                    }
                }
                if (existFiles.Count != 0)
                {
                    ErrorDetails er = new ErrorDetails();
                    er.Code = 400;
                    er.Message = "File already exists.";
                    er.FileExists = existFiles;
                    fileManagerResponse.Error = er;
                }
                return fileManagerResponse;
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while uploading file(s) or Folder(s).";
                log.Error(ex, msgTemplate);

                var errorDetails = new ErrorDetails { Code = 417, Message = msgTemplate };

                if (ex.GetType().Name == nameof(UnauthorizedAccessException))
                {
                    errorDetails.Code = 401;
                    errorDetails.Message = ex.Message;
                    if (errorDetails.Code == 401 && !string.IsNullOrEmpty(_accessMessage)) errorDetails.Message = _accessMessage;
                }

                fileManagerResponse.Error = errorDetails;
                return fileManagerResponse;
            }
        }
        public FileManagerResponse Download(string path, string[] names, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            try
            {
                string physicalPath = GetPath(path);
                String fullPath;
                int count = 0;
                for (int i = 0; i < names.Length; i++)
                {
                    bool IsFile = !IsDirectory(physicalPath, names[i]);
                    AccessPermission FilePermission = GetPermission(physicalPath, names[i], IsFile);
                    if (FilePermission != null && (!FilePermission.Read || !FilePermission.Download))
                        throw new UnauthorizedAccessException("'" + path + names[i] + "' is not accessible. Access is denied.");

                    fullPath = Path.Combine(_contentRootPath + path, names[i]);
                    fullPath = fullPath.Replace("../", "");
                    if ((File.GetAttributes(fullPath) & FileAttributes.Directory) != FileAttributes.Directory)
                    {
                        count++;
                    }
                }
                if (count == names.Length)
                {
                    var (stream, fileDownloadName) = DownloadFile(path, names);
                    fileManagerResponse.Details = new FileDetails
                    {
                        Name = fileDownloadName,
                        Content = FileStreamToByteArray(stream)
                    };
                    return fileManagerResponse;
                }
                else
                {
                    var (stream, fileDownloadName) = DownloadFolder(path, names);
                    fileManagerResponse.Details = new FileDetails
                    {
                        Name = fileDownloadName,
                        Content = FileStreamToByteArray(stream)
                    };
                    return fileManagerResponse;
                }
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while downloading file(s) or Folder(s).";
                log.Error(ex, msgTemplate);

                var errorDetails = new ErrorDetails { Code = 417, Message = msgTemplate };

                if (ex.GetType().Name == nameof(UnauthorizedAccessException))
                {
                    errorDetails.Code = 401;
                    errorDetails.Message = ex.Message;
                    if (errorDetails.Code == 401 && !string.IsNullOrEmpty(_accessMessage)) errorDetails.Message = _accessMessage;
                }

                fileManagerResponse.Error = errorDetails;
                return fileManagerResponse;
            }
        }
        #endregion

        private byte[] FileStreamToByteArray(FileStream stream)
        {
            using MemoryStream memoryStream = new MemoryStream();
            stream.CopyTo(memoryStream);
            return memoryStream.ToArray();
        }
        private IEnumerable<FileManagerDirectoryContent> ReadFiles(DirectoryInfo directory, string[] extensions, bool showHiddenItems)
        {
            var fileManagerResponse = new FileManagerResponse();
            if (!showHiddenItems)
            {
                IEnumerable<FileManagerDirectoryContent> files = extensions.SelectMany(directory.GetFiles).Where(f => (f.Attributes & FileAttributes.Hidden) == 0)
                    .Select(file => new FileManagerDirectoryContent
                    {
                        Name = file.Name,
                        IsFile = true,
                        Size = file.Length,
                        DateModified = file.LastWriteTime,
                        DateCreated = file.CreationTime,
                        HasChild = false,
                        Type = file.Extension,
                        FilterPath = GetRelativePath(_contentRootPath, directory.FullName),
                        Permission = GetPermission(directory.FullName, file.Name, true)
                    });
                fileManagerResponse.Files = files;
            }
            else
            {
                IEnumerable<FileManagerDirectoryContent> files = extensions.SelectMany(directory.GetFiles)
                    .Select(file => new FileManagerDirectoryContent
                    {
                        Name = file.Name,
                        IsFile = true,
                        Size = file.Length,
                        DateModified = file.LastWriteTime,
                        DateCreated = file.CreationTime,
                        HasChild = false,
                        Type = file.Extension,
                        FilterPath = GetRelativePath(_contentRootPath, directory.FullName),
                        Permission = GetPermission(directory.FullName, file.Name, true)
                    });
                fileManagerResponse.Files = files;
            }
            return fileManagerResponse.Files;
        }
        private string GetRelativePath(string rootPath, string fullPath)
        {
            if (!string.IsNullOrEmpty(rootPath) && !string.IsNullOrEmpty(fullPath))
            {
                DirectoryInfo rootDirectory;
                if (!string.IsNullOrEmpty(_hostName))
                {
                    if (rootPath.Contains(_hostName) || rootPath.ToLower().Contains(_hostName) || rootPath.ToUpper().Contains(_hostName))
                    {
                        rootPath = rootPath.Substring(rootPath.IndexOf(_hostName, StringComparison.CurrentCultureIgnoreCase) + _hostName.Length);
                    }
                    if (fullPath.Contains(_hostName) || fullPath.ToLower().Contains(_hostName) || fullPath.ToUpper().Contains(_hostName))
                    {
                        fullPath = fullPath.Substring(fullPath.IndexOf(_hostName, StringComparison.CurrentCultureIgnoreCase) + _hostName.Length);
                    }
                    rootDirectory = new DirectoryInfo(rootPath);
                    fullPath = new DirectoryInfo(fullPath).FullName;
                    rootPath = new DirectoryInfo(rootPath).FullName;
                }
                else
                {
                    rootDirectory = new DirectoryInfo(rootPath);
                }
                if (rootDirectory.FullName.Substring(rootDirectory.FullName.Length - 1) == Path.DirectorySeparatorChar.ToString())
                {
                    if (fullPath.Contains(rootDirectory.FullName))
                    {
                        return fullPath.Substring(rootPath.Length - 1);
                    }
                }
                else if (fullPath.Contains(rootDirectory.FullName + Path.DirectorySeparatorChar))
                {
                    return Path.DirectorySeparatorChar + fullPath.Substring(rootPath.Length + 1);
                }
            }
            return string.Empty;
        }
        private IEnumerable<FileManagerDirectoryContent> ReadDirectories(DirectoryInfo directory, bool showHiddenItems)
        {
            var readDirectory = new FileManagerResponse();
            if (!showHiddenItems)
            {
                IEnumerable<FileManagerDirectoryContent> directories = directory.GetDirectories().Where(f => (f.Attributes & FileAttributes.Hidden) == 0)
                    .Select(subDirectory => new FileManagerDirectoryContent
                    {
                        Name = subDirectory.Name,
                        Size = 0,
                        IsFile = false,
                        DateModified = subDirectory.LastWriteTime,
                        DateCreated = subDirectory.CreationTime,
                        HasChild = CheckChild(subDirectory.FullName),
                        Type = subDirectory.Extension,
                        FilterPath = GetRelativePath(_contentRootPath, directory.FullName),
                        Permission = GetPermission(directory.FullName, subDirectory.Name, false)
                    });
                readDirectory.Files = directories;
            }
            else
            {
                IEnumerable<FileManagerDirectoryContent> directories = directory.GetDirectories().Select(subDirectory => new FileManagerDirectoryContent
                {
                    Name = subDirectory.Name,
                    Size = 0,
                    IsFile = false,
                    DateModified = subDirectory.LastWriteTime,
                    DateCreated = subDirectory.CreationTime,
                    HasChild = CheckChild(subDirectory.FullName),
                    Type = subDirectory.Extension,
                    FilterPath = GetRelativePath(_contentRootPath, directory.FullName),
                    Permission = GetPermission(directory.FullName, subDirectory.Name, false)
                });
                readDirectory.Files = directories;
            }
            return readDirectory.Files;
        }
        protected string ByteConversion(long fileSize)
        {
            try
            {
                string[] index = { "B", "KB", "MB", "GB", "TB", "PB", "EB" }; //Longs run out around EB
                if (fileSize == 0)
                {
                    return "0 " + index[0];
                }

                long bytes = Math.Abs(fileSize);
                int loc = Convert.ToInt32(Math.Floor(Math.Log(bytes, 1024)));
                double num = Math.Round(bytes / Math.Pow(1024, loc), 1);
                return (Math.Sign(fileSize) * num).ToString() + " " + index[loc];
            }
            catch (Exception e)
            {
                throw;
            }
        }
        private string WildcardToRegex(string pattern)
        {
            return "^" + Regex.Escape(pattern)
                              .Replace(@"\*", ".*")
                              .Replace(@"\?", ".")
                       + "$";
        }
        private (FileStream, string) DownloadFile(string path, string[] names = null)
        {
            path = Path.GetDirectoryName(path);
            var tempPath = Path.Combine(Path.GetTempPath(), "temp.zip");
            string fullPath;
            FileStream responseFileStream = null;
            var fileDownloadName = string.Empty;
            if (names == null || names.Length == 0)
            {
                fullPath = (_contentRootPath + path);
                fullPath = fullPath.Replace("../", "");
                var bytes = File.ReadAllBytes(fullPath);
                responseFileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            }
            else if (names.Length == 1)
            {
                fullPath = Path.Combine(_contentRootPath + path, names[0]);
                fullPath = fullPath.Replace("../", "");
                responseFileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
                fileDownloadName = names[0];
            }
            else if (names.Length > 1)
            {
                var fileName = Guid.NewGuid().ToString() + "temp.zip";
                var newFileName = fileName.Substring(36);
                tempPath = Path.Combine(Path.GetTempPath(), newFileName);
                tempPath = tempPath.Replace("../", "");
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }

                using (var archive = new ZipArchive(new FileStream(tempPath, FileMode.Create), ZipArchiveMode.Create))
                {
                    for (var i = 0; i < names.Count(); i++)
                    {
                        fullPath = Path.Combine((_contentRootPath + path), names[i]);
                        fullPath = fullPath.Replace("../", "");
                        if (!string.IsNullOrEmpty(fullPath))
                        {
                            var currentDirectory = Path.Combine((_contentRootPath + path), names[i]);
                            currentDirectory = currentDirectory.Replace("../", "");

                            var zipEntry = archive.CreateEntry(names[i], CompressionLevel.Fastest);
                            using (var fileStream = new FileStream(Path.Combine(_contentRootPath, currentDirectory), FileMode.Open, FileAccess.Read))
                            using (var entryStream = zipEntry.Open())
                            {
                                fileStream.CopyTo(entryStream);
                            }
                        }
                        else
                        {
                            throw new ArgumentNullException("Name should not be null");
                        }
                    }
                }

                responseFileStream = new FileStream(tempPath, FileMode.Open, FileAccess.Read, FileShare.Delete);
                fileDownloadName = "files.zip";
            }
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
            return (responseFileStream, fileDownloadName);
        }
        private (FileStream, string) DownloadFolder(string path, string[] names)
        {
            if (!string.IsNullOrEmpty(path))
            {
                path = Path.GetDirectoryName(path);
            }

            // create a temp.Zip file initially 
            var tempPath = Path.Combine(Path.GetTempPath(), "temp.zip");

            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }

            using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write))
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Create))
            {
                foreach (var name in names)
                {
                    var currentDirectory = Path.Combine((_contentRootPath + path), name);
                    currentDirectory = currentDirectory.Replace("../", "");

                    if ((File.GetAttributes(currentDirectory) & FileAttributes.Directory) == FileAttributes.Directory)
                    {
                        // create directory entry
                        var entry = archive.CreateEntry(name + "/", CompressionLevel.Fastest);

                        foreach (var filePath in Directory.GetFiles(currentDirectory, "*.*", SearchOption.AllDirectories))
                        {
                            var fileEntry = archive.CreateEntry(name + filePath.Substring(currentDirectory.Length), CompressionLevel.Fastest);
                            using (var fileStream = new FileStream(filePath, FileMode.Open))
                            using (var entryStream = fileEntry.Open())
                            {
                                fileStream.CopyTo(entryStream);
                            }
                        }

                        foreach (var dirPath in Directory.GetDirectories(currentDirectory, "*", SearchOption.AllDirectories))
                        {
                            var dirEntry = archive.CreateEntry(name + dirPath.Substring(currentDirectory.Length) + "/", CompressionLevel.Fastest);
                        }
                    }
                    else
                    {
                        // create file entry
                        var fileEntry = archive.CreateEntry(name, CompressionLevel.Fastest);
                        using (var fileStream = new FileStream(currentDirectory, FileMode.Open))
                        using (var entryStream = fileEntry.Open())
                        {
                            fileStream.CopyTo(entryStream);
                        }
                    }
                }
            }

            var responseFileStream = new FileStream(tempPath, FileMode.Open, FileAccess.Read, FileShare.Delete);
            var fileDownloadName = names.Length == 1 ? names[0] + ".zip" : "folders.zip";

            if (File.Exists(tempPath))
                File.Delete(tempPath);

            return (responseFileStream, fileDownloadName);
        }
        private string DirectoryRename(string newPath)
        {
            int directoryCount = 0;
            while (System.IO.Directory.Exists(newPath + (directoryCount > 0 ? "(" + directoryCount.ToString() + ")" : "")))
            {
                directoryCount++;
            }
            newPath = newPath + (directoryCount > 0 ? "(" + directoryCount.ToString() + ")" : "");
            return newPath;
        }
        private string FileRename(string newPath, string fileName)
        {
            int name = newPath.LastIndexOf(".");
            if (name >= 0)
            {
                newPath = newPath.Substring(0, name);
            }
            int fileCount = 0;
            while (System.IO.File.Exists(newPath + (fileCount > 0 ? "(" + fileCount.ToString() + ")" + Path.GetExtension(fileName) : Path.GetExtension(fileName))))
            {
                fileCount++;
            }
            newPath = newPath + (fileCount > 0 ? "(" + fileCount.ToString() + ")" : "") + Path.GetExtension(fileName);
            return newPath;
        }
        private string DirectoryCopy(string sourceDirName, string destDirName)
        {
            string result = String.Empty;
            try
            {
                // Gets the subdirectories for the specified directory.
                DirectoryInfo dir = new DirectoryInfo(sourceDirName);

                DirectoryInfo[] dirs = dir.GetDirectories();
                // If the destination directory doesn't exist, creates it.
                if (!Directory.Exists(destDirName))
                {
                    try
                    {
                        Directory.CreateDirectory(destDirName);
                    }
                    catch (Exception e)
                    {
                        if (e.GetType().Name == "UnauthorizedAccessException")
                        {
                            return destDirName;
                        }
                        else
                        {
                            throw;
                        }
                    }
                }

                // Gets the files in the directory and copy them to the new location.
                FileInfo[] files = dir.GetFiles();
                foreach (FileInfo file in files)
                {
                    try
                    {
                        string oldPath = Path.Combine(sourceDirName, file.Name);
                        oldPath = oldPath.Replace("../", "");
                        string temppath = Path.Combine(destDirName, file.Name);
                        temppath = temppath.Replace("../", "");
                        File.Copy(oldPath, temppath);
                    }
                    catch (Exception e)
                    {
                        if (e.GetType().Name == "UnauthorizedAccessException")
                        {
                            return file.FullName;
                        }
                        else
                        {
                            throw;
                        }
                    }
                }
                foreach (DirectoryInfo direc in dirs)
                {
                    string oldPath = Path.Combine(sourceDirName, direc.Name);
                    oldPath = oldPath.Replace("../", "");
                    string temppath = Path.Combine(destDirName, direc.Name);
                    temppath = temppath.Replace("../", "");
                    result = DirectoryCopy(oldPath, temppath);
                    if (result != String.Empty)
                    {
                        return result;
                    }
                }
                return result;
            }
            catch (Exception e)
            {
                if (e.GetType().Name == "UnauthorizedAccessException")
                {
                    return sourceDirName;
                }
                else
                {
                    throw;
                }
            }
        }
        private string DeleteDirectory(string path)
        {
            try
            {
                string result = String.Empty;
                string[] files = Directory.GetFiles(path);
                string[] dirs = Directory.GetDirectories(path);
                foreach (string file in files)
                {
                    try
                    {
                        File.SetAttributes(file, FileAttributes.Normal);
                        File.Delete(file);
                    }
                    catch (Exception e)
                    {
                        if (e.GetType().Name == "UnauthorizedAccessException")
                        {
                            return file;
                        }
                        else
                        {
                            throw;
                        }
                    }
                }
                foreach (string dir in dirs)
                {
                    result = DeleteDirectory(dir);
                    if (result != String.Empty)
                    {
                        return result;
                    }
                }
                Directory.Delete(path, true);
                return result;
            }
            catch (Exception e)
            {
                if (e.GetType().Name == "UnauthorizedAccessException")
                {
                    return path;
                }
                else
                {
                    throw;
                }

            }
        }
        private FileManagerDirectoryContent GetFileDetails(string path)
        {
            try
            {
                FileInfo info = new FileInfo(path);
                FileAttributes attr = File.GetAttributes(path);
                FileInfo detailPath = new FileInfo(info.FullName);
                int folderLength = 0;
                bool isFile = ((attr & FileAttributes.Directory) == FileAttributes.Directory) ? false : true;
                if (!isFile)
                {
                    folderLength = detailPath.Directory.GetDirectories().Length;
                }
                string filterPath = GetRelativePath(_contentRootPath, info.DirectoryName + Path.DirectorySeparatorChar);
                return new FileManagerDirectoryContent
                {
                    Name = info.Name,
                    Size = isFile ? info.Length : 0,
                    IsFile = isFile,
                    DateModified = info.LastWriteTime,
                    DateCreated = info.CreationTime,
                    Type = info.Extension,
                    HasChild = isFile ? false : (CheckChild(info.FullName)),
                    FilterPath = filterPath,
                    Permission = GetPermission(GetPath(filterPath), info.Name, isFile)
                };
            }
            catch (Exception e)
            {
                throw;
            }
        }
        private AccessPermission GetPermission(string location, string name, bool isFile)
        {
            AccessPermission FilePermission = new AccessPermission();
            if (isFile)
            {
                if (_accessDetails.AccessRules == null) return null;
                string nameExtension = Path.GetExtension(name).ToLower();
                string fileName = Path.GetFileNameWithoutExtension(name);
                string currentPath = GetFilePath(location + name);
                foreach (AccessRule fileRule in _accessDetails.AccessRules)
                {
                    if (!string.IsNullOrEmpty(fileRule.Path) && fileRule.IsFile && (fileRule.Role == null || fileRule.Role == _accessDetails.Role))
                    {
                        if (fileRule.Path.IndexOf("*.*") > -1)
                        {
                            string parentPath = fileRule.Path.Substring(0, fileRule.Path.IndexOf("*.*"));
                            if (currentPath.IndexOf(GetPath(parentPath)) == 0 || parentPath == "")
                            {
                                FilePermission = UpdateFileRules(FilePermission, fileRule);
                            }
                        }
                        else if (fileRule.Path.IndexOf("*.") > -1)
                        {
                            string pathExtension = Path.GetExtension(fileRule.Path).ToLower();
                            string parentPath = fileRule.Path.Substring(0, fileRule.Path.IndexOf("*."));
                            if ((GetPath(parentPath) == currentPath || parentPath == "") && nameExtension == pathExtension)
                            {
                                FilePermission = UpdateFileRules(FilePermission, fileRule);
                            }
                        }
                        else if (fileRule.Path.IndexOf(".*") > -1)
                        {
                            string pathName = Path.GetFileNameWithoutExtension(fileRule.Path);
                            string parentPath = fileRule.Path.Substring(0, fileRule.Path.IndexOf(pathName + ".*"));
                            if ((GetPath(parentPath) == currentPath || parentPath == "") && fileName == pathName)
                            {
                                FilePermission = UpdateFileRules(FilePermission, fileRule);
                            }
                        }
                        else if (GetPath(fileRule.Path) == GetValidPath(location + name))
                        {
                            FilePermission = UpdateFileRules(FilePermission, fileRule);
                        }
                    }
                }
                return FilePermission;
            }
            else
            {
                if (_accessDetails.AccessRules == null) { return null; }
                foreach (AccessRule folderRule in _accessDetails.AccessRules)
                {
                    if (folderRule.Path != null && folderRule.IsFile == false && (folderRule.Role == null || folderRule.Role == _accessDetails.Role))
                    {
                        if (folderRule.Path.IndexOf("*") > -1)
                        {
                            string parentPath = folderRule.Path.Substring(0, folderRule.Path.IndexOf("*"));
                            if (GetValidPath(location + name).IndexOf(GetPath(parentPath)) == 0 || parentPath == "")
                            {
                                FilePermission = UpdateFolderRules(FilePermission, folderRule);
                            }
                        }
                        else if (GetPath(folderRule.Path) == GetValidPath(location + name) || GetPath(folderRule.Path) == GetValidPath(location + name + Path.DirectorySeparatorChar))
                        {
                            FilePermission = UpdateFolderRules(FilePermission, folderRule);
                        }
                        else if (GetValidPath(location + name).IndexOf(GetPath(folderRule.Path)) == 0)
                        {
                            FilePermission.Write = HasPermission(folderRule.WriteContents);
                            FilePermission.WriteContents = HasPermission(folderRule.WriteContents);
                        }
                    }
                }
                return FilePermission;
            }
        }
        private string GetPath(string path)
        {
            String fullPath = (_contentRootPath + path);
            fullPath = fullPath.Replace("../", "");
            DirectoryInfo directory = new DirectoryInfo(fullPath);
            return directory.FullName;
        }
        private string GetValidPath(string path)
        {
            DirectoryInfo directory = new DirectoryInfo(path);
            return directory.FullName;
        }
        private string GetFilePath(string path)
        {
            return Path.GetDirectoryName(path) + Path.DirectorySeparatorChar;
        }
        private string[] GetFolderDetails(string path)
        {
            string[] str_array = path.Split('/'), fileDetails = new string[2];
            string parentPath = "";
            for (int i = 0; i < str_array.Length - 2; i++)
            {
                parentPath += str_array[i] + "/";
            }
            fileDetails[0] = parentPath;
            fileDetails[1] = str_array[str_array.Length - 2];
            return fileDetails;
        }
        private AccessPermission GetPathPermission(string path)
        {
            string[] fileDetails = GetFolderDetails(path);
            return GetPermission(GetPath(fileDetails[0]), fileDetails[1], false);
        }
        private bool IsDirectory(string path, string fileName)
        {
            String fullPath = Path.Combine(path, fileName);
            fullPath = fullPath.Replace("../", "");
            return ((File.GetAttributes(fullPath) & FileAttributes.Directory) != FileAttributes.Directory) ? false : true;
        }
        private bool HasPermission(Permission rule)
        {
            return rule == Permission.Allow ? true : false;
        }
        private AccessPermission UpdateFileRules(AccessPermission filePermission, AccessRule fileRule)
        {
            filePermission.Copy = HasPermission(fileRule.Copy);
            filePermission.Download = HasPermission(fileRule.Download);
            filePermission.Write = HasPermission(fileRule.Write);
            filePermission.Read = HasPermission(fileRule.Read);
            filePermission.Message = string.IsNullOrEmpty(fileRule.Message) ? string.Empty : fileRule.Message;
            return filePermission;
        }
        private AccessPermission UpdateFolderRules(AccessPermission folderPermission, AccessRule folderRule)
        {
            folderPermission.Copy = HasPermission(folderRule.Copy);
            folderPermission.Download = HasPermission(folderRule.Download);
            folderPermission.Write = HasPermission(folderRule.Write);
            folderPermission.WriteContents = HasPermission(folderRule.WriteContents);
            folderPermission.Read = HasPermission(folderRule.Read);
            folderPermission.Upload = HasPermission(folderRule.Upload);
            folderPermission.Message = string.IsNullOrEmpty(folderRule.Message) ? string.Empty : folderRule.Message;
            return folderPermission;
        }
        private bool ParentsHavePermission(FileManagerDirectoryContent fileDetails)
        {
            String parentPath = fileDetails.FilterPath.Replace(Path.DirectorySeparatorChar, '/');
            String[] parents = parentPath.Split('/');
            String currPath = "/";
            bool hasPermission = true;
            for (int i = 0; i <= parents.Length - 2; i++)
            {
                currPath = (parents[i] == "") ? currPath : (currPath + parents[i] + "/");
                AccessPermission PathPermission = GetPathPermission(currPath);
                if (PathPermission == null)
                {
                    break;
                }
                else if (PathPermission != null && !PathPermission.Read)
                {
                    hasPermission = false;
                    break;
                }
            }
            return hasPermission;
        }
        private bool CheckChild(string path)
        {
            bool hasChild;
            try
            {
                DirectoryInfo directory = new DirectoryInfo(path);
                DirectoryInfo[] dir = directory.GetDirectories();
                hasChild = dir.Length != 0;
            }
            catch (Exception e)
            {
                if (e.GetType().Name == "UnauthorizedAccessException")
                {
                    hasChild = false;
                }
                else
                {
                    throw;
                }
            }
            return hasChild;
        }
        private bool HasAccess(string path)
        {
            bool hasAcceess;
            try
            {
                DirectoryInfo directory = new DirectoryInfo(path);
                DirectoryInfo[] dir = directory.GetDirectories();
                hasAcceess = dir != null;
            }
            catch (Exception e)
            {
                if (e.GetType().Name == "UnauthorizedAccessException")
                {
                    hasAcceess = false;
                }
                else
                {
                    throw;
                }
            }
            return hasAcceess;
        }
        private long GetDirectorySize(DirectoryInfo dir, long size)
        {
            try
            {
                foreach (DirectoryInfo subdir in dir.GetDirectories())
                {
                    size = GetDirectorySize(subdir, size);
                }
                foreach (FileInfo file in dir.GetFiles())
                {
                    size += file.Length;
                }
            }
            catch (Exception e)
            {
                if (e.GetType().Name != "UnauthorizedAccessException")
                {
                    throw;
                }
            }
            return size;
        }
        private List<FileInfo> GetDirectoryFiles(DirectoryInfo dir, List<FileInfo> files)
        {
            try
            {
                foreach (DirectoryInfo subdir in dir.GetDirectories())
                {
                    files = GetDirectoryFiles(subdir, files);
                }
                foreach (FileInfo file in dir.GetFiles())
                {
                    files.Add(file);
                }
            }
            catch (Exception e)
            {
                if (e.GetType().Name != "UnauthorizedAccessException")
                {
                    throw;
                }
            }
            return files;
        }
        private List<DirectoryInfo> GetDirectoryFolders(DirectoryInfo dir, List<DirectoryInfo> files)
        {
            try
            {
                foreach (DirectoryInfo subdir in dir.GetDirectories())
                {
                    files = GetDirectoryFolders(subdir, files);
                }
                foreach (DirectoryInfo file in dir.GetDirectories())
                {
                    files.Add(file);
                }
            }
            catch (Exception e)
            {
                if (e.GetType().Name != "UnauthorizedAccessException")
                {
                    throw;
                }
            }
            return files;
        }
        private string GetFileNameFromPath(string path)
        {
            int index = path.LastIndexOf("/");
            return path.Substring(index + 1);
        }
    }
}
