using EM.BusinessLogic.CapControls;
using EM.DTO;
using EM.DTO.CapControls;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Net.Http;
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
            int companyId = 154314;
            int scenarioId = 1000024;
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, 22, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);            
            var controller = new CapControlsController(CapControlsRepository, CompanyRepository, UserRepository) { ControllerContext = context };
            var result = controller.OutcomeScenarioReport(scenarioId);
            var OSResult = result.Content.ReadAsAsync<MetaData<OutcomeScenarioReportResultDTO>>().Result;

            Assert.NotNull(OSResult.Data);
            var reportResult = OSResult.Data;
            Assert.Equal(154526, reportResult.CompanyId);
            Assert.True(reportResult.PositiveAdjustments.Count > 0);
        }

        [Fact(Skip = "Ignore")]
        public void OutcomeScenarioReportEVTest()
        {
            int companyId = 154526;
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, 22, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);            
            var controller = new CapControlsController(CapControlsRepository, CompanyRepository, UserRepository) { ControllerContext = context };
            var result = controller.OutcomeScenarioReport(1000000, Convert.ToDateTime("1/1/2020"));
            var OSResult = result.Content.ReadAsAsync<MetaData<OutcomeScenarioReportResultDTO>>().Result;

            Assert.NotNull(OSResult.Data);
            var reportResult = OSResult.Data;
            Assert.Equal(154526, reportResult.CompanyId);
            Assert.True(reportResult.CarveOutAdjustmentsToEVTable.Count > 0);
        }

        [Fact(Skip = "Ignore")]
        public void PIUExitReportTest()
        {
            int companyId = 154315;  //154315; 154314
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, 22, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new CapControlsController(CapControlsRepository, CompanyRepository, UserRepository) { ControllerContext = context };

            ReportRequest request = new ReportRequest();
            request.ExitDate = "1/1/2021".ToDateTime();
            request.Summary = true;
            var response = controller.PIUExitReport(request);
            var result = response.Content.ReadAsAsync<MetaData<PIUExitReportDTO>>().Result;

            Assert.NotNull(result.Data);
            var reportResult = result.Data;
            Assert.Equal(15, reportResult.ColumnHeaders.Count);

            setup.CleanupSession(suid);

        }

        [Fact(Skip = "Ignore")]
        public void BreakpointReportTest()
        {
            int companyId = 154315; //154313 154314 154315 154526
            DateTime exitDate = Convert.ToDateTime("12/31/2020");
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, 22, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new CapControlsController(CapControlsRepository, CompanyRepository, UserRepository) { ControllerContext = context };
            var result = controller.BreakpointReport(exitDate);
            var OSResult = result.Content.ReadAsAsync<MetaData<System.Collections.Generic.List<BreakpointReportDTO>>>().Result;

            Assert.NotNull(OSResult.Data);
            var reportResult = OSResult.Data;
            //Assert.Equal(154526, reportResult.CompanyId);
            //Assert.True(reportResult.PositiveAdjustments.Count > 0);
        }

        [Fact(Skip = "Ignore")]
        public void PersonalOutcomeReportTest()
        {
            //int companyId = 154526;
            //int scenarioId = 1000024;

            int companyId = 154314;
            int scenarioId = 1000063;

            List<string> invSelect = new List<string>();

            invSelect.Add("4646108");


            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, 22, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new CapControlsController(CapControlsRepository, CompanyRepository, UserRepository) { ControllerContext = context };
            var result = controller.PersonalOutcomeReport(scenarioId,false,invSelect);
            var OSResult = result.Content.ReadAsAsync<MetaData<PersonalOutcomeReportDTO>>().Result;

            Assert.NotNull(OSResult.Data);
            var reportResult = OSResult.Data;
            Assert.True(reportResult.InvestorList.Count > 0);
        }

    }
}
