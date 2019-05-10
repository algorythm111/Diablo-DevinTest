using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Reports.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.Settings.Plans;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Plans
{
    /// <summary>
    /// Testes related to Reserve Share Parameters of Plan settings
    /// </summary>
    public class ReserveShareParameters : BaseDiabloTest
    {
        const string price = "10";
        static DateTime grantDateBeforeAsOf = new DateTime(2015, 1, 10);
        static DateTime grantDateAfterAsOf = new DateTime(2017, 1, 10);

        EM.BusinessLogic.Securities.Security Security;
        StockIncentivePlan Plan;
        PerformanceCycleParameter PerformanceCycleParameter;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            Security = SecurityFactory.CreateSecurity(CompanyId);
            Security.Id = FixtureTemporaryEntities.CreateSecurity(Security);

            Plan = PlanFactory.CreateStockIncentivePlan(CompanyId, Security.Id);
            var reserve = new ReserveShares { Shares = 1000, AsOfDate = new DateTime(2016, 1, 11), Comment = "ReserveShareParameters" };
            Plan.ReserveShares = new List<ReserveShares> { reserve };
            Plan.Id = FixtureTemporaryEntities.CreatePlan(Plan);

            PerformanceCycleParameter = PerformanceCycleFactory.PerformanceCycle(Plan.Id, Plan.PlanName);
            PerformanceCycleParameter.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(PerformanceCycleParameter);
        }

        /// <summary>
        /// Reserve Share Parameters ISO - As of Date
        /// </summary>
        [Test]
        [Priority(1)]
        public void IsoAsOfDate_TC19637()
        {
            TestMethod("ISO", grantDateBeforeAsOf, "100");
        }


        /// <summary>
        /// Reserve Share Parameters NQSO - As of Date
        /// </summary>
        [Test]
        [Priority(2)]
        public void NqsoAsOfDate_TC19638()
        {
            TestMethod("NQSO", grantDateBeforeAsOf, "100");
        }


        /// <summary>
        /// Reserve Share Parameters RSA - As of Date
        /// 
        /// Reserve Shares As of Date set to 11/01/2016	
        /// Create RSA grant date 10/01/2015	
        /// Save
        /// Error stating insufficient reserve Shares
        /// </summary>
        [Test]
        [Priority(2)]
        public void RsaAsOfDate_TC19639()
        {
            TestMethod("RSA", grantDateBeforeAsOf, "100");
        }

        /// <summary>
        /// Reserve Share Parameters RSU - As of Date
        /// </summary>
        [Test]
        [Priority(2)]
        public void RsuAsOfDate_TC19640()
        {
            TestMethod("RSU", grantDateBeforeAsOf, "100");
        }

        /// <summary>
        /// Reserve Share Parameters PSU - As of Date
        /// </summary>
        [Test]
        [Priority(2)]
        public void PsuAsOfDate_TC19641()
        {
            TestMethod("PSU", grantDateBeforeAsOf, "100");
        }

        /// <summary>
        /// Reserve Share Parameters PNQ - As of Date
        /// </summary>
        [Test]
        [Priority(2)]
        public void PnqAsOfDate_TC19642()
        {
            TestMethod("PNQ", grantDateBeforeAsOf, "100");
        }


        /// <summary>
        /// Reserve Share Parameters ISO - Reserve Factor
        /// </summary>
        [Test]
        [Priority(2)]
        public void IsoReserveFactor_19643()
        {
            TestMethod("ISO", grantDateAfterAsOf, "10000");
        }

        /// <summary>
        /// Reserve Share Parameters NQSO - Reserve Factor
        /// 
        /// Reserve shares set to 1000	
        /// Create NQ Granted shares 10000	
        /// save
        /// Error stating insufficient reserve Shares
        /// </summary>
        [Test]
        [Priority(1)]
        public void NqsoReserveFactor_19644()
        {
            TestMethod("NQSO", grantDateAfterAsOf, "10000");
        }

        /// <summary>
        /// Reserve Share Parameters RSA - Reserve Factor
        /// </summary>
        [Test]
        [Priority(1)]
        public void RsaReserveFactor_19645()
        {
            TestMethod("RSA", grantDateAfterAsOf, "10000");
        }
        /// <summary>
        /// Reserve Share Parameters RSU - Reserve Factor
        /// </summary>
        [Test]
        [Priority(1)]
        public void RsuReserveFactor_19646()
        {
            TestMethod("RSU", grantDateAfterAsOf, "10000");
        }


        /// <summary>
        /// Reserve Share Parameters PSU - Reserve Factor
        /// </summary>
        [Test]
        [Priority(2)]
        public void PsuReserveFactor_19647()
        {
            TestMethod("PSU", grantDateAfterAsOf, "10000");
        }

        /// <summary>
        /// Reserve Share Parameters PNQ - Reserve Factor
        /// </summary>
        [Test]
        [Priority(1)]
        public void PnqReserveFactor_19648()
        {
            TestMethod("PNQ", grantDateAfterAsOf, "10000");
        }

        private void TestMethod(string grantType, DateTime grantDate, string shares)
        {
            NewGrantParticipant.Load().SelectEmployeeHiredBefore(grantDate);
            var basic = NewGrantParticipant.Next();
            basic.SelectPlan(Plan.PlanName);
            basic.EnterGrantDate(DiabloHelper.Date(grantDate));

            switch (grantType)
            {
                case "ISO":
                    basic.SelectIsoGrantType().EnterSharesGranted(shares).EnterGrantPrice(price);
                    break;
                case "NQSO":
                    basic.SelectNqsoGrantType().EnterSharesGranted(shares).EnterGrantPrice(price);
                    break;
                case "RSA":
                    basic.SelectRsaGrantType().SetMarketPriceAtGrant(price).EnterSharesGranted(shares);
                    break;
                case "RSU":
                    basic.SelectRsuGrantType().SetMarketPriceAtGrant(price).EnterSharesGranted(shares);
                    break;
                case "PSU":
                    basic.SelectPsuGrantType().SetMarketPriceAtGrant(price).EnterSharesGranted(shares)
                        .SelectPerformanceTreatmentType(PerformanceTreatmentType.Performance)
                        .SelectPerformanceAwardType(PerformanceAwardType.Banking)
                        .SelectPerformanceCycle(PerformanceCycleParameter.CycleScheduleName);
                    break;
                case "PNQ":
                    basic.SelectPnqGrantType().EnterGrantPrice(price).EnterSharesGranted(shares)
                        .SelectPerformanceTreatmentType(PerformanceTreatmentType.Market)
                        .SelectPerformanceCycle(PerformanceCycleParameter.CycleScheduleName);
                    break;
            }

            basic.SelectVestingTemplate(TestData.VestingTemplateName.Cliff5Years);

            foreach (var item in basic.Next().Grantees)
            {
                Assert.That(item.ErrorMessage, Does.Contain("Insufficient reserve shares"));
            }
        }


        [Test]
        [Priority(2)]
        public void ListPageShowsCurrentDateSharesEvenWithFutureDateShares_TC26784()
        {
            var date = DateTime.Today.AddMonths(1);
            var rshares = 1000;
            var comment = "ListPageShowsCurrentDateSharesEvenWithFutureDateShares_TC26784";

            var grid = PlansList.Load().Grid;
            grid.FilterBy(PlansList.Column.PlanName, Plan.PlanName);
            var shares = grid.GetRow(0)[PlansList.Column.CurrentReserveShares];
            PlansList.OpenPlan(Plan.PlanName).AddReserveShares(date, rshares, comment);
            PlanDetailsActions.SaveAndExit();

            grid.FilterBy(PlansList.Column.PlanName, Plan.PlanName);
            var observedShares = grid.GetRow(0)[PlansList.Column.CurrentReserveShares];
            Assert.That(observedShares, Is.EqualTo(shares));
        }

        [IncludeBrowser(Browser.Chrome)]
        [Priority(3)]
        [TestCase(16135, true, 0)]
        [TestCase(16136, false, 0)]
        [TestCase(16137, true, 50)]
        [TestCase(16138, false, 50)]
        public void CancelledSharesReturningToReserve(int tc, bool returnCancelled, decimal multiplier)
        {
            var awardDate = DateTime.Today.AddMonths(-6);
            var planDate = new DateTime(1900, 1, 1);
            var initialReserveShares = 1000;
            var sharesGranted = 120;
            var expectedEndingBalance = initialReserveShares - (returnCancelled ? sharesGranted * multiplier / 100m : sharesGranted);

            // Create a temporary plan with a reserve share parameter
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.ReserveShares = new List<ReserveShares> { new ReserveShares {
                Shares = initialReserveShares,
                AsOfDate = planDate
            } };
            plan.ReserveSharesParameters = new List<ReserveSharesParameter> { new ReserveSharesParameter {
                ApplyMaximumPerformanceFactor = false,
                ReturnPerformanceCancellations = returnCancelled,
                AsOfDate = planDate,
                AwardType = AwardType.PSU,
                ReserveFactor = 1,
                RoundingRule = RoundingRule.Standard54
            } };
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a PSUM award
            var award = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award.MinimumPerformanceFactor = 0;
            award.MaximumPerformanceFactor = 200;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process Vest With Release
            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, multiplier);

            // Launch the report and download CSV
            var reportLauncherPage = ReportsManager.Load(ReportsEnum.PlanShareReserveHistory);
            reportLauncherPage.SelectReportType(ReportResponseFormat.Csv);
            reportLauncherPage.SelectPeriod("Exact Dates");
            reportLauncherPage.SelectPlan(plan.PlanName);
            var fileName = new ReportLaunchActions(Driver).RunStandardExpectingDownload();

            // Verify Ending Balance
            var reportData = DiabloHelper.CsvToDataTable(fileName);
            var endingBalance = int.Parse((string)reportData.Select($"PARAMVALUE = 'Ending Balance:'").Single()["PARAMVALUE3"]);
            Assert.That(endingBalance, Is.EqualTo(expectedEndingBalance), "Ending Balance");
        }

        [IncludeBrowser(Browser.Chrome)]
        [Priority(3)]
        [TestCase(16133, true)]
        [TestCase(16134, false)]
        public void ReserveSharesWithPerformanceFactor(int tc, bool applyMaxPerfFactor)
        {
            var awardDate = DateTime.Today.AddMonths(-6);
            var planDate = new DateTime(1900, 1, 1);
            var initialReserveShares = 1000;
            var sharesGranted = 120;
            var maxPerfFactor = 200m;
            var expectedEndingBalance = initialReserveShares - (applyMaxPerfFactor ? sharesGranted * maxPerfFactor / 100m : sharesGranted);

            // Create a temporary plan with a reserve share parameter
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.ReserveShares = new List<ReserveShares> { new ReserveShares {
                Shares = initialReserveShares,
                AsOfDate = planDate
            } };
            plan.ReserveSharesParameters = new List<ReserveSharesParameter> { new ReserveSharesParameter {
                ApplyMaximumPerformanceFactor = applyMaxPerfFactor,
                ReturnPerformanceCancellations = true,
                AsOfDate = planDate,
                AwardType = AwardType.PSU,
                ReserveFactor = 1,
                RoundingRule = RoundingRule.Standard54
            } };
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a PSUM award
            var award = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award.MinimumPerformanceFactor = 0;
            award.MaximumPerformanceFactor = maxPerfFactor;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Launch the report and download CSV
            ReportsList.Reload();
            var reportLauncherPage = ReportsManager.Load(ReportsEnum.PlanShareReserveHistory);
            reportLauncherPage.SelectReportType(ReportResponseFormat.Csv);
            reportLauncherPage.SelectPeriod("Exact Dates");
            reportLauncherPage.SelectPlan(plan.PlanName);
            var fileName = new ReportLaunchActions(Driver).RunStandardExpectingDownload();

            // Verify Ending Balance
            var reportData = DiabloHelper.CsvToDataTable(fileName);
            var endingBalance = int.Parse((string)reportData.Select($"PARAMVALUE = 'Ending Balance:'").Single()["PARAMVALUE3"]);
            Assert.That(endingBalance, Is.EqualTo(expectedEndingBalance), "Ending Balance");
        }
    }
}

