using EM.BusinessLogic.FileManager.Base;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Services;
using NSubstitute;
using System;
using System.Reflection;
using System.Web;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Services
{
    [Trait("TestCategory", "UnitTest")]
    public class FileManagerServiceTests
    {
        public class FileOperations
        {
            private const int CompanyId = 101;
            private const string BasePath = "\\\\engSpl4";
            private const string RootFolder = "CompanyFolder";

            private readonly FileManagerDirectoryContent _args;
            private readonly FileManagerResponse _expectedResult;
            private readonly IPhysicalFileProviderBase _physicalFileProvider;
            private readonly FileManagerService _fileManagerService;

            public FileOperations()
            {
                _args = new FileManagerDirectoryContent { Path = "/" };
                _expectedResult = new FileManagerResponse();

                _physicalFileProvider = Substitute.For<IPhysicalFileProviderBase>();

                var fileManagerRepository = Substitute.For<IFileManagerRepository>();
                fileManagerRepository.GetRootFolder(Arg.Any<int>()).Returns(RootFolder);

                _fileManagerService = new FileManagerService(fileManagerRepository, _physicalFileProvider);

            }

            [Fact]
            public void Read_Returns_Valid_Files_Or_Folder()
            {
                // Arrange
                _args.Action = FileOperation.Read;

                // Mock
                _physicalFileProvider.GetFiles(Arg.Any<string>(), Arg.Any<bool>()).Returns(_expectedResult);

                // Act
                var result = _fileManagerService.FileOperations(CompanyId, BasePath, _args);

                // Assert
                Assert.Equal(_expectedResult, result);
            }

            [Fact]
            public void Delete_Deletes_Selected_Files_Or_Folder()
            {
                // Arrange
                _args.Action = FileOperation.Delete;
                _args.Path = "/TestFolder";
                _args.Names = new string[] { "test.txt" };

                // Mock
                _physicalFileProvider.Delete(Arg.Any<string>(), Arg.Any<string[]>()).Returns(_expectedResult);

                // Act
                var result = _fileManagerService.FileOperations(CompanyId, BasePath, _args);

                // Assert
                Assert.Equal(_expectedResult, result);
            }

            [Fact]
            public void Copy_Copies_Selected_Files_Or_Folder()
            {
                // Arrange
                _args.Action = FileOperation.Copy;

                // Mock
                _physicalFileProvider
                    .Copy(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string[]>(), Arg.Any<string[]>(),
                        Arg.Any<FileManagerDirectoryContent>(), Arg.Any<FileManagerDirectoryContent[]>())
                    .Returns(_expectedResult);


                // Act
                var result = _fileManagerService.FileOperations(CompanyId, BasePath, _args);

                // Assert
                Assert.Equal(_expectedResult, result);
            }

            [Fact]
            public void Move_Moves_Selected_Files_Or_Folder()
            {
                // Arrange
                _args.Action = FileOperation.Move;

                // Mock
                _physicalFileProvider
                    .Move(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string[]>(), Arg.Any<string[]>(),
                        Arg.Any<FileManagerDirectoryContent>(), Arg.Any<FileManagerDirectoryContent[]>())
                    .Returns(_expectedResult);

                // Act
                var result = _fileManagerService.FileOperations(CompanyId, BasePath, _args);

                // Assert
                Assert.Equal(_expectedResult, result);
            }

            [Fact]
            public void Details_Details_Selected_Files_Or_Folder()
            {
                // Arrange
                _args.Action = FileOperation.Details;

                // Mock
                _physicalFileProvider
                    .Details(Arg.Any<string>(), Arg.Any<string[]>(), Arg.Any<FileManagerDirectoryContent[]>())
                    .Returns(_expectedResult);

                // Act
                var result = _fileManagerService.FileOperations(CompanyId, BasePath, _args);

                // Assert
                Assert.Equal(_expectedResult, result);
            }

            [Fact]
            public void Create_Creates_A_New_Folder()
            {
                // Arrange
                _args.Action = FileOperation.Create;

                // Mock
                _physicalFileProvider
                    .Create(Arg.Any<string>(), Arg.Any<string>())
                    .Returns(_expectedResult);

                // Act
                var result = _fileManagerService.FileOperations(CompanyId, BasePath, _args);

                // Assert
                Assert.Equal(_expectedResult, result);
            }

            [Fact]
            public void Search_Returns_List_Of_Files_Or_Folder()
            {
                // Arrange
                _args.Action = FileOperation.Search;

                // Mock
                _physicalFileProvider
                    .Search(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<bool>(), Arg.Any<FileManagerDirectoryContent[]>())
                    .Returns(_expectedResult);

                // Act
                var result = _fileManagerService.FileOperations(CompanyId, BasePath, _args);

                // Assert
                Assert.Equal(_expectedResult, result);
            }

            [Fact]
            public void Rename_Renames_A_File_Or_Folder()
            {
                // Arrange
                _args.Action = FileOperation.Rename;
                _args.Path = "/Folder1/";
                _args.Name = "File1.txt";
                _args.NewName = "NewFile.txt";
                _args.ShowFileExtension = true;
                _args.Data = new FileManagerDirectoryContent[] { };

                // Mock
                _physicalFileProvider
                    .Rename(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<bool>(), Arg.Any<FileManagerDirectoryContent[]>())
                    .Returns(_expectedResult);

                // Act
                var result = _fileManagerService.FileOperations(CompanyId, BasePath, _args);

                // Assert
                Assert.Equal(_expectedResult, result);
            }

            [Fact]
            public void Invalid_Action_Returns_Error()
            {
                // Arrange
                _args.Action = "invalid_action";
                _expectedResult.Error = new ErrorDetails { Code = "400", Message = "Invalid action." };

                // Act
                var result = _fileManagerService.FileOperations(CompanyId, BasePath, _args);

                // Assert
                Assert.Equal(_expectedResult.Error.Code, result.Error.Code);
                Assert.Equal(_expectedResult.Error.Message, result.Error.Message);
            }

            [Fact]
            public void Delete_RootFolder_ReturnsError()
            {
                // Arrange
                _args.Action = FileOperation.Delete;
                _args.TargetData = null;
                _args.Path = string.Empty;
                _expectedResult.Error = new ErrorDetails { Code = "401", Message = "Restricted to modify the root folder." };

                // Act
                var result = _fileManagerService.FileOperations(CompanyId, BasePath, _args);

                // Assert
                Assert.Equal(_expectedResult.Error.Code, result.Error.Code);
                Assert.Equal(_expectedResult.Error.Message, result.Error.Message);
            }

            [Fact]
            public void Rename_RootFolder_ReturnsError()
            {
                // Arrange
                _args.Action = FileOperation.Rename;
                _args.TargetData = null;
                _args.Path = string.Empty;
                _expectedResult.Error = new ErrorDetails { Code = "401", Message = "Restricted to modify the root folder." };

                // Act
                var result = _fileManagerService.FileOperations(CompanyId, BasePath, _args);

                // Assert
                Assert.Equal(_expectedResult.Error.Code, result.Error.Code);
                Assert.Equal(_expectedResult.Error.Message, result.Error.Message);
            }

            [Fact]
            public void Upload_Uploads_Files_Or_Folder()
            {
                // Arrange
                var httpFileCollection = (HttpFileCollection)Activator.CreateInstance(typeof(HttpFileCollection),
                    BindingFlags.NonPublic | BindingFlags.Instance,
                    null,
                    new object[] { },
                    null);

                // Mock
                _physicalFileProvider.Upload(Arg.Any<string>(), Arg.Any<HttpFileCollection>(), Arg.Any<string>(),
                        Arg.Any<FileManagerDirectoryContent[]>())
                    .Returns(_expectedResult);

                // Act
                var result = _fileManagerService.Upload(CompanyId, BasePath, httpFileCollection, _args.Path, _args.Action);

                // Assert
                Assert.Equal(_expectedResult, result);
            }
        }
    }
}
