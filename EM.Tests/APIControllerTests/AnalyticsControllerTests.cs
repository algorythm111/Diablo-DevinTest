using EM.DTO.CapControls;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.WebPages.Scope;
using EM.BusinessLogic.CapControls;
using EM.BusinessLogic.CapControls.Interfaces;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class AnalyticsControllerTests : BaseTest
    {
        public AnalyticsControllerTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact(Skip = "Ignore")]
        public void OutcomeScenarioReportTest()
        {
            int companyId = 154526;
            int scenarioId = 1000024;
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, 22, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AnalyticsController(AnalyticsRepository, AnalyticsValidationRepository, AnalyticsReportRepository)              
                                { ControllerContext = context };

            var result = controller.OutcomeScenarioReport(scenarioId);
            var OSResult = result.Content.ReadAsAsync<OutcomeScenarioReportResultDTO>().Result;

            Assert.NotNull(OSResult);
            Assert.Equal(154526, OSResult.CompanyId);
            Assert.Equal(1000043, OSResult.Scenario.ScenarioID);
        }

        [Fact(Skip = "Ignore")]
        public void PIUExitReportTest()
        {
            int companyId = 154526;
            int scenarioId = 1000024;
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, 22, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AnalyticsController(AnalyticsRepository, AnalyticsValidationRepository, AnalyticsReportRepository)
                { ControllerContext = context };

            
            ReportRequest request = new ReportRequest();
            request.ExitDate = "1/1/2020".ToDateTime();
            request.Summary = true;
            var response = controller.PIUExitReport(request);
            var result = response.Content.ReadAsAsync<PIUExitReportDTO>().Result;

            Assert.NotNull(result);
            Assert.Equal(15, result.ColumnHeaders.Count);

        }

    }
}
