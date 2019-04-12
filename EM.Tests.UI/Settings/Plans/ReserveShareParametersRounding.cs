using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Securities;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Settings.Plans
{
    public class ReserveShareParametersRounding : BaseDiabloTest
    {
        private Security security;
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [IncludeBrowser(Browser.Chrome)]
        [Priority(2)]
        [TestCase(19649, AwardType.ISO)]
        [TestCase(19650, AwardType.NQSO)]
        [TestCase(19651, AwardType.RSA)]
        [TestCase(19652, AwardType.RSU)]
        [TestCase(19653, AwardType.PSUM)]
        [TestCase(19654, AwardType.PNQ)]
        public void ReserveShareParametersRoundingTest(int TC, AwardType awardType)
        {
            var asOfDate = new DateTime(2016, 1, 1);
            var reserveFactor = 1.7m;
            var shares = 10000;
            var sharesGranted = 72;
            var expectedEndingBalance = shares - (int)Math.Ceiling(sharesGranted * reserveFactor);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.ReserveShares = new List<ReserveShares>();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var performanceCycleParameter = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            performanceCycleParameter.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(performanceCycleParameter);

            var planDetailsGeneral = new PlanDetailsGeneral(Driver, plan.Id.ToString(), SecuredPage);
            planDetailsGeneral.Load();
            planDetailsGeneral.AddReserveShares(asOfDate, shares);
            planDetailsGeneral.AddParameter(awardType, asOfDate, reserveFactor, RoundingRule.Up);
            PlanDetailsActions.Save();

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, performanceCycleParameter.Id);
            if (award is StockOption) ((StockOption)award).SharesGranted = sharesGranted;
            if (award is RestrictedAward) ((RestrictedAward)award).SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var reportLauncherPage = ReportsManager.Load(ReportsEnum.PlanShareReserveHistory);
            reportLauncherPage.SelectReportType(ReportResponseFormat.Csv);
            reportLauncherPage.SelectPeriod("Exact Dates");
            reportLauncherPage.SelectPlan(plan.PlanName);

            var fileName = new ReportLaunchActions(Driver).RunStandardExpectingDownload();
            var reportData = DiabloHelper.CsvToDataTable(fileName);
            var endingBalance = int.Parse((string)reportData.Select($"PARAMVALUE = 'Ending Balance:'").Single()["PARAMVALUE3"]);
            Assert.That(endingBalance, Is.EqualTo(expectedEndingBalance));
        }
    }
}
