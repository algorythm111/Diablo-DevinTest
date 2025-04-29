using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EM.DTO.Logi;
using EM.DTO.Logi.Datasource;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Common;
using EM.LogiServices.Datasource.Services;
using NSubstitute;
using Xunit;

namespace EM.Tests.LogiSymphonyServiceTest
{
    public class LogiApiDatasourceServiceTests
    {
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private readonly ILogiAPIUserSessionManagement _logiAPIUserSessionManagement;
        private readonly LogiApiDatasourceService _logiApiDatasourceService;

        public LogiApiDatasourceServiceTests()
        {
            _logiAPICallHelper = Substitute.For<ILogiAPICallHelper>();
            _logiAPIUserSessionManagement = Substitute.For<ILogiAPIUserSessionManagement>();
            _logiApiDatasourceService = new LogiApiDatasourceService(_logiAPICallHelper, _logiAPIUserSessionManagement);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task RefreshTransform_ShouldReturnLogiAPIResponseDTO()
        {
            // Arrange
            var dataSourceId = Guid.NewGuid();
            var transformId = Guid.NewGuid();
            var expectedResponse = new LogiAPIResponseDTO<LogiCheckOutResultDataDTO>();

            _logiAPICallHelper.GetAdminLoginToken().Returns("adminToken");
            _logiAPICallHelper.GetAuthHeader(Arg.Any<string>()).Returns(new Dictionary<string, IEnumerable<string>>());
            _logiAPICallHelper.PutAsync<Guid, LogiCheckOutResultDataDTO>(Arg.Any<Guid>(), Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>()).Returns(expectedResponse);

            // Act
            var response = await _logiApiDatasourceService.RefreshTransform(dataSourceId, transformId);

            // Assert
            Assert.Equal(expectedResponse, response);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task GetAllDataCubes_ShouldReturnLogiAPIResponseDTO()
        {
            // Arrange
            var projectId = Guid.NewGuid();
            var expectedResponse = new LogiAPIResponseDTO<List<LogiDataCubeInfoDataDTO>>();

            _logiAPICallHelper.GetAdminLoginToken().Returns("adminToken");
            _logiAPICallHelper.GetAuthHeader(Arg.Any<string>()).Returns(new Dictionary<string, IEnumerable<string>>());
            _logiAPICallHelper.PostAsync<LogiQueryDataCubeInfosOptionsDTO, List<LogiDataCubeInfoDataDTO>>(Arg.Any<LogiQueryDataCubeInfosOptionsDTO>(), Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>()).Returns(expectedResponse);

            // Act
            var response = await _logiApiDatasourceService.GetAllDataCubes(projectId);

            // Assert
            Assert.Equal(expectedResponse, response);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task GetDataCube_ShouldReturnLogiAPIResponseDTO()
        {
            // Arrange
            var id = Guid.NewGuid();
            var expectedResponse = new LogiAPIResponseDTO<LogiDataCubeDataDTO>();

            _logiAPICallHelper.GetAdminLoginToken().Returns("adminToken");
            _logiAPICallHelper.GetAuthHeader(Arg.Any<string>()).Returns(new Dictionary<string, IEnumerable<string>>());
            _logiAPICallHelper.GetAsync<LogiDataCubeDataDTO>(Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>()).Returns(expectedResponse);

            // Act
            var response = await _logiApiDatasourceService.GetDataCube(id);

            // Assert
            Assert.Equal(expectedResponse, response);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task GetAllDataSources_ShouldReturnLogiAPIResponseDTO()
        {
            // Arrange
            var expectedResponse = new LogiAPIResponseDTO<LogiInventoryResponseDTO>();

            _logiAPIUserSessionManagement.GetDataDiscoveryToken().Returns(new Dictionary<string, IEnumerable<string>>());
            _logiAPICallHelper.GetAsync<LogiInventoryResponseDTO>(Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>(), Arg.Any<LogiServiceTypeEnum>()).Returns(expectedResponse);

            // Act
            var response = await _logiApiDatasourceService.GetAllDataSources();

            // Assert
            Assert.Equal(expectedResponse, response);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task GetDataSource_ShouldReturnLogiAPIResponseDTO()
        {
            // Arrange
            var id = "123";
            var expectedResponse = new LogiAPIResponseDTO<LogiDatasourceResponseDTO>();

            _logiAPIUserSessionManagement.GetDataDiscoveryToken().Returns(new Dictionary<string, IEnumerable<string>>());
            _logiAPICallHelper.GetAsync<LogiDatasourceResponseDTO>(Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>(), Arg.Any<LogiServiceTypeEnum>()).Returns(expectedResponse);

            // Act
            var response = await _logiApiDatasourceService.GetDataSource(id);

            // Assert
            Assert.Equal(expectedResponse, response);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task UpdateDataSource_ShouldReturnLogiAPIResponseDTO()
        {
            // Arrange
            var datasource = new LogiDatasourceResponseDTO();
            var id = "123";
            var expectedResponse = new LogiAPIResponseDTO<LogiDatasourceResponseDTO>();

            _logiAPIUserSessionManagement.GetDataDiscoveryToken().Returns(new Dictionary<string, IEnumerable<string>>());
            _logiAPICallHelper.PutAsync<LogiDatasourceResponseDTO, LogiDatasourceResponseDTO>(Arg.Any<LogiDatasourceResponseDTO>(), Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>(), Arg.Any<LogiServiceTypeEnum>()).Returns(expectedResponse);

            // Act
            var response = await _logiApiDatasourceService.UpdateDataSource(datasource, id);

            // Assert
            Assert.Equal(expectedResponse, response);
        }
    }
}
