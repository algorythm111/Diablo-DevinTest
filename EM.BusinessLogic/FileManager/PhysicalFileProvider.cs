using EM.BusinessLogic.FileManager.Base;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace EM.BusinessLogic.FileManager
{
    public class PhysicalFileProvider : IPhysicalFileProviderBase
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<PhysicalFileProvider>();
        private string _contentRootPath;
        private readonly string[] _allowedExtension = new string[] { "*" };
        private readonly AccessDetails _accessDetails = new AccessDetails();
        private string _accessMessage = string.Empty;

        #region Public APIs
        public void RootFolder(string contentRootPath)
        {
            if (string.IsNullOrEmpty(contentRootPath))
                throw new ArgumentNullException(nameof(contentRootPath));

            Directory.CreateDirectory(contentRootPath);

            _contentRootPath = contentRootPath;
        }
        public FileManagerResponse GetFiles(string path, bool showHiddenItems, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            try
            {
                if (path == null) path = string.Empty;

                var fullPath = SanitizePath(_contentRootPath + path);
                var directory = new DirectoryInfo(fullPath);
                var cwd = new FileManagerDirectoryContent
                {
                    Name = directory.Name,
                    Size = 0,
                    IsFile = false,
                    DateModified = ((DateTimeOffset)directory.LastWriteTime).ToUnixTimeSeconds().ToString(),
                    DateCreated = ((DateTimeOffset)directory.CreationTime).ToUnixTimeSeconds().ToString(),
                    HasChild = CheckChild(directory.FullName),
                    Type = directory.Extension,
                    FilterPath = GetRelativePath(_contentRootPath, directory.Parent?.FullName + Path.DirectorySeparatorChar),
                    Permission = GetPathPermission(path)
                };
                fileManagerResponse.CWD = cwd;
                if (!HasAccess(directory.FullName) || (cwd.Permission != null && !cwd.Permission.Read))
                {
                    fileManagerResponse.Files = null;
                    _accessMessage = cwd.Permission.Message;
                    throw new UnauthorizedAccessException("'" + cwd.Name + "' is not accessible. You need permission to perform the read action.");
                }
                fileManagerResponse.Files = ReadDirectories(directory, showHiddenItems);
                fileManagerResponse.Files = fileManagerResponse.Files.Concat(ReadFiles(directory, _allowedExtension, showHiddenItems));
                return fileManagerResponse;
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while retrieving file(s) or Folder(s).";
                return ErrorHandle(ex, msgTemplate, fileManagerResponse);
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
                newDirectoryPath = SanitizePath(newDirectoryPath);

                var directoryExist = Directory.Exists(newDirectoryPath);

                if (directoryExist)
                {
                    var exist = new DirectoryInfo(newDirectoryPath);
                    var er = new ErrorDetails
                    {
                        Code = 400,
                        Message = "A file or folder with the name " + exist.Name + " already exists."
                    };

                    fileManagerResponse.Error = er;

                    return fileManagerResponse;
                }

                var physicalPath = GetPath(path);
                Directory.CreateDirectory(newDirectoryPath);
                var directory = new DirectoryInfo(newDirectoryPath);
                var createData = new FileManagerDirectoryContent
                {
                    Name = directory.Name,
                    IsFile = false,
                    Size = 0,
                    DateModified = ((DateTimeOffset)directory.LastWriteTime).ToUnixTimeSeconds().ToString(),
                    DateCreated = ((DateTimeOffset)directory.CreationTime).ToUnixTimeSeconds().ToString(),
                    HasChild = CheckChild(directory.FullName),
                    Type = directory.Extension,
                    Permission = GetPermission(physicalPath, directory.Name, false)
                };
                var newData = new[] { createData };
                fileManagerResponse.Files = newData;
                return fileManagerResponse;
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while creating a folder.";
                return ErrorHandle(ex, msgTemplate, fileManagerResponse);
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
                        fullPath = SanitizePath(fullPath);
                    }
                    var physicalPath = GetPath(path);
                    fullPath = SanitizePath(fullPath);
                    var directory = new DirectoryInfo(fullPath);
                    var info = new FileInfo(fullPath);
                    var fileDetails = new FileDetails();
                    var baseDirectory = new DirectoryInfo(_contentRootPath);
                    fileDetails.Name = info.Name == "" ? directory.Name : info.Name;
                    fileDetails.IsFile = (File.GetAttributes(fullPath) & FileAttributes.Directory) != FileAttributes.Directory;
                    fileDetails.Size = (File.GetAttributes(fullPath) & FileAttributes.Directory) != FileAttributes.Directory ? ByteConversion(info.Length) : ByteConversion(GetDirectorySize(new DirectoryInfo(fullPath), 0));
                    fileDetails.Created = info.CreationTime;
                    fileDetails.Location = GetRelativePath(baseDirectory.Parent?.FullName, info.FullName).Substring(1);
                    fileDetails.Modified = info.LastWriteTime;
                    fileDetails.Permission = GetPermission(physicalPath, fileDetails.Name, fileDetails.IsFile);
                    detailFiles = fileDetails;
                }
                else
                {
                    var isVariousFolders = false;
                    var relativePath = "";
                    var previousPath = "";
                    var previousName = "";
                    var fileDetails = new FileDetails
                    {
                        Size = "0"
                    };
                    var baseDirectory = new DirectoryInfo(_contentRootPath);
                    var parentPath = baseDirectory.Parent?.FullName;
                    var baseDirectoryParentPath = parentPath;
                    for (var i = 0; i < names.Length; i++)
                    {
                        var fullPath = "";
                        if (names[i] == null)
                        {
                            fullPath = (_contentRootPath + path);
                        }
                        else
                        {
                            fullPath = Path.Combine(_contentRootPath + path, names[i]);
                            fullPath = SanitizePath(fullPath);
                        }

                        fullPath = SanitizePath(fullPath);
                        var info = new FileInfo(fullPath);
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
                    fileDetails.Size = ByteConversion(long.Parse(fileDetails.Size));
                    fileDetails.MultipleFiles = true;
                    detailFiles = fileDetails;
                }
                fileManagerResponse.Details = detailFiles;
                return fileManagerResponse;
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while retrieving file(s) or Folder(s) details.";
                return ErrorHandle(ex, msgTemplate, fileManagerResponse);
            }
        }
        public FileManagerResponse Delete(string path, string[] names, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            var removedFiles = new List<FileManagerDirectoryContent>();
            try
            {
                var physicalPath = GetPath(path);
                var result = string.Empty;
                for (var i = 0; i < names.Length; i++)
                {
                    var isFile = !IsDirectory(physicalPath, names[i]);
                    var permission = GetPermission(physicalPath, names[i], isFile);
                    if (permission != null && (!permission.Read || !permission.Write))
                    {
                        _accessMessage = permission.Message;
                        throw new UnauthorizedAccessException("'" + GetFileNameFromPath(path + names[i]) + "' is not accessible.  you need permission to perform the write action.");
                    }
                }

                for (var i = 0; i < names.Length; i++)
                {
                    var fullPath = Path.Combine((_contentRootPath + path), names[i]);
                    fullPath = SanitizePath(fullPath);
                    if (!string.IsNullOrEmpty(names[i]))
                    {
                        var attr = File.GetAttributes(fullPath);
                        var removingFile = GetFileDetails(fullPath);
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
                        if (result != string.Empty)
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
                if (result != string.Empty)
                {
                    var deniedPath = result.Substring(_contentRootPath.Length);
                    var er = new ErrorDetails
                    {
                        Message = "'" + GetFileNameFromPath(deniedPath) + "' is not accessible.  you need permission to perform the write action.",
                        Code = 401
                    };
                    if ((er.Code == 401) && !string.IsNullOrEmpty(_accessMessage)) { er.Message = _accessMessage; }
                    fileManagerResponse.Error = er;
                    return fileManagerResponse;
                }

                return fileManagerResponse;
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while deleting file(s) or Folder(s).";
                return ErrorHandle(ex, msgTemplate, fileManagerResponse);
            }
        }
        public FileManagerResponse Rename(string path, string name, string newName, bool replace = false, bool showFileExtension = true, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            try
            {
                var physicalPath = GetPath(path);
                if (!showFileExtension)
                {
                    name = name + data[0].Type;
                    newName = newName + data[0].Type;
                }
                var IsFile = !IsDirectory(physicalPath, name);
                var permission = GetPermission(physicalPath, name, IsFile);
                if (permission != null && (!permission.Read || !permission.Write))
                {
                    _accessMessage = permission.Message;
                    throw new UnauthorizedAccessException();
                }

                var tempPath = (_contentRootPath + path);
                tempPath = SanitizePath(tempPath);
                var oldPath = Path.Combine(tempPath, name);
                var newPath = Path.Combine(tempPath, newName);
                oldPath = SanitizePath(oldPath);
                newPath = SanitizePath(newPath);
                File.GetAttributes(oldPath);

                var info = new FileInfo(oldPath);
                var isFile = (File.GetAttributes(oldPath) & FileAttributes.Directory) != FileAttributes.Directory;
                if (isFile)
                {
                    if (File.Exists(newPath) && !oldPath.Equals(newPath, StringComparison.OrdinalIgnoreCase))
                    {
                        var exist = new FileInfo(newPath);
                        var er = new ErrorDetails
                        {
                            Code = 400,
                            Message = "Cannot rename " + exist.Name + " to " + newName + ": destination already exists."
                        };
                        fileManagerResponse.Error = er;
                        return fileManagerResponse;
                    }
                    info.MoveTo(newPath);
                }
                else
                {
                    var directoryExist = Directory.Exists(newPath);
                    if (directoryExist && !oldPath.Equals(newPath, StringComparison.OrdinalIgnoreCase))
                    {
                        var exist = new DirectoryInfo(newPath);
                        var er = new ErrorDetails
                        {
                            Code = 400,
                            Message = "Cannot rename " + exist.Name + " to " + newName + ": destination already exists."
                        };
                        fileManagerResponse.Error = er;

                        return fileManagerResponse;
                    }

                    if (oldPath.Equals(newPath, StringComparison.OrdinalIgnoreCase))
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
                var addedData = new[]{
                        GetFileDetails(newPath)
                    };
                fileManagerResponse.Files = addedData;
                return fileManagerResponse;
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while renaming file(s) or Folder(s).";
                return ErrorHandle(ex, msgTemplate, fileManagerResponse);
            }
        }
        public FileManagerResponse Copy(string path, string targetPath, string[] names, string[] renameFiles, FileManagerDirectoryContent targetData, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            try
            {
                var result = string.Empty;
                if (renameFiles == null)
                {
                    renameFiles = new string[0];
                }
                var physicalPath = GetPath(path);
                for (var i = 0; i < names.Length; i++)
                {
                    var IsFile = !IsDirectory(physicalPath, names[i]);
                    var permission = GetPermission(physicalPath, names[i], IsFile);
                    if (permission != null && (!permission.Read || !permission.Copy))
                    {
                        _accessMessage = permission.Message;
                        throw new UnauthorizedAccessException("'" + GetFileNameFromPath(path + names[i]) + "' is not accessible. You need permission to perform the copy action.");
                    }
                }
                var pathPermission = GetPathPermission(targetPath);
                if (pathPermission != null && (!pathPermission.Read || !pathPermission.WriteContents))
                {
                    _accessMessage = pathPermission.Message;
                    throw new UnauthorizedAccessException("'" + GetFileNameFromPath(targetPath) + "' is not accessible. You need permission to perform the writeContents action.");
                }


                var existFiles = new List<string>();
                var missingFiles = new List<string>();
                var copiedFiles = new List<FileManagerDirectoryContent>();
                var tempPath = path;
                for (var i = 0; i < names.Length; i++)
                {
                    var fullname = names[i];
                    var name = names[i].LastIndexOf("/", StringComparison.Ordinal);
                    if (name >= 0)
                    {
                        path = tempPath + names[i].Substring(0, name + 1);
                        names[i] = names[i].Substring(name + 1);
                    }
                    else
                    {
                        path = tempPath;
                    }
                    var itemPath = Path.Combine(_contentRootPath + path, names[i]);
                    itemPath = SanitizePath(itemPath);
                    if (Directory.Exists(itemPath) || File.Exists(itemPath))
                    {
                        if ((File.GetAttributes(itemPath) & FileAttributes.Directory) == FileAttributes.Directory)
                        {
                            var directoryName = names[i];
                            var oldPath = Path.Combine(_contentRootPath + path, directoryName);
                            oldPath = SanitizePath(oldPath);
                            var newPath = Path.Combine(_contentRootPath + targetPath, directoryName);
                            newPath = SanitizePath(newPath);
                            var exist = Directory.Exists(newPath);
                            if (exist)
                            {
                                var index = -1;
                                if (renameFiles.Length > 0)
                                {
                                    index = Array.FindIndex(renameFiles, row => row.Contains(directoryName));
                                }
                                if ((newPath == oldPath) || (index != -1))
                                {
                                    newPath = DirectoryRename(newPath);
                                    result = DirectoryCopy(oldPath, newPath);
                                    if (result != string.Empty) { break; }
                                    var detail = GetFileDetails(newPath);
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
                                if (result != string.Empty) { break; }
                                var detail = GetFileDetails(newPath);
                                detail.PreviousName = names[i];
                                copiedFiles.Add(detail);
                            }
                        }
                        else
                        {
                            var fileName = names[i];
                            var oldPath = Path.Combine(_contentRootPath + path, fileName);
                            oldPath = SanitizePath(oldPath);
                            var newPath = Path.Combine(_contentRootPath + targetPath, fileName);
                            newPath = SanitizePath(newPath);
                            var fileExist = File.Exists(newPath);
                            try
                            {

                                if (fileExist)
                                {
                                    var index = -1;
                                    if (renameFiles.Length > 0)
                                    {
                                        index = Array.FindIndex(renameFiles, row => row.Contains(fileName));
                                    }
                                    if ((newPath == oldPath) || (index != -1))
                                    {
                                        newPath = FileRename(newPath, fileName);
                                        File.Copy(oldPath, newPath);
                                        var detail = GetFileDetails(newPath);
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
                                    var detail = GetFileDetails(newPath);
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

                                throw;
                            }
                        }
                    }
                    else
                    {
                        missingFiles.Add(names[i]);
                    }
                }
                fileManagerResponse.Files = copiedFiles;
                if (result != string.Empty)
                {
                    var deniedPath = result.Substring(_contentRootPath.Length);
                    var er = new ErrorDetails
                    {
                        Message = "'" + GetFileNameFromPath(deniedPath) + "' is not accessible. You need permission to perform the copy action.",
                        Code = 401
                    };
                    fileManagerResponse.Error = er;
                    return fileManagerResponse;
                }

                if (existFiles.Count > 0)
                {
                    var er = new ErrorDetails
                    {
                        FileExists = existFiles,
                        Code = 400,
                        Message = "File Already Exists"
                    };
                    fileManagerResponse.Error = er;
                }
                if (missingFiles.Count == 0)
                {
                    return fileManagerResponse;
                }
                else
                {
                    var namelist = missingFiles[0];
                    for (var k = 1; k < missingFiles.Count; k++)
                    {
                        namelist = namelist + ", " + missingFiles[k];
                    }
                    throw new FileNotFoundException(namelist + " not found in given location.");
                }
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while copying file(s) or Folder(s).";
                return ErrorHandle(ex, msgTemplate, fileManagerResponse);
            }
        }
        public FileManagerResponse Move(string path, string targetPath, string[] names, string[] renameFiles, FileManagerDirectoryContent targetData, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            try
            {
                var result = string.Empty;
                if (renameFiles == null)
                {
                    renameFiles = new string[0];
                }
                var physicalPath = GetPath(path);
                for (var i = 0; i < names.Length; i++)
                {
                    var IsFile = !IsDirectory(physicalPath, names[i]);
                    var permission = GetPermission(physicalPath, names[i], IsFile);
                    if (permission != null && (!permission.Read || !permission.Write))
                    {
                        _accessMessage = permission.Message;
                        throw new UnauthorizedAccessException("'" + GetFileNameFromPath(path + names[i]) + "' is not accessible. You need permission to perform the write action.");
                    }
                }
                var pathPermission = GetPathPermission(targetPath);
                if (pathPermission != null && (!pathPermission.Read || !pathPermission.WriteContents))
                {
                    _accessMessage = pathPermission.Message;
                    throw new UnauthorizedAccessException("'" + GetFileNameFromPath(targetPath) + "' is not accessible. You need permission to perform the writeContents action.");
                }

                var existFiles = new List<string>();
                var missingFiles = new List<string>();
                var movedFiles = new List<FileManagerDirectoryContent>();
                var tempPath = path;
                for (var i = 0; i < names.Length; i++)
                {
                    var fullName = names[i];
                    var name = names[i].LastIndexOf("/", StringComparison.Ordinal);
                    if (name >= 0)
                    {
                        path = tempPath + names[i].Substring(0, name + 1);
                        names[i] = names[i].Substring(name + 1);
                    }
                    else
                    {
                        path = tempPath;
                    }
                    var itemPath = Path.Combine(_contentRootPath + path, names[i]);
                    itemPath = SanitizePath(itemPath);
                    if (Directory.Exists(itemPath) || File.Exists(itemPath))
                    {
                        if ((File.GetAttributes(itemPath) & FileAttributes.Directory) == FileAttributes.Directory)
                        {
                            var directoryName = names[i];
                            var oldPath = Path.Combine(_contentRootPath + path, directoryName);
                            oldPath = SanitizePath(oldPath);
                            var newPath = Path.Combine(_contentRootPath + targetPath, directoryName);
                            newPath = SanitizePath(newPath);
                            var exist = Directory.Exists(newPath);
                            if (exist)
                            {
                                var index = -1;
                                if (renameFiles.Length > 0)
                                {
                                    index = Array.FindIndex(renameFiles, row => row.Contains(directoryName));
                                }
                                if ((newPath == oldPath) || (index != -1))
                                {
                                    newPath = DirectoryRename(newPath);
                                    result = DirectoryCopy(oldPath, newPath);
                                    if (result != string.Empty) { break; }
                                    var isExist = Directory.Exists(oldPath);
                                    if (isExist)
                                    {
                                        result = DeleteDirectory(oldPath);
                                        if (result != string.Empty) { break; }
                                    }
                                    var detail = GetFileDetails(newPath);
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
                                if (result != string.Empty) { break; }
                                var isExist = Directory.Exists(oldPath);
                                if (isExist)
                                {
                                    result = DeleteDirectory(oldPath);
                                    if (result != string.Empty) { break; }
                                }
                                var detail = GetFileDetails(newPath);
                                detail.PreviousName = names[i];
                                movedFiles.Add(detail);
                            }
                        }
                        else
                        {
                            var fileName = names[i];
                            var oldPath = Path.Combine(_contentRootPath + path, fileName);
                            oldPath = SanitizePath(oldPath);
                            var newPath = Path.Combine(_contentRootPath + targetPath, fileName);
                            newPath = SanitizePath(newPath);
                            var fileExist = File.Exists(newPath);
                            try
                            {

                                if (fileExist)
                                {
                                    var index = -1;
                                    if (renameFiles.Length > 0)
                                    {
                                        index = Array.FindIndex(renameFiles, row => row.Contains(fileName));
                                    }
                                    if ((newPath == oldPath) || (index != -1))
                                    {
                                        newPath = FileRename(newPath, fileName);
                                        File.Copy(oldPath, newPath);
                                        var isExist = File.Exists(oldPath);
                                        if (isExist)
                                        {
                                            File.Delete(oldPath);
                                        }
                                        var detail = GetFileDetails(newPath);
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
                                    var isExist = File.Exists(oldPath);
                                    if (isExist)
                                    {
                                        File.Delete(oldPath);
                                    }
                                    var detail = GetFileDetails(newPath);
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

                                throw;
                            }
                        }
                    }
                    else
                    {
                        missingFiles.Add(names[i]);
                    }
                }
                fileManagerResponse.Files = movedFiles;
                if (result != string.Empty)
                {
                    var deniedPath = result.Substring(_contentRootPath.Length);
                    var er = new ErrorDetails
                    {
                        Message = "'" + GetFileNameFromPath(deniedPath) + "' is not accessible. You need permission to perform this action.",
                        Code = 401
                    };
                    fileManagerResponse.Error = er;
                    return fileManagerResponse;
                }
                if (existFiles.Count > 0)
                {
                    var er = new ErrorDetails
                    {
                        FileExists = existFiles,
                        Code = 400,
                        Message = "File Already Exists"
                    };
                    fileManagerResponse.Error = er;
                }
                if (missingFiles.Count == 0)
                {
                    return fileManagerResponse;
                }
                else
                {
                    var namelist = missingFiles[0];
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
                return ErrorHandle(ex, msgTemplate, fileManagerResponse);
            }
        }
        public FileManagerResponse Search(string path, string searchString, bool showHiddenItems = false, bool caseSensitive = false, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            try
            {
                if (path == null) path = string.Empty;
                var fullPath = SanitizePath(_contentRootPath + path);
                var directory = new DirectoryInfo(fullPath);
                var cwd = new FileManagerDirectoryContent
                {
                    Name = directory.Name,
                    Size = 0,
                    IsFile = false,
                    DateModified = ((DateTimeOffset)directory.LastWriteTime).ToUnixTimeSeconds().ToString(),
                    DateCreated = ((DateTimeOffset)directory.CreationTime).ToUnixTimeSeconds().ToString(),
                    HasChild = CheckChild(directory.FullName),
                    Type = directory.Extension,
                    FilterPath = GetRelativePath(_contentRootPath, directory.Parent?.FullName + Path.DirectorySeparatorChar),
                    Permission = GetPathPermission(path)
                };
                if (cwd.Permission != null && !cwd.Permission.Read)
                {
                    _accessMessage = cwd.Permission.Message;
                    throw new UnauthorizedAccessException("'" + GetFileNameFromPath(path) + "' is not accessible. You need permission to perform the read action.");
                }
                fileManagerResponse.CWD = cwd;

                var foundedFiles = new List<FileManagerDirectoryContent>();
                var searchDirectory = new DirectoryInfo(fullPath);
                var files = new List<FileInfo>();
                var directories = new List<DirectoryInfo>();
                if (showHiddenItems)
                {
                    var filteredFileList = GetDirectoryFiles(searchDirectory, files).
                        Where(item => new Regex(WildcardToRegex(searchString), (caseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase)).IsMatch(item.Name));
                    var filteredDirectoryList = GetDirectoryFolders(searchDirectory, directories).
                        Where(item => new Regex(WildcardToRegex(searchString), (caseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase)).IsMatch(item.Name));
                    foreach (FileInfo file in filteredFileList)
                    {
                        var fileDetails = GetFileDetails(Path.Combine(_contentRootPath, file.DirectoryName, file.Name));
                        var hasPermission = ParentsHavePermission(fileDetails);
                        if (hasPermission)
                        {
                            foundedFiles.Add(fileDetails);
                        }
                    }
                    foreach (DirectoryInfo dir in filteredDirectoryList)
                    {
                        var dirDetails = GetFileDetails(Path.Combine(_contentRootPath, dir.FullName));
                        var hasPermission = ParentsHavePermission(dirDetails);
                        if (hasPermission)
                        {
                            foundedFiles.Add(dirDetails);
                        }
                    }
                }
                else
                {
                    var filteredFileList = GetDirectoryFiles(searchDirectory, files).
                       Where(item => new Regex(WildcardToRegex(searchString), (caseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase)).IsMatch(item.Name) && (item.Attributes & FileAttributes.Hidden) == 0);
                    var filteredDirectoryList = GetDirectoryFolders(searchDirectory, directories).
                        Where(item => new Regex(WildcardToRegex(searchString), (caseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase)).IsMatch(item.Name) && (item.Attributes & FileAttributes.Hidden) == 0);
                    foreach (FileInfo file in filteredFileList)
                    {
                        var fileDetails = GetFileDetails(Path.Combine(_contentRootPath, file.DirectoryName, file.Name));
                        var hasPermission = ParentsHavePermission(fileDetails);
                        if (hasPermission)
                        {
                            foundedFiles.Add(fileDetails);
                        }
                    }
                    foreach (DirectoryInfo dir in filteredDirectoryList)
                    {
                        var dirDetails = GetFileDetails(Path.Combine(_contentRootPath, dir.FullName));
                        var hasPermission = ParentsHavePermission(dirDetails);
                        if (hasPermission)
                        {
                            foundedFiles.Add(dirDetails);
                        }
                    }
                }
                fileManagerResponse.Files = foundedFiles;
                return fileManagerResponse;
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while searching file(s) or Folder(s).";
                return ErrorHandle(ex, msgTemplate, fileManagerResponse);
            }
        }
        public FileManagerResponse Upload(string path, HttpFileCollection uploadFiles, string action, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            try
            {
                var pathPermission = GetPathPermission(path);
                if (pathPermission != null && (!pathPermission.Read || !pathPermission.Upload))
                {
                    _accessMessage = pathPermission.Message;
                    throw new UnauthorizedAccessException("'" + GetFileNameFromPath(path) + "' is not accessible. You need permission to perform the upload action.");
                }

                var existFiles = new List<string>();

                for (var idx = 0; idx < uploadFiles.Count; idx++)
                {
                    var file = uploadFiles[idx];
                    if (uploadFiles != null)
                    {
                        var name = Path.GetFileName(file.FileName);
                        var fullName = Path.Combine((_contentRootPath + path), name);
                        fullName = SanitizePath(fullName);
                        var canonicalPath = Path.GetFullPath(fullName);
                        if (!canonicalPath.StartsWith(_contentRootPath))
                        {
                            throw new UnauthorizedAccessException("Entry is outside of the allowed directory.");
                        }

                        if (action == "save")
                        {
                            if (!File.Exists(canonicalPath))
                            {
                                file.SaveAs(canonicalPath);
                            }
                            else
                            {
                                existFiles.Add(canonicalPath);
                            }
                        }
                        else if (action == "remove")
                        {
                            if (File.Exists(canonicalPath))
                            {
                                File.Delete(canonicalPath);
                            }
                            else
                            {
                                var er = new ErrorDetails
                                {
                                    Code = 404,
                                    Message = "File not found."
                                };
                                fileManagerResponse.Error = er;
                            }
                        }
                        else if (action == "replace")
                        {
                            if (File.Exists(canonicalPath))
                            {
                                File.Delete(canonicalPath);
                            }
                            file.SaveAs(canonicalPath);
                        }
                        else if (action == "keepboth")
                        {
                            var newName = canonicalPath;
                            var index = newName.LastIndexOf(".", StringComparison.Ordinal);
                            if (index >= 0)
                                newName = newName.Substring(0, index);
                            var fileCount = 0;
                            while (File.Exists(newName + (fileCount > 0 ? "(" + fileCount + ")" + Path.GetExtension(name) : Path.GetExtension(name))))
                            {
                                fileCount++;
                            }
                            newName = newName + (fileCount > 0 ? "(" + fileCount + ")" : "") + Path.GetExtension(name);
                            file.SaveAs(newName);
                        }
                    }
                }
                if (existFiles.Count != 0)
                {
                    var er = new ErrorDetails
                    {
                        Code = 400,
                        Message = "File already exists.",
                        FileExists = existFiles
                    };
                    fileManagerResponse.Error = er;
                }
                return fileManagerResponse;
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while uploading file(s) or Folder(s).";
                return ErrorHandle(ex, msgTemplate, fileManagerResponse);
            }
        }
        public FileManagerResponse Download(string path, string[] names, params FileManagerDirectoryContent[] data)
        {
            var fileManagerResponse = new FileManagerResponse();
            try
            {
                var physicalPath = GetPath(path);
                var count = 0;
                foreach (var name in names)
                {
                    var isFile = !IsDirectory(physicalPath, name);
                    var filePermission = GetPermission(physicalPath, name, isFile);
                    if (filePermission != null && (!filePermission.Read || !filePermission.Download))
                        throw new UnauthorizedAccessException("'" + path + name + "' is not accessible. Access is denied.");

                    var fullPath = Path.Combine(_contentRootPath + path, name);
                    fullPath = SanitizePath(fullPath);
                    if ((File.GetAttributes(fullPath) & FileAttributes.Directory) != FileAttributes.Directory)
                        count++;
                }
                fileManagerResponse.Details = count == names.Length ? DownloadFile(path, names) : DownloadFolder(path, names);
                return fileManagerResponse;
            }
            catch (Exception ex)
            {
                var msgTemplate = "File Manager: Error while downloading file(s) or Folder(s).";
                return ErrorHandle(ex, msgTemplate, fileManagerResponse);
            }
        }

        #endregion

        public string SanitizePath(string path)
        {
            path = path.Replace("../", "");
            var absolutePath = Path.GetFullPath(path);

            if (!(absolutePath + Path.DirectorySeparatorChar).StartsWith(_contentRootPath + Path.DirectorySeparatorChar,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException("Access to the specified path is not allowed.");
            }

            return absolutePath;
        }
        private FileManagerResponse ErrorHandle(Exception ex, string msgTemplate, FileManagerResponse fileManagerResponse)
        {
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
                        DateModified = ((DateTimeOffset)file.LastWriteTime).ToUnixTimeSeconds().ToString(),
                        DateCreated = ((DateTimeOffset)file.CreationTime).ToUnixTimeSeconds().ToString(),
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
                        DateModified = ((DateTimeOffset)file.LastWriteTime).ToUnixTimeSeconds().ToString(),
                        DateCreated = ((DateTimeOffset)file.CreationTime).ToUnixTimeSeconds().ToString(),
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
                var rootDirectory = new DirectoryInfo(rootPath);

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
                        DateModified = ((DateTimeOffset)subDirectory.LastWriteTime).ToUnixTimeSeconds().ToString(),
                        DateCreated = ((DateTimeOffset)subDirectory.CreationTime).ToUnixTimeSeconds().ToString(),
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
                    DateModified = ((DateTimeOffset)subDirectory.LastWriteTime).ToUnixTimeSeconds().ToString(),
                    DateCreated = ((DateTimeOffset)subDirectory.CreationTime).ToUnixTimeSeconds().ToString(),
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
            string[] index = { "B", "KB", "MB", "GB", "TB", "PB", "EB" }; //Longs run out around EB
            if (fileSize == 0)
            {
                return "0 " + index[0];
            }

            long bytes = Math.Abs(fileSize);
            int loc = Convert.ToInt32(Math.Floor(Math.Log(bytes, 1024)));
            double num = Math.Round(bytes / Math.Pow(1024, loc), 1);
            return (Math.Sign(fileSize) * num) + " " + index[loc];
        }
        private string WildcardToRegex(string pattern)
        {
            return "^" + Regex.Escape(pattern)
                              .Replace(@"\*", ".*")
                              .Replace(@"\?", ".")
                       + "$";
        }
        private FileDetails DownloadFile(string path, string[] names = null)
        {
            var fileDetails = new FileDetails();
            path = Path.GetDirectoryName(path);
            var tempPath = Path.Combine(Path.GetTempPath(), "temp.zip");
            string fullPath;
            if (names == null || names.Length == 0)
            {
                fullPath = (_contentRootPath + path);
                fullPath = SanitizePath(fullPath);
                fileDetails.Content = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            }
            else if (names.Length == 1)
            {
                fullPath = Path.Combine(_contentRootPath + path, names[0]);
                fullPath = SanitizePath(fullPath);
                fileDetails.Content = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
                fileDetails.Name = names[0];
            }
            else if (names.Length > 1)
            {
                var fileName = Guid.NewGuid() + "temp.zip";
                var newFileName = fileName.Substring(36);
                tempPath = Path.Combine(Path.GetTempPath(), newFileName);
                tempPath = tempPath.Replace("../", "");
                File.Delete(tempPath);

                using (var archive = new ZipArchive(new FileStream(tempPath, FileMode.Create), ZipArchiveMode.Create))
                {
                    for (var i = 0; i < names.Count(); i++)
                    {
                        fullPath = Path.Combine((_contentRootPath + path), names[i]);
                        fullPath = SanitizePath(fullPath);
                        if (!string.IsNullOrEmpty(fullPath))
                        {
                            var currentDirectory = Path.Combine((_contentRootPath + path), names[i]);
                            currentDirectory = SanitizePath(currentDirectory);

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

                fileDetails.Content = new FileStream(tempPath, FileMode.Open, FileAccess.Read, FileShare.Delete);
                fileDetails.Name = "files.zip";
            }

            File.Delete(tempPath);
            return fileDetails;
        }
        private FileDetails DownloadFolder(string path, string[] names)
        {
            if (!string.IsNullOrEmpty(path))
            {
                path = Path.GetDirectoryName(path);
            }

            // create a temp.Zip file initially 
            var tempPath = Path.Combine(Path.GetTempPath(), "temp.zip");

            File.Delete(tempPath);

            using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write))
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Create))
            {
                foreach (var name in names)
                {
                    var currentDirectory = Path.Combine((_contentRootPath + path), name);
                    currentDirectory = SanitizePath(currentDirectory);

                    if ((File.GetAttributes(currentDirectory) & FileAttributes.Directory) == FileAttributes.Directory)
                    {
                        // create directory entry
                        archive.CreateEntry(name + "/", CompressionLevel.Fastest);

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
                            archive.CreateEntry(name + dirPath.Substring(currentDirectory.Length) + "/", CompressionLevel.Fastest);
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

            var fileDetails = new FileDetails
            {
                Content = new FileStream(tempPath, FileMode.Open, FileAccess.Read, FileShare.Delete),
                Name = names.Length == 1 ? names[0] + ".zip" : "folders.zip"
            };

            File.Delete(tempPath);

            return fileDetails;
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
            string result = string.Empty;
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

                        throw;
                    }
                }

                // Gets the files in the directory and copy them to the new location.
                FileInfo[] files = dir.GetFiles();
                foreach (FileInfo file in files)
                {
                    try
                    {
                        string oldPath = Path.Combine(sourceDirName, file.Name);
                        oldPath = SanitizePath(oldPath);
                        string temppath = Path.Combine(destDirName, file.Name);
                        temppath = SanitizePath(temppath);
                        File.Copy(oldPath, temppath);
                    }
                    catch (Exception e)
                    {
                        if (e.GetType().Name == "UnauthorizedAccessException")
                        {
                            return file.FullName;
                        }

                        throw;
                    }
                }
                foreach (var direc in dirs)
                {
                    string oldPath = Path.Combine(sourceDirName, direc.Name);
                    oldPath = SanitizePath(oldPath);
                    string temppath = Path.Combine(destDirName, direc.Name);
                    temppath = SanitizePath(temppath);
                    result = DirectoryCopy(oldPath, temppath);
                    if (result != string.Empty)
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

                throw;
            }
        }
        private string DeleteDirectory(string path)
        {
            try
            {
                string result = string.Empty;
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

                        throw;
                    }
                }
                foreach (string dir in dirs)
                {
                    result = DeleteDirectory(dir);
                    if (result != string.Empty)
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

                throw;

            }
        }
        private FileManagerDirectoryContent GetFileDetails(string path)
        {
            path = SanitizePath(path);
            var info = new FileInfo(path);
            var attr = File.GetAttributes(path);
            var isFile = (attr & FileAttributes.Directory) != FileAttributes.Directory;
            var filterPath = GetRelativePath(_contentRootPath, info.DirectoryName + Path.DirectorySeparatorChar);
            return new FileManagerDirectoryContent
            {
                Name = info.Name,
                Size = isFile ? info.Length : 0,
                IsFile = isFile,
                DateModified = ((DateTimeOffset)info.LastWriteTime).ToUnixTimeSeconds().ToString(),
                DateCreated = ((DateTimeOffset)info.CreationTime).ToUnixTimeSeconds().ToString(),
                Type = info.Extension,
                HasChild = !isFile && CheckChild(info.FullName),
                FilterPath = filterPath,
                Permission = GetPermission(GetPath(filterPath), info.Name, isFile)
            };
        }
        private AccessPermission GetPermission(string location, string name, bool isFile)
        {
            var filePermission = new AccessPermission();
            if (isFile)
            {
                if (_accessDetails.AccessRules == null) return null;
                var nameExtension = Path.GetExtension(name).ToLower();
                var fileName = Path.GetFileNameWithoutExtension(name);
                var currentPath = GetFilePath(location + name);
                foreach (var fileRule in _accessDetails.AccessRules)
                {
                    if (!string.IsNullOrEmpty(fileRule.Path) && fileRule.IsFile &&
                        (fileRule.Role == null || fileRule.Role == _accessDetails.Role))
                    {
                        if (fileRule.Path.IndexOf("*.*", StringComparison.Ordinal) > -1)
                        {
                            var parentPath = fileRule.Path.Substring(0,
                                fileRule.Path.IndexOf("*.*", StringComparison.Ordinal));
                            if (currentPath.IndexOf(GetPath(parentPath), StringComparison.Ordinal) == 0 || parentPath == "")
                            {
                                filePermission = UpdateFileRules(filePermission, fileRule);
                            }
                        }
                        else if (fileRule.Path.IndexOf("*.", StringComparison.Ordinal) > -1)
                        {
                            var pathExtension = Path.GetExtension(fileRule.Path).ToLower();
                            var parentPath = fileRule.Path.Substring(0,
                                fileRule.Path.IndexOf("*.", StringComparison.Ordinal));
                            if ((GetPath(parentPath) == currentPath || parentPath == "") && nameExtension == pathExtension)
                            {
                                filePermission = UpdateFileRules(filePermission, fileRule);
                            }
                        }
                        else if (fileRule.Path.IndexOf(".*", StringComparison.Ordinal) > -1)
                        {
                            var pathName = Path.GetFileNameWithoutExtension(fileRule.Path);
                            var parentPath = fileRule.Path.Substring(0,
                                fileRule.Path.IndexOf(pathName + ".*", StringComparison.Ordinal));
                            if ((GetPath(parentPath) == currentPath || parentPath == "") && fileName == pathName)
                            {
                                filePermission = UpdateFileRules(filePermission, fileRule);
                            }
                        }
                        else if (GetPath(fileRule.Path) == GetValidPath(location + name))
                        {
                            filePermission = UpdateFileRules(filePermission, fileRule);
                        }
                    }
                }
                return filePermission;
            }

            if (_accessDetails.AccessRules == null) { return null; }
            foreach (var folderRule in _accessDetails.AccessRules)
            {
                if (folderRule.Path != null && folderRule.IsFile == false &&
                    (folderRule.Role == null || folderRule.Role == _accessDetails.Role))
                {
                    if (folderRule.Path.IndexOf("*", StringComparison.Ordinal) > -1)
                    {
                        var parentPath = folderRule.Path.Substring(0, folderRule.Path.IndexOf("*", StringComparison.Ordinal));
                        if (GetValidPath(location + name).IndexOf(GetPath(parentPath), StringComparison.Ordinal) == 0 ||
                            parentPath == "")
                        {
                            filePermission = UpdateFolderRules(filePermission, folderRule);
                        }
                    }
                    else if (GetPath(folderRule.Path) == GetValidPath(location + name) || GetPath(folderRule.Path) ==
                             GetValidPath(location + name + Path.DirectorySeparatorChar))
                    {
                        filePermission = UpdateFolderRules(filePermission, folderRule);
                    }
                    else if (GetValidPath(location + name).IndexOf(GetPath(folderRule.Path), StringComparison.Ordinal) == 0)
                    {
                        filePermission.Write = HasPermission(folderRule.WriteContents);
                        filePermission.WriteContents = HasPermission(folderRule.WriteContents);
                    }
                }
            }
            return filePermission;
        }
        private string GetPath(string path)
        {
            var fullPath = _contentRootPath + path;
            fullPath = SanitizePath(fullPath);
            var directory = new DirectoryInfo(fullPath);
            return directory.FullName;
        }
        private string GetValidPath(string path)
        {
            DirectoryInfo directory = new DirectoryInfo(SanitizePath(path));
            return directory.FullName;
        }
        private string GetFilePath(string path)
        {
            return Path.GetDirectoryName(path) + Path.DirectorySeparatorChar;
        }
        private string[] GetFolderDetails(string path)
        {
            string[] strArray = path.Split('/'), fileDetails = new string[2];
            var parentPath = "";
            for (var i = 0; i < strArray.Length - 2; i++)
            {
                parentPath += strArray[i] + "/";
            }
            fileDetails[0] = parentPath;
            fileDetails[1] = strArray[strArray.Length - 2];
            return fileDetails;
        }
        private AccessPermission GetPathPermission(string path)
        {
            var fileDetails = GetFolderDetails(path);
            return GetPermission(GetPath(fileDetails[0]), fileDetails[1], false);
        }
        private bool IsDirectory(string path, string fileName)
        {
            var fullPath = Path.Combine(path, fileName);
            fullPath = SanitizePath(fullPath);
            return (File.GetAttributes(fullPath) & FileAttributes.Directory) == FileAttributes.Directory;
        }
        private bool HasPermission(Permission rule)
        {
            return rule == Permission.Allow;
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
