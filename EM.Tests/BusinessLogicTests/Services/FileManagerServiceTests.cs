using EM.BusinessLogic.FileManager.Base;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Services;
using NSubstitute;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Services
{
    [Trait("TestCategory", "UnitTest")]
    public class FileManagerServiceTests
    {
        public class FileOperations
        {

            [Fact]
            public void Read_Should_Return_Expected_Result()
            {
                // Arrange
                var companyId = 101;
                var basePath = "\\engspl4";
                var args = new FileManagerDirectoryContent { Action = "read", Path = "Files", ShowHiddenItems = false };
                const string rootFolder = "CompanyFolder";
                var expectedResult = new FileManagerResponse
                {
                    Files = new[] { new FileManagerDirectoryContent { Name = "file1.txt", IsFile = true }, new FileManagerDirectoryContent { Name = "file2.txt", IsFile = true } }
                };


                var fileManagerRepository = Substitute.For<IFileManagerRepository>();
                var physicalFileProvider = Substitute.For<IPhysicalFileProviderBase>();
                var fileManagerService = CreateUUT(fileManagerRepository, physicalFileProvider);

                // Mock
                fileManagerRepository.GetRootFolder(Arg.Any<int>()).Returns(rootFolder);
                physicalFileProvider.GetFiles(Arg.Any<string>(), Arg.Any<bool>()).Returns(expectedResult);


                // Act
                var result = fileManagerService.FileOperations(companyId, basePath, args);

                // Assert
                Assert.Equal(expectedResult, result);
            }

            [Fact]
            public void Delete_Should_Return_Expected_Result()
            {
                // Arrange
                var companyId = 101;
                var basePath = "\\engspl4";
                var args = new FileManagerDirectoryContent { Action = "delete", Path = "Files", Names = new[] { "file1.txt", "file2.txt" } };
                const string rootFolder = "CompanyFolder";
                var expectedResult = new FileManagerResponse
                {
                    Files = new[]
                    {
                        new FileManagerDirectoryContent
                        {
                            Action = "delete",
                            Name = "file1.txt"
                        },
                        new FileManagerDirectoryContent
                        {
                            Action = "delete",
                            Name = "file2.txt"
                        }
                    }
                };


                var fileManagerRepository = Substitute.For<IFileManagerRepository>();
                var physicalFileProvider = Substitute.For<IPhysicalFileProviderBase>();
                var fileManagerService = CreateUUT(fileManagerRepository, physicalFileProvider);

                // Mock
                fileManagerRepository.GetRootFolder(Arg.Any<int>()).Returns(rootFolder);
                physicalFileProvider.Delete(Arg.Any<string>(), Arg.Any<string[]>()).Returns(expectedResult);


                // Act
                var result = fileManagerService.FileOperations(companyId, basePath, args);

                // Assert
                Assert.Equal(expectedResult, result);
            }

            [Fact]
            public void Invalid_Action_Should_Return_Error()
            {
                // Arrange
                var companyId = 101;
                var basePath = "\\engspl4";
                const string rootFolder = "CompanyFolder";
                var args = new FileManagerDirectoryContent { Action = "invalid_action" };
                var expectedResponse = new FileManagerResponse
                {
                    Error = new ErrorDetails { Code = "400", Message = "Invalid action." }
                };


                var fileManagerRepository = Substitute.For<IFileManagerRepository>();
                var physicalFileProvider = Substitute.For<IPhysicalFileProviderBase>();
                var fileManagerService = CreateUUT(fileManagerRepository, physicalFileProvider);

                // Mock
                fileManagerRepository.GetRootFolder(Arg.Any<int>()).Returns(rootFolder);

                // Act
                var result = fileManagerService.FileOperations(companyId, basePath, args);

                // Assert
                Assert.Equal(expectedResponse.Error.Code, result.Error.Code);
                Assert.Equal(expectedResponse.Error.Message, result.Error.Message);
            }

            [Fact]
            public void Delete_Should_Return_Error_When_TargetPath_Is_Null_And_Path_Is_Empty()
            {
                // Arrange
                var companyId = 101;
                var basePath = "\\engspl4";
                const string rootFolder = "CompanyFolder";
                var args = new FileManagerDirectoryContent { Action = "delete", TargetPath = null, Path = "" };
                var expected = new FileManagerResponse { Error = new ErrorDetails { Code = "401", Message = "Restricted to modify the root folder." } };


                var fileManagerRepository = Substitute.For<IFileManagerRepository>();
                var physicalFileProvider = Substitute.For<IPhysicalFileProviderBase>();
                var fileManagerService = CreateUUT(fileManagerRepository, physicalFileProvider);

                // Mock
                fileManagerRepository.GetRootFolder(Arg.Any<int>()).Returns(rootFolder);
                physicalFileProvider.Delete(Arg.Any<string>(), Arg.Any<string[]>()).Returns(expected);

                // Act
                var result = fileManagerService.FileOperations(companyId, basePath, args);

                // Assert
                Assert.Equal(expected.Error.Code, result.Error.Code);
                Assert.Equal(expected.Error.Message, result.Error.Message);
            }

            [Fact]
            public void Delete_File_Without_Name_Should_Return_Error()
            {
                // Arrange
                var companyId = 101;
                var basePath = "\\engspl4";
                const string rootFolder = "CompanyFolder";
                var args = new FileManagerDirectoryContent
                {
                    Action = "delete",
                    Path = "/Documents/",
                    TargetPath = "",
                    Names = new string[] { }
                };
                var expected = new FileManagerResponse { Error = new ErrorDetails { Code = "400", Message = "File name(s) not provided." } };


                var fileManagerRepository = Substitute.For<IFileManagerRepository>();
                var physicalFileProvider = Substitute.For<IPhysicalFileProviderBase>();
                var fileManagerService = CreateUUT(fileManagerRepository, physicalFileProvider);

                // Mock
                fileManagerRepository.GetRootFolder(Arg.Any<int>()).Returns(rootFolder);
                physicalFileProvider.Delete(Arg.Any<string>(), Arg.Any<string[]>()).Returns(expected);

                // Act
                var result = fileManagerService.FileOperations(companyId, basePath, args);

                // Assert
                Assert.Equal(expected.Error.Code, result.Error.Code);
                Assert.Equal(expected.Error.Message, result.Error.Message);
            }

            [Fact]
            public void Rename_File_Without_New_Name_Should_Return_Error()
            {
                // Arrange
                var companyId = 101;
                var basePath = "\\engspl4";
                const string rootFolder = "CompanyFolder";
                var args = new FileManagerDirectoryContent
                {
                    Action = "rename",
                    Path = "/Documents/",
                    TargetPath = "",
                    Names = new string[] { "file.txt" },
                    NewName = ""
                };
                var expected = new FileManagerResponse { Error = new ErrorDetails { Code = "400", Message = "New file name not provided." } };


                var fileManagerRepository = Substitute.For<IFileManagerRepository>();
                var physicalFileProvider = Substitute.For<IPhysicalFileProviderBase>();
                var fileManagerService = CreateUUT(fileManagerRepository, physicalFileProvider);

                // Mock
                fileManagerRepository.GetRootFolder(Arg.Any<int>()).Returns(rootFolder);
                physicalFileProvider.Rename(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(),
                    Arg.Any<bool>(), Arg.Any<FileManagerDirectoryContent[]>()).Returns(expected);

                // Act
                var result = fileManagerService.FileOperations(companyId, basePath, args);

                // Assert
                Assert.Equal(expected.Error.Code, result.Error.Code);
                Assert.Equal(expected.Error.Message, result.Error.Message);
            }

            [Fact]
            public void Folder_Without_Name_Should_Return_Error()
            {
                // Arrange
                var companyId = 101;
                var basePath = "\\engspl4";
                const string rootFolder = "CompanyFolder";
                var args = new FileManagerDirectoryContent
                {
                    Action = "create",
                    Path = "/Documents/",
                    Name = ""
                };
                var expected = new FileManagerResponse { Error = new ErrorDetails { Code = "400", Message = "Folder name not provided." } };


                var fileManagerRepository = Substitute.For<IFileManagerRepository>();
                var physicalFileProvider = Substitute.For<IPhysicalFileProviderBase>();
                var fileManagerService = CreateUUT(fileManagerRepository, physicalFileProvider);

                // Mock
                fileManagerRepository.GetRootFolder(Arg.Any<int>()).Returns(rootFolder);
                physicalFileProvider.Create(Arg.Any<string>(), Arg.Any<string>()).Returns(expected);

                // Act
                var result = fileManagerService.FileOperations(companyId, basePath, args);

                // Assert
                Assert.Equal(expected.Error.Code, result.Error.Code);
                Assert.Equal(expected.Error.Message, result.Error.Message);
            }
        }

        private static FileManagerService CreateUUT(IFileManagerRepository fileManagerRepository,
            IPhysicalFileProviderBase physicalFileProvider)
        {
            return new FileManagerService(fileManagerRepository, physicalFileProvider);
        }

    }
}
