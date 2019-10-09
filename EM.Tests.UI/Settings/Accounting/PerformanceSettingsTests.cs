using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Reports.Enums;
using EM.Entities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Accounting
{
    public class PerformanceSettingsTests : BaseDiabloTest
    {
        [Test]
        [Priority(1)]
        public void AwardTypesForExpensePerformanceFactor_TC31107()
        {
            PerformanceSettings.Load().ExpandAll();
            List<string> evfAwardTypeOptions = PerformanceSettings.EvfAwardTypeOptions;
            Assert.That(evfAwardTypeOptions, Does.Contain("PNQ"));
            Assert.That(evfAwardTypeOptions, Does.Contain("PSS"));
            Assert.That(evfAwardTypeOptions, Does.Contain("PSU"));
            Assert.That(evfAwardTypeOptions, Does.Contain("CPSU"));
            Assert.That(evfAwardTypeOptions, Does.Not.Contains("NQSO"));
        }

        [IncludeBrowser(Browser.Chrome)]
        [Test]
        [Priority(4)]
        public void AddingAndChangingEPSPerformanceFactor_TC18121()
        {
            StockIncentivePlan plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            int planId = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            PSUM award = AwardFactory.CreatePSUM(equityHolder.Id, planId);
            award.AwardNumber = StaticRandom.GetString();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDate = award.GrantDate;
            var asOfDate = DateTime.Today;
            string performanceFactor1 = "125";
            string performanceFactor2 = "175";

            PerformanceSettings.Reload().ExpandAll();
            PerformanceSettings.EnterEpfAwardType(AwardType.PSU);
            PerformanceSettings.EnterEpfGrantDate(grantDate);
            PerformanceSettings.EnterEpfAsOfDate(asOfDate);
            PerformanceSettings.EnterEpfAwardNumber("");
            PerformanceSettings.EnterEpfPerformanceFactor(performanceFactor1);
            PerformanceSettings.EnterEpfPlan(plan.PlanName);
            PerformanceSettings.EnterEpfGrantPackageCode("");
            PerformanceSettings.AddNewEpsPerformanceFactor();

            TestTemporaryEntities.QueueDisposal(c => c.DeleteExpectedPerformanceFactor(AwardType.PSU, grantDate, asOfDate, null, null, planId));

            var reportRow = LoadCommonEquivalentsDetailReportRowForAward(award.AwardNumber);
            Assert.That(reportRow.StringField("EPF"), Is.EqualTo(performanceFactor1));

            PerformanceSettings.Load().ExpandAll();
            PerformanceSettings.EpfGrid.FilterReset();
            PerformanceSettings.EpfGrid.FilterBy("Plan", plan.PlanName);
            Assert.That(PerformanceSettings.EpfGrid.Count, Is.EqualTo(1));
            int columnIndex = PerformanceSettings.EpfGrid.ColumnIndex("EPS Performance Factor");
            PerformanceSettings.EpfGrid.Set(columnIndex, 0, performanceFactor2);
            new Alert(Driver).ExpectingSuccess().Load();

            reportRow = LoadCommonEquivalentsDetailReportRowForAward(award.AwardNumber);
            Assert.That(reportRow.StringField("EPF"), Is.EqualTo(performanceFactor2));
        }

        [IncludeBrowser(Browser.Chrome)]
        [Test]
        [Priority(1)]
        public void AddEPSPerformanceFactorForSingleGrant_TC30843()
        {
            PSUM award = AwardFactory.CreatePSUM(TestData.EquityHolderId.Aveers, TestData.PlanId.OptionPlan);
            award.AwardNumber = StaticRandom.GetString();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            string grantDate = DiabloHelper.Date(award.GrantDate);
            string asOfDate = DiabloHelper.Today();
            string performanceFactor = "150";

            PerformanceSettings.Load().ExpandAll();
            PerformanceSettings.EnterEpfAwardType("PSU");
            PerformanceSettings.EnterEpfGrantDate(grantDate);
            PerformanceSettings.EnterEpfAsOfDate(asOfDate);
            PerformanceSettings.EnterEpfAwardNumber(award.AwardNumber);
            PerformanceSettings.EnterEpfPerformanceFactor(performanceFactor);
            PerformanceSettings.EnterEpfPlan(TestData.PlanName.OptionPlan);
            PerformanceSettings.EnterEpfGrantPackageCode("");
            PerformanceSettings.AddNewEpsPerformanceFactor();

            PerformanceSettings.EpfGrid.FilterReset();
            PerformanceSettings.EpfGrid.FilterBy("Award Number", award.AwardNumber);
            var gridData = PerformanceSettings.EpfGrid.GetData();
            Assert.That(gridData.Rows.Count, Is.EqualTo(1));
            DataRow row = gridData.Rows[0];
            Assert.That(row.Field<string>("Award Type"), Is.EqualTo("PSU"));
            Assert.That(row.Field<string>("Grant Date"), Is.EqualTo(grantDate));
            Assert.That(row.Field<string>("As Of Date"), Is.EqualTo(asOfDate));
            Assert.That(row.Field<string>("Award Number"), Is.EqualTo(award.AwardNumber));
            Assert.That(row.Field<string>("EPS Performance Factor"), Is.EqualTo(performanceFactor));
            Assert.That(row.Field<string>("Plan"), Is.EqualTo(TestData.PlanName.OptionPlan));

            var reportRow = LoadCommonEquivalentsDetailReportRowForAward(award.AwardNumber);
            Assert.That(reportRow.Field<string>("EPF"), Is.EqualTo(performanceFactor));

            PerformanceSettings.Load().ExpandAll();
            PerformanceSettings.EpfGrid.SelectAllWhere("Award Number", award.AwardNumber);
            PerformanceSettings.DeleteSelectedPerformanceFactorAndConfirm();
        }

        [TestCase(18137, AwardType.PNQ)]
        [TestCase(18138, AwardType.PSU)]
        [TestCase(18139, AwardType.PSS)]
        [TestCase(18140, AwardType.CPSU)]
        [Priority(4)]
        public void AddEPSPerformanceFactorForAwardType(int tc, AwardType awardType)
        {
            var grantDate = new DateTime(2016, 8, 1);
            var asOfDate = new DateTime(2016, 8, 1);
            decimal performanceFactor = 25;
            string grantPackageCode = GetNextName();
            const string planName = TestData.PlanName.OptionPlan;
            const int planId = TestData.PlanId.OptionPlan;

            TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, "TC18137_TC18141");

            PerformanceSettings.Reload().ExpandAll();
            PerformanceSettings.EnterEpfAwardType(awardType);
            PerformanceSettings.EnterEpfGrantDate(grantDate);
            PerformanceSettings.EnterEpfAsOfDate(asOfDate);
            PerformanceSettings.EnterEpfAwardNumber("");
            PerformanceSettings.EnterEpfPerformanceFactor(performanceFactor);
            PerformanceSettings.EnterEpfPlan(planName);
            PerformanceSettings.EnterEpfGrantPackageCode(grantPackageCode);
            PerformanceSettings.AddNewEpsPerformanceFactor();

            TestTemporaryEntities.QueueDisposal(c => c.DeleteExpectedPerformanceFactor(awardType, grantDate, asOfDate, grantPackageCode, performanceFactor, planId));

            PerformanceSettings.EpfGrid.FilterReset();
            PerformanceSettings.EpfGrid.FilterBy("Grant Package Code", grantPackageCode);
            var gridData = PerformanceSettings.EpfGrid.GetData();
            Assert.That(gridData.Rows.Count, Is.EqualTo(1));
            DataRow row = gridData.Rows[0];
            Assert.That(row.StringField("Award Type").GetValueFromDescription<AwardType>(), Is.EqualTo(awardType));
            Assert.That(row.DateField("Grant Date"), Is.EqualTo(grantDate));
            Assert.That(row.DateField("As Of Date"), Is.EqualTo(asOfDate));
            Assert.That(row.Field<string>("Award Number"), Is.EqualTo(""));
            Assert.That(row.DecimalField("EPS Performance Factor"), Is.EqualTo(performanceFactor));
            Assert.That(row.StringField("Plan"), Is.EqualTo(planName));
        }

        [TestCase(18141, AwardType.PNQ)]
        [TestCase(18141, AwardType.PSU)]
        [TestCase(18141, AwardType.PSS)]
        [TestCase(18141, AwardType.CPSU)]
        [Priority(4)]
        public void DeleteEPSPerformanceFactorForAwardType(int TC, AwardType awardType)
        {
            var grantDate = new DateTime(2016, 8, 1); // "08/01/2016";
            var asOfDate = new DateTime(2016, 8, 1); // "08/01/2016";
            decimal performanceFactor = 25;
            string grantPackageCode = GetNextName();
            const int planId = TestData.PlanId.OptionPlan;

            var grantPackageCodeId = TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, GetNextName());

            ApiClient.CreateExpectedPerformanceFactor(new ExpectedPerformanceFactor()
            {
                AsOfDate = asOfDate,
                AwardType = awardType,
                PerformanceFactor = performanceFactor,
                CompanyId = CompanyId,
                GrantDate = grantDate,
                Plan = planId,
                GrantPackageCodeId = grantPackageCodeId,
            });

            PerformanceSettings.Reload().ExpandAll();
            PerformanceSettings.EpfGrid.FilterReset("Grant Package Code", grantPackageCode);
            Assert.That(PerformanceSettings.EpfGrid.Count, Is.EqualTo(1));
            PerformanceSettings.EpfGrid.SelectAll();
            PerformanceSettings.DeleteSelectedPerformanceFactorAndConfirm();

            PerformanceSettings.Reload().ExpandAll();
            if (!PerformanceSettings.EpfGrid.IsFilterDisplayed("Grant Package Code"))
            {
                Assert.Pass();
            }
            PerformanceSettings.EpfGrid.FilterReset("Grant Package Code", grantPackageCode);
            Assert.That(PerformanceSettings.EpfGrid.Count, Is.Zero);
        }

        [ExcludeBrowser(Browser.Firefox)]
        [Test]
        [Priority(1)]
        public void ExportEVFToCSV_TC31842()
        {
            const string AwardTypeColumn = "Award Type";
            const string GrantDateColumn = "Grant Date";
            const string AsOfDateColumn = "As Of Date";
            const string AwardNumberColumn = "Award Number";
            const string ExpensePerformanceFactorColumn = "Expense Performance Factor";
            const string PlanColumn = "Plan";

            string planName = TestData.PlanName.OptionPlan;
            int planId = TestData.PlanId.OptionPlan;
            string awardNumberPrefix = StaticRandom.GetString();
            string awardNumber1 = awardNumberPrefix + StaticRandom.GetString();
            string awardNumber2 = awardNumberPrefix + StaticRandom.GetString();
            string awardNumber3 = awardNumberPrefix + StaticRandom.GetString();
            decimal performanceFactor1 = 125m;
            decimal performanceFactor2 = 135m;
            decimal performanceFactor3 = 130m;
            DateTime date = DateTime.Today;

            PNQ award1 = AwardFactory.CreatePNQ(TestData.EquityHolderId.Aveers, planId);
            award1.AwardNumber = awardNumber1;
            award1 = TestTemporaryEntities.CreateAndGetAward(award1);

            PSSM award2 = AwardFactory.CreatePSSM(TestData.EquityHolderId.Aveers, planId);
            award2.AwardNumber = awardNumber2;
            award2 = TestTemporaryEntities.CreateAndGetAward(award2);

            PSUM award3 = AwardFactory.CreatePSUM(TestData.EquityHolderId.Aveers, planId);
            award3.AwardNumber = awardNumber3;
            award3 = TestTemporaryEntities.CreateAndGetAward(award3);

            PerformanceSettings.Reload().ExpandAll();
            PerformanceSettings.AddNewExpectedVestFactor(award1.AwardType, date, date, performanceFactor1, award1.AwardNumber, planName);
            PerformanceSettings.AddNewExpectedVestFactor(award2.AwardType, date, date, performanceFactor2, award2.AwardNumber, planName);
            PerformanceSettings.AddNewExpectedVestFactor(award3.AwardType, date, date, performanceFactor3, award3.AwardNumber, planName);

            PerformanceSettings.EvfGrid.FilterReset(AwardNumberColumn, awardNumberPrefix);
            var selected = PerformanceSettings.EvfGrid.SelectAllWhere(AwardNumberColumn, awardNumberPrefix);
            Assert.That(selected, Is.EqualTo(3));
            var csv = PerformanceSettings.ExportSelectedExpectedVestFactors();
            PerformanceSettings.DeleteSelectedExpectedVestFactor();
            Assert.That(csv.Rows.Count, Is.EqualTo(3));

            var row = csv.Select($"[{AwardNumberColumn}] = '{awardNumber1}'").Single();
            Assert.That(row.Field<string>(AwardTypeColumn), Is.EqualTo("PNQ"));
            Assert.That(DiabloHelper.ParseDate(row.Field<string>(GrantDateColumn)), Is.EqualTo(date));
            Assert.That(DiabloHelper.ParseDate(row.Field<string>(AsOfDateColumn)), Is.EqualTo(date));
            Assert.That(row.DecimalField(ExpensePerformanceFactorColumn), Is.EqualTo(performanceFactor1));
            Assert.That(row.Field<string>(PlanColumn), Is.EqualTo(planName));

            row = csv.Select($"[{AwardNumberColumn}] = '{awardNumber2}'").Single();
            Assert.That(row.Field<string>(AwardTypeColumn), Is.EqualTo("PSS"));
            Assert.That(DiabloHelper.ParseDate(row.Field<string>(GrantDateColumn)), Is.EqualTo(date));
            Assert.That(DiabloHelper.ParseDate(row.Field<string>(AsOfDateColumn)), Is.EqualTo(date));
            Assert.That(row.DecimalField(ExpensePerformanceFactorColumn), Is.EqualTo(performanceFactor2));
            Assert.That(row.Field<string>(PlanColumn), Is.EqualTo(planName));

            row = csv.Select($"[{AwardNumberColumn}] = '{awardNumber3}'").Single();
            Assert.That(row.Field<string>(AwardTypeColumn), Is.EqualTo("PSU"));
            Assert.That(DiabloHelper.ParseDate(row.Field<string>(GrantDateColumn)), Is.EqualTo(date));
            Assert.That(DiabloHelper.ParseDate(row.Field<string>(AsOfDateColumn)), Is.EqualTo(date));
            Assert.That(row.DecimalField(ExpensePerformanceFactorColumn), Is.EqualTo(performanceFactor3));
            Assert.That(row.Field<string>(PlanColumn), Is.EqualTo(planName));
        }

        private DataRow LoadCommonEquivalentsDetailReportRowForAward(string awardNumber)
        {
            var reportLaunchPage = ReportsManager.Load(ReportsEnum.CommonEquivalentsDetailRSandPerfRS);
            reportLaunchPage.SelectPeriod("Exact Dates");
            reportLaunchPage.AddGrantNumberToFilter(awardNumber);
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            var reportFile = ReportLaunchActions.RunStandardExpectingDownload();
            var reportData = DiabloHelper.CsvToDataTable(reportFile);
            var reportRows = reportData.Select($"AWARDNUMBER = '{awardNumber}'");
            return reportRows.Single();
        }

        [Test]
        [Priority(2)]
        public void ExpensePerformanceFactorUnableCreateDuplicate_TC33318()
        {
            var evfAwardType = AwardType.PNQ;
            var evfGrantDate = DateTime.Today.AddDays(-StaticRandom.GetInt(0, 10000));
            var evfAsOfDate = DateTime.Today.AddDays(-StaticRandom.GetInt(0, 10000));
            var evfExpensePerformanceFactor = StaticRandom.GetInt(1, 99);

            PerformanceSettings.Reload().ExpandAll();
            PerformanceSettings.EnterEvfAwardType(evfAwardType);
            PerformanceSettings.EnterEvfGrantDate(evfGrantDate);
            PerformanceSettings.EnterEvfAsOfDate(evfAsOfDate);
            PerformanceSettings.EnterEvfExpensePerformanceFactor(evfExpensePerformanceFactor);
            PerformanceSettings.AddNewExpectedVestFactor();
            TestTemporaryEntities.QueueDisposal(c =>
            {
                var evf = c.GetEvfPerformanceFactors().Single(x => x.ExpectedVestFactor == evfExpensePerformanceFactor && x.AwardType == evfAwardType);
                c.DeleteEvfPerformanceFactor(evf.Id);
            });

            PerformanceSettings.Reload().ExpandAll();
            PerformanceSettings.EnterEvfAwardType(evfAwardType);
            PerformanceSettings.EnterEvfGrantDate(evfGrantDate);
            PerformanceSettings.EnterEvfAsOfDate(evfAsOfDate);
            PerformanceSettings.EnterEvfExpensePerformanceFactor(evfExpensePerformanceFactor);
            var alert = PerformanceSettings.AddNewExpectedVestFactorExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Duplicate EVF found."));
        }

        [Test]
        public void EPSPerformanceFactorInCommonEquivalentsDetailReport()
        {
            var plan1 = PlanFactory.CreateStockIncentivePlan(CompanyId, FixtureEntityBin.Security.Id, GetNextName());
            plan1.Id = TestTemporaryEntities.CreatePlan(plan1);

            var plan2 = PlanFactory.CreateStockIncentivePlan(CompanyId, FixtureEntityBin.Security.Id, GetNextName());
            plan2.Id = TestTemporaryEntities.CreatePlan(plan2);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award1 = AwardFactory.CreatePSUM(equityHolder.Id, plan1.Id, FixtureEntityBin.VestingTemplateOneMonth.Id);
            award1.AwardNumber = GetNextName();
            award1 = TestTemporaryEntities.CreateAndGetAward(award1, true);

            var award2 = AwardFactory.CreatePSUM(equityHolder.Id, plan2.Id, FixtureEntityBin.VestingTemplateOneMonth.Id);
            award2.AwardNumber = GetNextName();
            award2 = TestTemporaryEntities.CreateAndGetAward(award2, true);

            var grantDate = award1.GrantDate;
            var asOfDate = DateTime.Today;
            string performanceFactor1 = "222";
            string performanceFactor2 = "333";

            PerformanceSettings.Reload().ExpandAll();
            PerformanceSettings.EnterEpfAwardType(AwardType.PSU);
            PerformanceSettings.EnterEpfGrantDate(grantDate);
            PerformanceSettings.EnterEpfAsOfDate(asOfDate);
            PerformanceSettings.EnterEpfAwardNumber("");
            PerformanceSettings.EnterEpfPerformanceFactor(performanceFactor1);
            PerformanceSettings.EnterEpfPlan(plan1.PlanName);
            PerformanceSettings.EnterEpfGrantPackageCode("");
            PerformanceSettings.AddNewEpsPerformanceFactor();

            PerformanceSettings.EnterEpfAwardType(AwardType.PSU);
            PerformanceSettings.EnterEpfGrantDate(grantDate);
            PerformanceSettings.EnterEpfAsOfDate(asOfDate);
            PerformanceSettings.EnterEpfAwardNumber("");
            PerformanceSettings.EnterEpfPerformanceFactor(performanceFactor2);
            PerformanceSettings.EnterEpfPlan(plan2.PlanName);
            PerformanceSettings.EnterEpfGrantPackageCode("");
            PerformanceSettings.AddNewEpsPerformanceFactor();

            TestTemporaryEntities.QueueDisposal(c => c.DeleteExpectedPerformanceFactorsForPlan(plan1.Id));
            TestTemporaryEntities.QueueDisposal(c => c.DeleteExpectedPerformanceFactorsForPlan(plan2.Id));

            var reportLaunchPage = ReportsManager.Load(ReportsEnum.CommonEquivalentsDetailRSandPerfRS);
            reportLaunchPage.SelectPeriod("Exact Dates");
            reportLaunchPage.AddParticipantToFilter(equityHolder.LastName);
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            var reportFile = ReportLaunchActions.RunStandardExpectingDownload();
            var reportData = DiabloHelper.CsvToDataTable(reportFile);
            var reportRow1 = reportData.FindRow("AWARDNUMBER", award1.AwardNumber);
            var reportRow2 = reportData.FindRow("AWARDNUMBER", award2.AwardNumber);

            Assert.Multiple(() =>
            {
                Assert.That(reportRow1.StringField("EPF"), Is.EqualTo(performanceFactor1));
                Assert.That(reportRow2.StringField("EPF"), Is.EqualTo(performanceFactor2));
                Assert.That(reportRow1.StringField("STOCKOPTIONPLANNAME"), Is.EqualTo(plan1.PlanName));
                Assert.That(reportRow2.StringField("STOCKOPTIONPLANNAME"), Is.EqualTo(plan2.PlanName));
            });
        }
    }
}
