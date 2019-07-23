using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Securities;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;
using EM.BusinessLogic.Awards.Helpers;

namespace EM.Tests.UI.Settings.Plans
{
    public class ReserveShareParametersRounding : BaseDiabloTempCompanyTest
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

            var planDetailsGeneral = new PlanDetailsGeneral(Driver, plan.Id, SecuredPage);
            planDetailsGeneral.Load();
            planDetailsGeneral.AddReserveShares(asOfDate, shares);
            planDetailsGeneral.AddParameter(awardType, asOfDate, reserveFactor, RoundingRule.Up);
            PlanDetailsActions.Save();

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, performanceCycleParameter.Id);
            award.SetSharesGranted(sharesGranted);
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

        [TestCase(AwardType.ISO, 72, 1.7, RoundingRule.Up)]
        [TestCase(AwardType.NQSO, 37, 1.7, RoundingRule.Down)]
        [TestCase(AwardType.RSA, 51, 1.2, RoundingRule.Standard54)]
        [TestCase(AwardType.RSU, 72, 1.7, RoundingRule.Up)]
        [TestCase(AwardType.RSU, 37, 1.7, RoundingRule.Up)]
        [TestCase(AwardType.PSUM, 72, 1.7, RoundingRule.Down)]
        [TestCase(AwardType.PNQ, 51, 2.6, RoundingRule.Standard54)]
        public void ReserveShareParametersRoundingMethods(AwardType awardType, int sharesGranted, decimal reserveFactor, RoundingRule roundingRule)
        {
            var asOfDate = DateTime.Today.AddYears(-3);
            var shares = 10000;
            var expectedReserveImpact = -DiabloHelper.ApplyRounding(sharesGranted * reserveFactor, roundingRule);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.ReserveShares = new List<ReserveShares>();
            //plan.SharePrecision = 8;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var performanceCycleParameter = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            performanceCycleParameter.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(performanceCycleParameter);

            var planDetailsGeneral = new PlanDetailsGeneral(Driver, plan.Id, SecuredPage);
            planDetailsGeneral.Load();
            planDetailsGeneral.AddReserveShares(asOfDate, shares);
            planDetailsGeneral.AddParameter(awardType, asOfDate, reserveFactor, roundingRule);
            PlanDetailsActions.Save();

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, performanceCycleParameter.Id);
            award.SetSharesGranted(sharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var reportLauncherPage = ReportsManager.Load(ReportsEnum.PlanShareReserveHistory);
            reportLauncherPage.SelectReportType(ReportResponseFormat.Csv);
            reportLauncherPage.SelectPeriod("Exact Dates");
            reportLauncherPage.SelectPlan(plan.PlanName);

            var fileName = new ReportLaunchActions(Driver).RunStandardExpectingDownload();
            var reportData = DiabloHelper.CsvToDataTable(fileName);
            var endingBalance = int.Parse((string)reportData.Select($"PARAMVALUE = 'Ending Balance:'").Single()["PARAMVALUE3"]);
            var reserveImpact =
                int.Parse((string)reportData.Select($"PARAMVALUE = 'Granted Options/SARs'").Single()["PARAMVALUE3"]) +
                int.Parse((string)reportData.Select($"PARAMVALUE = 'Target Granted Performance Options'").Single()["PARAMVALUE3"]) +
                int.Parse((string)reportData.Select($"PARAMVALUE = 'Target Granted Performance Awards'").Single()["PARAMVALUE3"]) +
                int.Parse((string)reportData.Select($"PARAMVALUE = 'Granted Restricted Awards'").Single()["PARAMVALUE3"]);
            Assert.That(reserveImpact, Is.EqualTo(expectedReserveImpact));
            Assert.That(endingBalance, Is.EqualTo(shares + expectedReserveImpact));
        }

        [Test]
        public void ReserveShareParametersRoundingUpWithMultipleAwardTypes()
        {
            var asOfDate = DateTime.Today.AddYears(-3);
            var reserveShares = 10000;
            var reserveFactor = 1.7m;
            var roundingRule = RoundingRule.Up;
            var sharesGranted1 = 59;
            var sharesGranted2 = 59;
            var expectedReserveImpact1 = -DiabloHelper.ApplyRounding(sharesGranted1 * reserveFactor, roundingRule);
            var expectedReserveImpact2 = -DiabloHelper.ApplyRounding(sharesGranted2 * reserveFactor, roundingRule);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.ReserveShares = new List<ReserveShares>();
            //plan.SharePrecision = 8;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var planDetailsGeneral = new PlanDetailsGeneral(Driver, plan.Id, SecuredPage);
            planDetailsGeneral.Load();
            planDetailsGeneral.AddReserveShares(asOfDate, reserveShares);
            planDetailsGeneral.AddParameter(AwardType.RSU, asOfDate, reserveFactor, roundingRule);
            planDetailsGeneral.AddParameter(AwardType.ISO, asOfDate, reserveFactor, roundingRule);
            PlanDetailsActions.Save();

            var award1 = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth);
            award1.SetSharesGranted(sharesGranted1);
            award1 = TestTemporaryEntities.CreateAndGetAward(award1, true);

            var award2 = AwardFactory.CreateISO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth);
            award2.SetSharesGranted(sharesGranted2);
            award2 = TestTemporaryEntities.CreateAndGetAward(award2, true);

            var reportLauncherPage = ReportsManager.Load(ReportsEnum.PlanShareReserveHistory);
            reportLauncherPage.SelectReportType(ReportResponseFormat.Csv);
            reportLauncherPage.SelectPeriod("Exact Dates");
            reportLauncherPage.SelectPlan(plan.PlanName);

            var fileName = new ReportLaunchActions(Driver).RunStandardExpectingDownload();
            var reportData = DiabloHelper.CsvToDataTable(fileName);
            var endingBalance = int.Parse((string)reportData.Select($"PARAMVALUE = 'Ending Balance:'").Single()["PARAMVALUE3"]);
            var reserveImpact1 = int.Parse((string)reportData.Select($"PARAMVALUE = 'Granted Restricted Awards'").Single()["PARAMVALUE3"]);
            var reserveImpact2 = int.Parse((string)reportData.Select($"PARAMVALUE = 'Granted Options/SARs'").Single()["PARAMVALUE3"]);
            Assert.That(reserveImpact1, Is.EqualTo(expectedReserveImpact1));
            Assert.That(reserveImpact2, Is.EqualTo(expectedReserveImpact2));
            Assert.That(endingBalance, Is.EqualTo(reserveShares + expectedReserveImpact1 + expectedReserveImpact2));
        }
    }
}
