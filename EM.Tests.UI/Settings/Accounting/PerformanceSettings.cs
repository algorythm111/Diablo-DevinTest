using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Reports.Enums;
using EM.Entities.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.IE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace EM.Tests.UI.Settings.Accounting
{
    public class PerformanceSettings : BaseDiabloTest
    {
        [Test]
        [Priority(1)]
        public void AwardTypesForExpensePerformanceFactor_TC31107()
        {
            PerformanceSettings.Load().ExpandAll();
            List<string> evfAwardTypeOptions = PerformanceSettings.EvfAwardTypeOptions;
            Assert.Contains("PNQ", evfAwardTypeOptions);
            Assert.Contains("PSS", evfAwardTypeOptions);
            Assert.Contains("PSU", evfAwardTypeOptions);
            Assert.Contains("CPSU", evfAwardTypeOptions);
            Assert.That(evfAwardTypeOptions, Does.Not.Contains("NQSO"));
        }

        [IgnoreDriver(typeof(FirefoxDriver))]
        [IgnoreDriver(typeof(EdgeDriver))]
        [IgnoreDriver(typeof(InternetExplorerDriver))]
        [Test]
        [Priority(4)]
        public void AddingAndChangingEPSPerformanceFactor_TC18121()
        {
            StockIncentivePlan plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            int planId = FixtureTemporaryEntities.CreatePlan(plan);

            PSUM award = AwardFactory.CreatePSUM(TestData.EquityHolderId.Aveers, planId);
            award.AwardNumber = StaticRandom.GetString();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            string grantDate = DiabloHelper.Date(award.GrantDate);
            string asOfDate = DiabloHelper.Today();
            string performanceFactor1 = "125";
            string performanceFactor2 = "175";

            PerformanceSettings.Reload().ExpandAll();
            PerformanceSettings.EnterEpfAwardType("PSU");
            PerformanceSettings.EnterEpfGrantDate(grantDate);
            PerformanceSettings.EnterEpfAsOfDate(asOfDate);
            PerformanceSettings.EnterEpfAwardNumber("");
            PerformanceSettings.EnterEpfPerformanceFactor(performanceFactor1);
            PerformanceSettings.EnterEpfPlan(plan.PlanName);
            PerformanceSettings.EnterEpfGrantPackageCode("");
            PerformanceSettings.AddNewEpsPerformaceFactor();

            var reportRow = LoadCommonEquivalentsDetailReportRowForAward(award.AwardNumber);
            Assert.AreEqual(performanceFactor1, reportRow.Field<string>("EPF"));

            PerformanceSettings.Load().ExpandAll();
            PerformanceSettings.EpfGrid.FilterReset();
            PerformanceSettings.EpfGrid.FilterBy("Plan", plan.PlanName);
            Assert.AreEqual(1, PerformanceSettings.EpfGrid.Count);
            int columnIndex = PerformanceSettings.EpfGrid.ColumnIndex("EPS Performance Factor");
            PerformanceSettings.EpfGrid.Set(columnIndex, 0, performanceFactor2);

            reportRow = LoadCommonEquivalentsDetailReportRowForAward(award.AwardNumber);
            Assert.AreEqual(performanceFactor2, reportRow.Field<string>("EPF"));

            PerformanceSettings.Load().ExpandAll();
            PerformanceSettings.EpfGrid.SelectAllWhere("Plan", plan.PlanName);
            PerformanceSettings.DeleteSelectedPerformaceFactorAndConfirm();
        }

        [IgnoreDriver(typeof(FirefoxDriver))]
        [IgnoreDriver(typeof(EdgeDriver))]
        [IgnoreDriver(typeof(InternetExplorerDriver))]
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
            PerformanceSettings.AddNewEpsPerformaceFactor();

            PerformanceSettings.EpfGrid.FilterReset();
            PerformanceSettings.EpfGrid.FilterBy("Award Number", award.AwardNumber);
            var gridData = PerformanceSettings.EpfGrid.GetData();
            Assert.AreEqual(1, gridData.Rows.Count);
            DataRow row = gridData.Rows[0];
            Assert.AreEqual("PSU", row.Field<string>("Award Type"));
            Assert.AreEqual(grantDate, row.Field<string>("Grant Date"));
            Assert.AreEqual(asOfDate, row.Field<string>("As Of Date"));
            Assert.AreEqual(award.AwardNumber, row.Field<string>("Award Number"));
            Assert.AreEqual(performanceFactor, row.Field<string>("EPS Performance Factor"));
            Assert.AreEqual(TestData.PlanName.OptionPlan, row.Field<string>("Plan"));

            var reportRow = LoadCommonEquivalentsDetailReportRowForAward(award.AwardNumber);
            Assert.AreEqual(performanceFactor, reportRow.Field<string>("EPF"));

            PerformanceSettings.Load().ExpandAll();
            PerformanceSettings.EpfGrid.SelectAllWhere("Award Number", award.AwardNumber);
            PerformanceSettings.DeleteSelectedPerformaceFactorAndConfirm();
        }

        [TestCase(18137, "PNQ")]
        [TestCase(18138, "PSU")]
        [TestCase(18139, "PSS")]
        [TestCase(18140, "CPSU")]
        [Priority(4)]
        public void AddAndDeleteEPSPerformanceFactorForAwardType_TC18137_TC18141(int tc, string awardType)
        {
            string grantDate = "08/01/2016";
            string asOfDate = "08/01/2016";
            string performanceFactor = "25";
            string grantPackageCode = StaticRandom.GetString();

            FixtureTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, "TC18137_TC18141");

            PerformanceSettings.Reload().ExpandAll();
            PerformanceSettings.EnterEpfAwardType(awardType);
            PerformanceSettings.EnterEpfGrantDate(grantDate);
            PerformanceSettings.EnterEpfAsOfDate(asOfDate);
            PerformanceSettings.EnterEpfAwardNumber("");
            PerformanceSettings.EnterEpfPerformanceFactor(performanceFactor);
            PerformanceSettings.EnterEpfPlan(TestData.PlanName.OptionPlan);
            PerformanceSettings.EnterEpfGrantPackageCode(grantPackageCode);
            PerformanceSettings.AddNewEpsPerformaceFactor();

            PerformanceSettings.EpfGrid.FilterReset();
            PerformanceSettings.EpfGrid.FilterBy("Grant Package Code", grantPackageCode);
            var gridData = PerformanceSettings.EpfGrid.GetData();
            Assert.AreEqual(1, gridData.Rows.Count);
            DataRow row = gridData.Rows[0];
            Assert.AreEqual(awardType, row.Field<string>("Award Type"));
            Assert.AreEqual(grantDate, row.Field<string>("Grant Date"));
            Assert.AreEqual(asOfDate, row.Field<string>("As Of Date"));
            Assert.AreEqual("", row.Field<string>("Award Number"));
            Assert.AreEqual(performanceFactor, row.Field<string>("EPS Performance Factor"));
            Assert.AreEqual(TestData.PlanName.OptionPlan, row.Field<string>("Plan"));

            PerformanceSettings.EpfGrid.SelectAllWhere("Grant Package Code", grantPackageCode);
            PerformanceSettings.DeleteSelectedPerformaceFactorAndConfirm();
        }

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
            string performanceFactor1 = "125";
            string performanceFactor2 = "135";
            string performanceFactor3 = "130";
            DateTime date = DateTime.Today;

            PNQ award1 = AwardFactory.CreatePNQ(TestData.EquityHolderId.Aveers, planId);
            award1.AwardNumber = awardNumber1;
            award1 = FixtureTemporaryEntities.CreateAndGetAward(award1);

            PSSM award2 = AwardFactory.CreatePSSM(TestData.EquityHolderId.Aveers, planId);
            award2.AwardNumber = awardNumber2;
            award2 = FixtureTemporaryEntities.CreateAndGetAward(award2);

            PSUM award3 = AwardFactory.CreatePSUM(TestData.EquityHolderId.Aveers, planId);
            award3.AwardNumber = awardNumber3;
            award3 = FixtureTemporaryEntities.CreateAndGetAward(award3);

            PerformanceSettings.Reload().ExpandAll();

            PerformanceSettings.EnterEvfAwardType("PNQ");
            PerformanceSettings.EnterEvfGrantDate(DiabloHelper.Date(date));
            PerformanceSettings.EnterEvfAsOfDate(DiabloHelper.Date(date));
            PerformanceSettings.EnterEvfAwardNumber(awardNumber1);
            PerformanceSettings.EnterEvfExpensePerformanceFactor(performanceFactor1);
            PerformanceSettings.EnterEvfPlan(planName);
            PerformanceSettings.AddNewExpectedVestFactor();

            PerformanceSettings.EnterEvfAwardType("PSS");
            PerformanceSettings.EnterEvfGrantDate(DiabloHelper.Date(date));
            PerformanceSettings.EnterEvfAsOfDate(DiabloHelper.Date(date));
            PerformanceSettings.EnterEvfAwardNumber(awardNumber2);
            PerformanceSettings.EnterEvfExpensePerformanceFactor(performanceFactor2);
            PerformanceSettings.EnterEvfPlan(planName);
            PerformanceSettings.AddNewExpectedVestFactor();

            PerformanceSettings.EnterEvfAwardType("PSU");
            PerformanceSettings.EnterEvfGrantDate(DiabloHelper.Date(date));
            PerformanceSettings.EnterEvfAsOfDate(DiabloHelper.Date(date));
            PerformanceSettings.EnterEvfAwardNumber(awardNumber3);
            PerformanceSettings.EnterEvfExpensePerformanceFactor(performanceFactor3);
            PerformanceSettings.EnterEvfPlan(planName);
            PerformanceSettings.AddNewExpectedVestFactor();

            PerformanceSettings.EvfGrid.FilterReset();
            PerformanceSettings.EvfGrid.SelectAllWhere(AwardNumberColumn, awardNumberPrefix);
            var csv = PerformanceSettings.ExportSelectedExpectedVestFactors();
            PerformanceSettings.DeleteSelectedExpectedVestFactor();
            Assert.AreEqual(3, csv.Rows.Count);

            var row = csv.Select($"[{AwardNumberColumn}] = '{awardNumber1}'").Single();
            Assert.AreEqual("PNQ", row.Field<string>(AwardTypeColumn));
            Assert.AreEqual(date, DiabloHelper.ParseDate(row.Field<string>(GrantDateColumn)));
            Assert.AreEqual(date, DiabloHelper.ParseDate(row.Field<string>(AsOfDateColumn)));
            Assert.AreEqual(performanceFactor1, row.Field<string>(ExpensePerformanceFactorColumn));
            Assert.AreEqual(planName, row.Field<string>(PlanColumn));

            row = csv.Select($"[{AwardNumberColumn}] = '{awardNumber2}'").Single();
            Assert.AreEqual("PSS", row.Field<string>(AwardTypeColumn));
            Assert.AreEqual(date, DiabloHelper.ParseDate(row.Field<string>(GrantDateColumn)));
            Assert.AreEqual(date, DiabloHelper.ParseDate(row.Field<string>(AsOfDateColumn)));
            Assert.AreEqual(performanceFactor2, row.Field<string>(ExpensePerformanceFactorColumn));
            Assert.AreEqual(planName, row.Field<string>(PlanColumn));

            row = csv.Select($"[{AwardNumberColumn}] = '{awardNumber3}'").Single();
            Assert.AreEqual("PSU", row.Field<string>(AwardTypeColumn));
            Assert.AreEqual(date, DiabloHelper.ParseDate(row.Field<string>(GrantDateColumn)));
            Assert.AreEqual(date, DiabloHelper.ParseDate(row.Field<string>(AsOfDateColumn)));
            Assert.AreEqual(performanceFactor3, row.Field<string>(ExpensePerformanceFactorColumn));
            Assert.AreEqual(planName, row.Field<string>(PlanColumn));
        }

        private DataRow LoadCommonEquivalentsDetailReportRowForAward(string awardNumber)
        {
            ReportsList.Load();
            var reportLaunchPage = ReportsList.Open("Common Equivalents Detail - Restricted Stock");
            reportLaunchPage.SelectPeriod("Exact Dates");
            reportLaunchPage.AddGrantNumberToFilter(awardNumber);
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            var reportFile = ReportLaunchActions.RunStandardExpectingDownload();
            var reportData = DiabloHelper.CsvToDataTable(reportFile);
            var reportRows = reportData.Select($"AWARDNUMBER = '{awardNumber}'");
            return reportRows.Single();
        }
    }
}
