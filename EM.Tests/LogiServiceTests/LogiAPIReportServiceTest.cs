using EM.DTO.Logi;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Common;
using EM.LogiServices.Report.Services;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.LogiServiceTests
{
    [Trait("TestCategory", "UnitTest")]
    public class LogiApiReportServiceTest
    {
        [Fact]
        public async Task GetManagedDashboards_ShouldReturnListOfDashboards()
        {
            // Arrange
            var logiAPICallHelper = Substitute.For<ILogiAPICallHelper>();
            var logiAPIUserSessionManagement = Substitute.For<ILogiAPIUserSessionManagement>();
            var service = new LogiApiReportService(logiAPICallHelper, logiAPIUserSessionManagement);
            var ids = new Guid[] { Guid.NewGuid() };
            var expectedResponse = new LogiAPIResponseDTO<IList<LogiViewData>>();

            logiAPICallHelper.PostAsync<Guid[], IList<LogiViewData>>(ids, Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(expectedResponse);

            // Act
            var response = await service.GetManagedDashboards(ids);

            // Assert
            Assert.Same(expectedResponse, response);
        }

        [Fact]
        public async Task GetManagedReports_ShouldReturnListOfReports()
        {
            // Arrange
            var logiAPICallHelper = Substitute.For<ILogiAPICallHelper>();
            var logiAPIUserSessionManagement = Substitute.For<ILogiAPIUserSessionManagement>();
            var service = new LogiApiReportService(logiAPICallHelper, logiAPIUserSessionManagement);
            var ids = new Guid[] { Guid.NewGuid() };
            var expectedResponse = new LogiAPIResponseDTO<IList<LogiViewData>>();

            logiAPICallHelper.PostAsync<Guid[], IList<LogiViewData>>(ids, Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(expectedResponse);

            // Act
            var response = await service.GetManagedReports(ids);

            // Assert
            Assert.Same(expectedResponse, response);
        }

        [Fact]
        public async Task GetComposerDashboards_ShouldReturnDashboardData()
        {
            // Arrange
            var logiAPICallHelper = Substitute.For<ILogiAPICallHelper>();
            var logiAPIUserSessionManagement = Substitute.For<ILogiAPIUserSessionManagement>();
            var service = new LogiApiReportService(logiAPICallHelper, logiAPIUserSessionManagement);
            var expectedResponse = new LogiAPIResponseDTO<LogiComposerDashboardDto>();

            logiAPICallHelper.GetAsync<LogiComposerDashboardDto>(Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>(), Arg.Any<LogiServiceTypeEnum>())
                .Returns(expectedResponse);

            // Act
            var response = await service.GetDiscoveryDashboards();

            // Assert
            Assert.Same(expectedResponse, response);
        }

        [Fact]
        public async Task GetExportDashboards_ShouldReturnExportDashboardData()
        {
            // Arrange
            var logiAPICallHelper = Substitute.For<ILogiAPICallHelper>();
            var logiAPIUserSessionManagement = Substitute.For<ILogiAPIUserSessionManagement>();
            var service = new LogiApiReportService(logiAPICallHelper, logiAPIUserSessionManagement);
            var dashboardIds = new string[] { "123" };
            var expectedResponse = new LogiAPIResponseDTO<LogiComposerExportDashboard>();

            logiAPICallHelper.GetAsync<LogiComposerExportDashboard>(Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>(), Arg.Any<LogiServiceTypeEnum>())
                .Returns(expectedResponse);

            // Act
            var response = await service.GetExportDashboards(dashboardIds);

            // Assert
            Assert.Same(expectedResponse, response);
        }
    }
}
