using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EM.DTO.Logi;
using EM.LogiServices.Common;
using EM.LogiServices.Project.Services;
using NSubstitute;
using Xunit;

namespace EM.Tests
{
    public class LogiApiProjectServiceTest
    {
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private readonly ILogiAPIUserSessionManagement _logiAPIUserSessionManagement;
        private readonly LogiApiProjectService _logiApiProjectService;

        public LogiApiProjectServiceTest()
        {
            _logiAPICallHelper = Substitute.For<ILogiAPICallHelper>();
            _logiAPIUserSessionManagement = Substitute.For<ILogiAPIUserSessionManagement>();
            _logiApiProjectService = new LogiApiProjectService(_logiAPICallHelper, _logiAPIUserSessionManagement);
        }

        [Fact]
        public async Task GetProjectDetails_ShouldReturnDto()
        {
            // Arrange
            var data = new LogiProjectDTO(Guid.NewGuid());
            var sessionId = "testSessionId";
            var expectedResponse = new LogiAPIResponseDTO<LogiProjectDataDto>();

            _logiAPICallHelper.GetAuthHeader(sessionId).Returns(new Dictionary<string, IEnumerable<string>>());
            _logiAPICallHelper.GetAsync<LogiProjectDataDto>(Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(expectedResponse);

            // Act
            var response = await _logiApiProjectService.GetProjectDetails(data, sessionId);

            // Assert
            Assert.Equal(expectedResponse, response);
        }

        [Fact]
        public async Task GetAllProjectDashboardsandReports_ShouldReturnDto()
        {
            // Arrange
            var getProjectItemsOptions = new LogiGetProjectItemsOptions();
            var expectedResponse = new LogiAPIResponseDTO<List<LogiFileDataDto>>();
            _logiAPICallHelper.PostAsync<LogiGetProjectItemsOptions, List<LogiFileDataDto>>(Arg.Any<LogiGetProjectItemsOptions>(), Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(expectedResponse);

            // Act
            var response = await _logiApiProjectService.GetAllProjectDashboardsandReports(getProjectItemsOptions);

            // Assert
            Assert.Equal(expectedResponse, response);
        }
    }
}
