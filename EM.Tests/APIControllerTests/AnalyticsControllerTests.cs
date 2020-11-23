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

    }
}
