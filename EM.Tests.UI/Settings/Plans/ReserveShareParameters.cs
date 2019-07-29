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
using EM.BusinessLogic.Awards.Helpers;
using EM.Tests.Core.Extensions;
using EM.BusinessLogic.Securities;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Components;

namespace EM.Tests.UI.Settings.Plans
{
    /// <summary>
    /// Testes related to Reserve Share Parameters of Plan settings
    /// </summary>
    public class ReserveShareParameters : BaseDiabloTest
    {
        Security Security;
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

        [Priority(1)]
        [TestCase(19637, AwardType.ISO, -13, 100)]
        [TestCase(19638, AwardType.NQSO, -13, 100)]
        [TestCase(19639, AwardType.RSA, -13, 100)]
        [TestCase(19640, AwardType.RSU, -13, 100)]
        [TestCase(19641, AwardType.PSUM, -13, 100)]
        [TestCase(19641, AwardType.PSUB, -13, 100)]
        [TestCase(19642, AwardType.PNQ, -13, 100)]
        [TestCase(19643, AwardType.ISO, 11, 10000)]
        [TestCase(19644, AwardType.NQSO, 11, 10000)]
        [TestCase(19645, AwardType.RSA, 11, 10000)]
        [TestCase(19646, AwardType.RSU, 11, 10000)]
        [TestCase(19647, AwardType.PSUM, 11, 10000)]
        [TestCase(19647, AwardType.PSUB, 11, 10000)]
        [TestCase(19648, AwardType.PNQ, 11, 10000)]
        public void CreatingAwardWithInsufficientReserveShares(int tc, AwardType grantType, int monthsSinceReserveDate, decimal shares)
        {
            var grantDate = Plan.ReserveShares.Single().AsOfDate.AddMonths(monthsSinceReserveDate);
            var equityHolderCode = FixtureEntityBin.EquityHolder.EquityHolderCode;

            NewGrantParticipant.Load().Select(equityHolderCode);
            var basic = NewGrantParticipant.Next();
            basic.SelectPlan(Plan.PlanName);
            basic.EnterGrantDate(DiabloHelper.Date(grantDate));
            basic.SelectGrantType(grantType);
            basic.SelectVestingTemplate(TestData.VestingTemplateName.Cliff5Years);
            basic.EnterSharesGranted(shares);
            if (grantType.IsOptionGrant())
                basic.EnterGrantPrice(10);
            else
                basic.EnterMarketPrice(10);
            if (grantType.IsPerformance())
            {
                basic.SelectPerformanceTreatmentType(PerformanceTreatmentType.Market);
                if (grantType != AwardType.PNQ)
                    basic.SelectPerformanceAwardType(grantType.GetPerformanceAwardType());
                if (grantType.IsBankingModel())
                    basic.SelectPerformanceCycle(PerformanceCycleParameter.CycleScheduleName);
                else
                    basic.EnterMetricName("metric");
            }

            foreach (var item in basic.Next().Grantees)
            {
                Assert.That(item.ErrorMessage, Does.Contain("Insufficient reserve shares"));
            }
        }

        [Priority(2)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.CPSUM)]
        public void ValidatingAwardWithInsufficientReserveShares_TC44842(AwardType grantType)
        {
            const int reserveShares = 1000;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.ReserveShares = new List<ReserveShares> { new ReserveShares {
                Shares = reserveShares,
                AsOfDate = plan.EffectiveDate
            } };
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var reportFilters = ReportFilterGraphFactory.CreateReportFilterGraph(ReportsEnum.PlanShareReserveHistory.Code())
                .SetPlanFilter(plan.Id, plan.PlanName);
            var reportDataSet = ApiClient.RunStandardReportAsDataSet(reportFilters);
            Assert.That(reportDataSet.Tables.Count, Is.Zero);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            NewGrantParticipant.Reload().Select(equityHolder.EquityHolderCode);
            var basic = NewGrantParticipant.Next();
            basic.SelectPlan(plan.PlanName);
            basic.EnterGrantDate(DiabloHelper.Today());
            basic.SelectGrantType(grantType);
            basic.SelectVestingTemplate(TestData.VestingTemplateName.Cliff5Years);
            basic.EnterSharesGranted(reserveShares + 1);
            if (grantType.IsOptionGrant())
                basic.EnterGrantPrice(10);
            else
                basic.EnterMarketPrice(10);
            if (grantType.IsPerformance())
            {
                basic.SelectPerformanceTreatmentType(PerformanceTreatmentType.Market);
                basic.SelectPerformanceAwardType(grantType.GetPerformanceAwardType());
                basic.EnterMetricName("metric");
            }

            var confirmPage = basic.Next();
            Assert.That(confirmPage.Grantees.Single().ErrorMessage, Does.Contain("Insufficient reserve shares"));

            confirmPage.Grantees.Single().EnterSharesGranted(reserveShares);
            confirmPage.Validate();
            confirmPage.Create();

            GrantsList.Load();
            GrantsList.FilterByPlan(plan.PlanName);
            GrantsList.Grid.SelectRow(0);
            GrantsList.Actions.ActivateSelectedPendingAndConfirm();

            var reportTable = ApiClient.RunStandardReportAsDataTable(reportFilters);
            var reportRow = reportTable.FindRow("paramvalue", "<strong>Ending Balance:</strong>");
            var reserveBalance = reportRow.DecimalField("paramvalue3");
            Assert.That(reserveBalance, Is.EqualTo(0));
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
        public void PerformanceCancelledSharesShouldReturnToReserve(int tc, bool returnCancelled, decimal multiplier)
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
            var endingBalance = decimal.Parse((string)reportData.Select($"PARAMVALUE = 'Ending Balance:'").Single()["PARAMVALUE3"]);
            Assert.That(endingBalance, Is.EqualTo(expectedEndingBalance), "Ending Balance");
        }

        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        public void TerminationCancelledSharesShouldReturnToReserve(AwardType awardType)
        {
            int numSharesGranted1 = 350;
            int numSharesGranted2 = 125;
            int initialReserveShares = 500;
            DateTime awardDate = DateTime.Today.AddMonths(-6);
            DateTime terminationDate = DateTime.Today.AddDays(-3);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a temporary plan with default termination configuration (forfeit in 0 months for every grant type)
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.ReserveShares = new List<ReserveShares> { new ReserveShares {
                Shares = initialReserveShares,
                AsOfDate = awardDate.AddYears(-10)
            } };
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create an award
            var award1 = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, null, awardDate);
            award1.AwardNumber = GetNextName();
            award1.SetSharesGranted(numSharesGranted1);
            award1 = TestTemporaryEntities.CreateAndGetAward(award1, true);

            // Create another award for another participant
            var award2 = AwardFactory.CreateAward(awardType, FixtureEntityBin.EquityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, null, awardDate);
            award2.AwardNumber = GetNextName();
            award2.SetSharesGranted(numSharesGranted2);
            award2 = TestTemporaryEntities.CreateAndGetAward(award2, true);

            // Terminate the first participant
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantDetailsPage.Reload().Terminate(terminationDate, TermReason.Involuntary);

            // Launch the report and download CSV
            var reportLauncherPage = ReportsManager.Load(ReportsEnum.PlanShareReserveHistory);
            reportLauncherPage.SelectReportType(ReportResponseFormat.Csv);
            reportLauncherPage.SelectPeriod("Exact Dates");
            reportLauncherPage.SelectPlan(plan.PlanName);
            var fileName = new ReportLaunchActions(Driver).RunStandardExpectingDownload();

            // Verify Ending Balance
            var reportData = DiabloHelper.CsvToDataTable(fileName);
            var endingBalance = decimal.Parse((string)reportData.Select($"PARAMVALUE = 'Ending Balance:'").Single()["PARAMVALUE3"]);
            Assert.That(endingBalance, Is.EqualTo(initialReserveShares - numSharesGranted2), "Ending Balance");

            // Create another grant for the second participant (there is enough shares in the reserve now)
            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = FixtureEntityBin.EquityHolder.EquityHolderCode,
                SharesGranted = numSharesGranted1.ToString(),
                GrantDate = DiabloHelper.Date(awardDate),
                Plan = TestData.PlanName.AwardPlan
            };
            grant.Create(awardType);
        }

        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.SSAR)]
        public void ManuallyCancelledSharesShouldReturnToReserve(AwardType awardType)
        {
            int numSharesGranted = 350;
            int numSharesToCancel = 111;
            int initialReserveShares = 500;
            DateTime awardDate = DateTime.Today.AddMonths(-6);
            DateTime cancellationDate = DateTime.Today.AddDays(-3);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.ReserveShares = new List<ReserveShares> { new ReserveShares {
                Shares = initialReserveShares,
                AsOfDate = awardDate.AddYears(-10)
            } };
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(numSharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process a manual cancellation
            var cancellationsPage = new GrantDetailsCancellations(Driver, awardType, award.Id, SecuredPage).Load();
            var cancellationPage = cancellationsPage.NewCancellation();
            cancellationPage.EnterCancellationDate(cancellationDate);
            cancellationPage.Items[0].EnterCancel(numSharesToCancel);
            cancellationPage.CancellationActions.ProcessCancellations();

            // Launch the report and download CSV
            var reportLauncherPage = ReportsManager.Load(ReportsEnum.PlanShareReserveHistory);
            reportLauncherPage.SelectReportType(ReportResponseFormat.Csv);
            reportLauncherPage.SelectPeriod("Exact Dates");
            reportLauncherPage.SelectPlan(plan.PlanName);
            var fileName = new ReportLaunchActions(Driver).RunStandardExpectingDownload();

            // Verify Ending Balance
            var reportData = DiabloHelper.CsvToDataTable(fileName);
            var endingBalance = decimal.Parse((string)reportData.Select($"PARAMVALUE = 'Ending Balance:'").Single()["PARAMVALUE3"]);
            Assert.That(endingBalance, Is.EqualTo(initialReserveShares - numSharesGranted + numSharesToCancel), "Ending Balance");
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
            var endingBalance = decimal.Parse((string)reportData.Select($"PARAMVALUE = 'Ending Balance:'").Single()["PARAMVALUE3"]);
            Assert.That(endingBalance, Is.EqualTo(expectedEndingBalance), "Ending Balance");
        }
    }
}

