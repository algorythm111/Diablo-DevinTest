using EM.DTO.Logi;
using EM.DTO.Logi.Datasource;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Datasource.Interfaces;
using EM.Tests.Fixtures;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.LogiServiceTests
{
    [Trait("TestCategory", "UnitTest")]
    public class LogiDatasourceServiceTest
    {
        private const string sourceId = "66c5c6b4f65ed107d1202b79";
        private readonly ILogiApiDatasourceService _logiAPIDatasourceService;
        public LogiDatasourceServiceTest()
        {
            AutomapperFixture.Initialize();
            _logiAPIDatasourceService = Substitute.For<ILogiApiDatasourceService>();
        }

        [Fact]
        public async Task GetSecurityIds_ShouldReturnSuccessResponse()
        {
            // Arrange
            _logiAPIDatasourceService.GetSecurityIds(DatasourceSecurityIdentityType.ALL).Returns(new LogiAPIResponseDTO<LogiSecurityIdsDto>()
            {
                IsSuccess = true,
                Result = new LogiSecurityIdsDto
                {
                    Content = new List<LogiSecurityIds>
                    {
                        new LogiSecurityIds
                        {
                            Id = "6788992312631823",
                            Type = DatasourceSecurityIdentityType.USER.ToString(),
                            Label = "abc.xyz"
                        }
                    }
                }

            });

            // Act
            var result = await _logiAPIDatasourceService.GetSecurityIds(DatasourceSecurityIdentityType.ALL);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Result);
            Assert.Equal("6788992312631823", result.Result.Content.Select(x => x.Id).First());
        }

        [Fact]
        public async Task GetDatasourceField_ShouldReturnSuccessResponse()
        {
            // Arrange
            _logiAPIDatasourceService.GetDatasourceField(sourceId).Returns(new LogiAPIResponseDTO<LogiDatasourceField>()
            {
                IsSuccess = true,
                Result = new LogiDatasourceField
                {
                    Content = new List<LogiDatasourceFieldContent>
                    {
                        new LogiDatasourceFieldContent
                        {
                            Name = "Test1",
                            Label = "abc.xyz"
                        }
                    }
                }

            });

            // Act
            var result = await _logiAPIDatasourceService.GetDatasourceField(sourceId);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Result);
            Assert.Equal("Test1", result.Result.Content.Select(x => x.Name).First());
        }

        [Fact]
        public async Task GetDatasourceSecurityFilter_ShouldReturnSuccessResponse()
        {
            // Arrange
            var grpId = Guid.NewGuid().ToString();
            _logiAPIDatasourceService.GetDatasourceSecurityRowFilters(sourceId).Returns(new LogiAPIResponseDTO<LogiDatasourceRowFilterDto>()
            {
                IsSuccess = true,
                Result = new LogiDatasourceRowFilterDto
                {
                    Content = new List<LogiDatasourceFilterContent>
                    {
                        new LogiDatasourceFilterContent
                        {
                            Id = "6788992312631823",
                            Sids = new List<Sid> {
                                new Sid
                                {
                                    Id = grpId,
                                    Type = DatasourceSecurityIdentityType.GROUP.ToString(),
                                    Label = "Group Test 1"
                                }
                            }
                        }
                    }
                }

            });

            // Act
            var result = await _logiAPIDatasourceService.GetDatasourceSecurityRowFilters(sourceId);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Result);
            Assert.Equal(grpId, result.Result.Content.Select(x => x.Sids.First().Id).First());
        }

        [Fact]
        public async Task GetDatasourceSecurityField_ShouldReturnSuccessResponse()
        {
            // Arrange
            var grpId = Guid.NewGuid().ToString();
            _logiAPIDatasourceService.GetDatasourceSecurityColumnFilters(sourceId).Returns(new LogiAPIResponseDTO<LogiDatasourceSecurityFieldDto>()
            {
                IsSuccess = true,
                Result = new LogiDatasourceSecurityFieldDto
                {
                    Content = new List<LogiDatasourceSecurityFieldContent>
                    {
                        new LogiDatasourceSecurityFieldContent
                        {
                            Name = "Test1",
                            Sids = new List<Sid> {
                                new Sid
                                {
                                    Id = grpId,
                                    Type = DatasourceSecurityIdentityType.GROUP.ToString(),
                                    Label = "Group Test 1"
                                }
                            }
                        }
                    }
                }

            });

            // Act
            var result = await _logiAPIDatasourceService.GetDatasourceSecurityColumnFilters(sourceId);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Result);
            Assert.Equal(grpId, result.Result.Content.Select(x => x.Sids.First().Id).First());
        }

        [Fact]
        public async Task SaveDatasourceSecurityField_ShouldReturnSuccessResponse()
        {
            // Arrange
            var grpId = Guid.NewGuid().ToString();
            var dto = new LogiColumnFilterDto
            {
                
                Name = "Test1",
                Sids = new List<Sid>
                {
                    new Sid
                    {
                        Id = grpId,
                        Type = DatasourceSecurityIdentityType.GROUP.ToString(),
                        Label = "Group Test 1"
                    }
                }
            };
            _logiAPIDatasourceService.SaveDatasourceSecurityColumnFilters(sourceId, dto).Returns(new LogiAPIResponseDTO<LogiColumnFilterDto>()
            {
                IsSuccess = true,
                Result = new LogiColumnFilterDto
                {
                    Id = grpId,
                    Name = "Test1",
                    Sids = new List<Sid>
                    {
                        new Sid
                        {
                            Id = grpId,
                            Type = DatasourceSecurityIdentityType.GROUP.ToString(),
                            Label = "Group Test 1"
                        }
                    }
                }

            });

            // Act
            var result = await _logiAPIDatasourceService.SaveDatasourceSecurityColumnFilters(sourceId, dto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Result);
            Assert.Equal(grpId, result.Result.Id);
        }

        [Fact]
        public async Task SaveDatasourceSecurityFilter_ShouldReturnSuccessResponse()
        {
            // Arrange
            var grpId = Guid.NewGuid().ToString();
            var dto = new LogiRowFilterDto
            {

                Name = "Test1",
                Sids = new List<Sid>
                {
                    new Sid
                    {
                        Id = grpId,
                        Type = DatasourceSecurityIdentityType.GROUP.ToString(),
                        Label = "Group Test 1"
                    }
                }
            };
            _logiAPIDatasourceService.SaveDatasourceSecurityRowFilters(sourceId, dto).Returns(new LogiAPIResponseDTO<LogiRowFilterDto>()
            {
                IsSuccess = true,
                Result = new LogiRowFilterDto
                {
                    Id = grpId,
                    Name = "Test1",
                    Sids = new List<Sid>
                    {
                        new Sid
                        {
                            Id = grpId,
                            Type = DatasourceSecurityIdentityType.GROUP.ToString(),
                            Label = "Group Test 1"
                        }
                    }
                }

            });

            // Act
            var result = await _logiAPIDatasourceService.SaveDatasourceSecurityRowFilters(sourceId, dto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Result);
            Assert.Equal(grpId, result.Result.Id);
        }
    }
}
