using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Components;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using EM.Utilities.Extensions;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class RsuRelease : BaseDiabloTest
    {
        EquityHolder equityHolder;
        StockIncentivePlan plan;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllTaxPaymentMethods();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);
        }

        [SetUp]
        public void SetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [TestCase(17953, ElectionMethod.HoldAll, TaxPaymentMethod.CashCheck, ShareElectionMethod.HoldAll)]
        [TestCase(17954, ElectionMethod.HoldAll, TaxPaymentMethod.FromAccount, ShareElectionMethod.HoldAll)]
        [TestCase(17955, ElectionMethod.HoldAll, TaxPaymentMethod.PayrollWithholding, ShareElectionMethod.HoldAll)]
        [TestCase(17956, ElectionMethod.HoldAll, TaxPaymentMethod.Loan, ShareElectionMethod.HoldAll)]
        [TestCase(17957, ElectionMethod.SellAll, TaxPaymentMethod.FromSaleProceeds, ShareElectionMethod.SellAll)]
        [TestCase(17958, ElectionMethod.SellToCover, TaxPaymentMethod.SellToCover, ShareElectionMethod.HoldRemaining)]
        [TestCase(17959, ElectionMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining)]
        [TestCase(17960, ElectionMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover, ShareElectionMethod.SellRemaining)]
        [Priority(2)]
        public void SelectingPaymentMethodForRsuRelease(int TC, ElectionMethod electionMethod, TaxPaymentMethod taxPaymentMethod, ShareElectionMethod shareElectionMethod)
        {
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Change tax payment method on the award profile page
            var awardProfilePage = new GrantDetailsProfile(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            var taxEventLine = awardProfilePage.GetTaxEvent(TransactionType.FullRSTax);
            taxEventLine.SelectElection(electionMethod);
            taxEventLine.SelectTaxPaymentMethod(taxPaymentMethod);
            taxEventLine.SelectShareElection(shareElectionMethod);
            GrantDetailsActions.Load().Save();

            // Complete a release event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Open transaction and verify that the tax payment method is correct
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            Assert.That(transactionPage.TaxPaymentMethodAsEnum, Is.EqualTo(taxPaymentMethod));
        }

        [Test]
        [Priority(2)]
        public void RsuReleaseAfterRetirementEligibility_TC17988()
        {
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Enter retirement eligibility date on the award profile page
            var awardProfilePage = new GrantDetailsProfile(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            awardProfilePage.EnterRetirementEligibilityDate(award.VestingStartDate.AddDays(15));
            awardProfilePage.SelectTerminationAction(TermReason.DueToRetirement, TerminationAction.ContinueVest);
            GrantDetailsActions.Load().Save();

            // Complete a Retirement Eligibility event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.RetirementEligibility);

            // Complete a release event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.RetirementEligibilityWithRelease);
        }

        [Test]
        [Priority(2)]
        public void RsuVestWithDeferral_TC20712()
        {
            DateTime awardDate = DateTime.Today.AddMonths(-6);
            DateTime deferralDate = DateTime.Today.AddMonths(-4);

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Enter deferral date on the award profile page
            var awardProfilePage = new GrantDetailsProfile(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            awardProfilePage.EnterReleaseDateAfterDeferral(deferralDate);
            GrantDetailsActions.Load().Save();

            // Complete a vesting event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithDeferral);

            // Complete a release event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.DeferredRelease);

            // Open the release transaction and verify the event date
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.RSTaxAtRelease);
            Assert.That(transactionPage.EventDateAsDateTime, Is.EqualTo(deferralDate));

            awardProfilePage.Reload();
            Assert.That(awardProfilePage.VestedDeferredAsDecimal, Is.EqualTo(award.SharesGranted));
            Assert.That(awardProfilePage.VestedBalanceAsDecimal, Is.EqualTo(award.SharesGranted));
            Assume.That(awardProfilePage.VestedReleasedAsDecimal, Is.EqualTo(award.SharesGranted),
                "Bug 43123: Incorrect number of vested and released shares in the award profile after deferred release");

            var transactionsPage = awardProfilePage.TabBar.OpenTransactions();
            var taxableEvents = transactionsPage.TaxableEventsGridRows;
            Assert.That(taxableEvents.Count, Is.EqualTo(2));
            Assert.That(taxableEvents.First().EventType, Is.EqualTo(TaxEventType.VestWithDeferral));
            Assert.That(taxableEvents.First().AwardSharesTaxed, Is.EqualTo(award.SharesGranted));
            Assert.That(taxableEvents.First().EventType, Is.EqualTo(TaxEventType.DeferredRelease));
            Assert.That(taxableEvents.First().AwardSharesTaxed, Is.EqualTo(award.SharesGranted));
            Assert.That(transactionsPage.SecurityTransactionsGrid.GetColumnOfDecimals(GrantDetailsTransactions.SecurityTransactionsGridColumn.SharesIssued), Is.EqualTo(new[] { award.SharesGranted }));
        }

        [Test]
        [Priority(2)]
        public void RsuVestWithDeferralColumns_TC37937()
        {
            DateTime awardDate = DateTime.Today.AddMonths(-6);
            DateTime deferralDate = DateTime.Today.AddMonths(-4);

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Enter deferral date on the award profile page
            var awardProfilePage = new GrantDetailsProfile(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            awardProfilePage.EnterReleaseDateAfterDeferral(deferralDate);
            GrantDetailsActions.Load().Save();

            // Check the values in the grid when processing a vesting event
            ProcessRsEventsPage.Load().ViewRecords(award.AwardNumber, RsEventTypes.VestWithDeferral);
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(2));
            Assert.Multiple(() =>
            {
                Assert.That(ProcessRsEventsPage.Grid.GetColumn(Column.ParticipantId), Is.EquivalentTo(new[] { equityHolder.EquityHolderCode, equityHolder.EquityHolderCode }));
                Assert.That(ProcessRsEventsPage.Grid.GetColumn(Column.GrantNumber), Is.EquivalentTo(new[] { award.AwardNumber, award.AwardNumber }));
                Assert.That(ProcessRsEventsPage.Grid.GetColumnOfEnums<AwardType>(Column.GrantType), Is.EquivalentTo(new[] { award.AwardType, award.AwardType }));
                Assert.That(ProcessRsEventsPage.Grid.GetColumnOfDates(Column.GrantDate), Is.EquivalentTo(new[] { award.GrantDate, award.GrantDate }));
                Assert.That(ProcessRsEventsPage.Grid.GetColumnOfDecimals(Column.SharesGranted), Is.EquivalentTo(new[] { award.SharesGranted, award.SharesGranted }));
                Assert.That(ProcessRsEventsPage.Grid.GetColumn(Column.EventType), Is.EquivalentTo(new[] { "Vesting", "Deferral" }));
                Assert.That(ProcessRsEventsPage.Grid.GetColumnOfDates(Column.EventDate), Is.EquivalentTo(new[] { award.VestingStopDate, award.VestingStopDate }));
                Assert.That(ProcessRsEventsPage.Grid.GetColumnOfDates(Column.VestingDate), Is.EquivalentTo(new[] { award.VestingStopDate, award.VestingStopDate }));
                Assert.That(ProcessRsEventsPage.Grid.GetColumnOfDecimals(Column.SharesForEvent), Is.EquivalentTo(new[] { award.SharesGranted, award.SharesGranted }));
            });
            ProcessRsEventsPage.ProcessAllRecords();

            // Check the values in the grid when processing a release event
            ProcessRsEventsPage.Load().ViewRecords(award.AwardNumber, RsEventTypes.DeferredRelease);
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(1));
            Assert.Multiple(() =>
            {
                Assert.That(ProcessRsEventsPage.Grid.GetColumn(Column.ParticipantId).Single(), Is.EqualTo(equityHolder.EquityHolderCode));
                Assert.That(ProcessRsEventsPage.Grid.GetColumn(Column.GrantNumber).Single(), Is.EqualTo(award.AwardNumber));
                Assert.That(ProcessRsEventsPage.Grid.GetColumnOfEnums<AwardType>(Column.GrantType).Single(), Is.EqualTo(award.AwardType));
                Assert.That(ProcessRsEventsPage.Grid.GetColumnOfDates(Column.GrantDate).Single(), Is.EqualTo(award.GrantDate));
                Assert.That(ProcessRsEventsPage.Grid.GetColumnOfDecimals(Column.SharesGranted).Single(), Is.EqualTo(award.SharesGranted));
                Assert.That(ProcessRsEventsPage.Grid.GetColumn(Column.EventType).Single(), Is.EqualTo("Releases"));
                Assert.That(ProcessRsEventsPage.Grid.GetColumnOfDates(Column.EventDate).Single(), Is.EqualTo(deferralDate));
                Assert.That(ProcessRsEventsPage.Grid.GetColumnOfDecimals(Column.SharesForEvent).Single(), Is.EqualTo(award.SharesGranted));
            });
        }

        [Test]
        [Priority(2)]
        public void RsuVestWithDeferralInFuture_TC20725()
        {
            DateTime awardDate = DateTime.Today.AddMonths(-6);
            DateTime deferralDate = DateTime.Today.AddMonths(2);

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Enter deferral date on the award profile page
            var awardProfilePage = new GrantDetailsProfile(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            awardProfilePage.EnterReleaseDateAfterDeferral(deferralDate);
            GrantDetailsActions.Load().Save();

            // Complete a vesting event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithDeferral);

            // Make sure a release event cannot be completed
            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.SelectEventType(RsEventTypes.DeferredRelease);
            ProcessRsEventsPage.EnterGrantNumber(award.AwardNumber);
            ProcessRsEventsPage.ViewRecordsOrNoRecords();
            Assert.That(ProcessRsEventsPage.NoRecordsDisplayed);
        }

        [Test]
        [Priority(2)]
        public void RsuDeferredReleaseWithSuspension_TC20713()
        {
            DateTime awardDate = DateTime.Today.AddMonths(-6);
            DateTime deferralDate = DateTime.Today.AddMonths(-4);

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open the award profile page, enter deferral date and turn suspension on
            var awardProfilePage = new GrantDetailsProfile(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            awardProfilePage.EnterReleaseDateAfterDeferral(deferralDate);
            awardProfilePage.SelectSuspendVestProcessing(AwardSuspensionType.Other);
            GrantDetailsActions.Load().Save();

            // Make sure a vesting event cannot be completed
            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.SelectEventType(RsEventTypes.VestWithDeferral);
            ProcessRsEventsPage.EnterGrantNumber(award.AwardNumber);
            ProcessRsEventsPage.SetVestDateRanges(DateTime.Today.AddYears(-5), DateTime.Today.AddYears(5));
            ProcessRsEventsPage.ViewRecordsOrNoRecords();
            Assert.That(ProcessRsEventsPage.NoRecordsDisplayed);

            // Turn suspension off on the award profile page
            awardProfilePage = new GrantDetailsProfile(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            awardProfilePage.SelectSuspendVestProcessing(AwardSuspensionType.None);
            GrantDetailsActions.Load().Save();

            // Complete a vesting event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithDeferral);

            // Complete a release event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.DeferredRelease);
        }

        [Test]
        [Priority(1)]
        public void RsuDeferredReleaseTermInPlan_TC19625()
        {
            DateTime awardDate = DateTime.Today.AddYears(-2).AddMonths(-6);
            DateTime deferralDate = awardDate.AddYears(2).AddMonths(-2);
            DateTime planReleaseDate = deferralDate.AddMonths(1);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.ReleaseTerm.ReleaseTermType = ReleaseTermType.OnDate;
            plan.ReleaseTerm.ReleaseDate = planReleaseDate;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open the award profile page and enter deferral date
            var awardProfilePage = new GrantDetailsProfile(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            awardProfilePage.EnterReleaseDateAfterDeferral(deferralDate);
            GrantDetailsActions.Load().Save();

            // Complete a vesting event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithDeferral);

            // Complete a release event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.DeferredRelease);

            // Check that two Deferred Release transactions are created
            EquityTransactionsList.Load().FilterByGrantNumberAndTransactionType(award.AwardNumber, TransactionType.RSTaxAtRelease);
            Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(2));
        }

        [Test]
        [Priority(1)]
        public void RsuDeferredReleaseOnTermination_TC19626()
        {
            DateTime awardDate = DateTime.Today.AddYears(-2).AddMonths(-6);
            DateTime deferralDate = DateTime.Today.AddMonths(-2);
            DateTime terminationDate = DateTime.Today.AddMonths(-4);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.ReleaseTerm.ReleaseTermType = ReleaseTermType.OnTermination;
            plan.SetTerminationConfiguration(AwardType.RSU, TerminationType.Involuntary, TerminationAction.Forfeit);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open the award profile page and enter deferral date
            var awardProfilePage = new GrantDetailsProfile(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            awardProfilePage.EnterReleaseDateAfterDeferral(deferralDate);
            GrantDetailsActions.Load().Save();

            // Terminate the participant
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantDetailsPage.Reload().Terminate(terminationDate, TermReason.Involuntary);

            // Complete a vesting event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithDeferral);

            // Complete a release event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.DeferredRelease);

            // Check that two Deferred Release transactions are created
            EquityTransactionsList.Load().FilterByGrantNumberAndTransactionType(award.AwardNumber, TransactionType.RSTaxAtRelease);
            Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(2));
        }

        [Test]
        public void DeleteDeferredReleaseInMultiTrancheRsu()
        {
            var sharesGranted = 400;

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, DateTime.Today.AddYears(-5));
            award.SharesGranted = sharesGranted;
            award.ReleaseDateAfterDeferral = DateTime.Today.AddMonths(-1);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Complete a vesting event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithDeferral);
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.DeferredRelease);

            // Open the award transaction page
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            Assert.That(awardTransactionsPage.TaxableEventsGrid.GetColumnOfEnums<TaxEventType>(GrantDetailsTransactions.TaxableEventsGridColumn.EventType), Is.EquivalentTo(new[]
            {
                TaxEventType.VestWithDeferral, TaxEventType.VestWithDeferral, TaxEventType.VestWithDeferral, TaxEventType.VestWithDeferral,
                TaxEventType.DeferredRelease, TaxEventType.DeferredRelease, TaxEventType.DeferredRelease, TaxEventType.DeferredRelease

            }));
            Assert.That(awardTransactionsPage.SecurityTransactionsGrid.Count, Is.EqualTo(4), "SecurityTransactionsGrid.Count");

            // Delete one of the Deferred Release events
            awardTransactionsPage.TaxableEventsGrid.ScrollToBottom();
            awardTransactionsPage.TaxableEventsGrid.SelectRow(awardTransactionsPage.TaxableEventsGrid.Count - 1);
            awardTransactionsPage.DeleteTaxableEventsAndConfirm();

            Assert.That(awardTransactionsPage.TaxableEventsGrid.GetColumnOfEnums<TaxEventType>(GrantDetailsTransactions.TaxableEventsGridColumn.EventType), Is.EquivalentTo(new[]
            {
                TaxEventType.VestWithDeferral, TaxEventType.VestWithDeferral, TaxEventType.VestWithDeferral, TaxEventType.VestWithDeferral,
                TaxEventType.DeferredRelease, TaxEventType.DeferredRelease, TaxEventType.DeferredRelease
            }));
            Assert.That(awardTransactionsPage.SecurityTransactionsGrid.Count, Is.EqualTo(3), "SecurityTransactionsGrid.Count");
        }

        [Test]
        public void DeletingRsuDeferralShouldDeleteSecurityTransaction_TC44093()
        {
            var sharesGranted = 400;

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, DateTime.Today.AddYears(-1));
            award.SharesGranted = sharesGranted;
            award.ReleaseDateAfterDeferral = DateTime.Today.AddMonths(-1);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process vesting events
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithDeferral);
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.DeferredRelease);

            // Open the award transaction page
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            Assert.That(awardTransactionsPage.TaxableEventsGrid.GetColumnOfEnums<TaxEventType>(GrantDetailsTransactions.TaxableEventsGridColumn.EventType), Is.EquivalentTo(
                new[] { TaxEventType.VestWithDeferral, TaxEventType.DeferredRelease }));
            Assert.That(awardTransactionsPage.SecurityTransactionsGrid.Count, Is.EqualTo(1), "SecurityTransactionsGrid.Count");

            // Delete the Vest with Deferral event
            awardTransactionsPage.TaxableEventsGrid.SelectRow(0);
            awardTransactionsPage.DeleteTaxableEventsAndConfirm();

            Assert.That(awardTransactionsPage.TaxableEventsGrid.GetColumnOfEnums<TaxEventType>(GrantDetailsTransactions.TaxableEventsGridColumn.EventType), Is.EquivalentTo(
                new[] { TaxEventType.DeferredRelease }));
            Assert.That(awardTransactionsPage.SecurityTransactionsGrid.Count, Is.EqualTo(0), "SecurityTransactionsGrid.Count");
        }

        [Test]
        [Priority(1)]
        public void RsuTaxWithholdingShouldNotCauseRepurchase_TC33419()
        {
            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, DateTime.Today.AddYears(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            // Complete a release event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Make sure the number of shares withheld is 0
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            Assert.That(transactionPage.SharesWithheldForTaxesAsDecimal, Is.Zero);

            // There should be a single security transaction for the number of shares granted (since there are no taxes yet)
            var awardTransactionsTab = new GrantDetailsTransactions(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            Assert.That(awardTransactionsTab.SecurityTransactionsGrid.Count, Is.EqualTo(1));
            Assert.That(awardTransactionsTab.SecurityTransactionsGrid.GetColumnOfDecimals(GrantDetailsTransactions.SecurityTransactionsGridColumn.SharesIssued).Single(), Is.EqualTo(award.SharesGranted));

            // Add a tax item and check that the number of shares issued has decreased
            transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            transactionPage.AddTaxItem(TestData.TaxItem.Federal, TaxItemType.Rate, 10);
            Assert.That(transactionPage.SharesWithheldForTaxesAsDecimal, Is.Positive);
            var sharesIssuedAfterTaxes = award.SharesGranted - transactionPage.SharesWithheldForTaxesAsDecimal;

            // There should still be a single security transaction (for a smaller number of shares), no repurchases
            awardTransactionsTab.Load();
            Assert.That(awardTransactionsTab.SecurityTransactionsGrid.Count, Is.EqualTo(1));
            Assert.That(awardTransactionsTab.SecurityTransactionsGrid.GetColumnOfDecimals(GrantDetailsTransactions.SecurityTransactionsGridColumn.SharesIssued).Single(), Is.EqualTo(sharesIssuedAfterTaxes));
        }

        [Test]
        [Priority(2)]
        public void DeferredReleaseShareAmountShouldMatchVestWithDeferral_TC37600()
        {
            DateTime awardDate = DateTime.Today.AddYears(-6);
            DateTime deferralDate = awardDate.AddYears(4).AddMonths(4);
            const int tranche1 = 200;
            const int tranche2 = 300;
            const int tranche3 = 350;

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 1000;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.ReleaseDateAfterDeferral = deferralDate;
            ApiClient.UpdateAward(award);

            // Modify vesting schedule
            var vestingSchedulePage = new GrantDetailsVestingSchedule(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var modifyVestingScheduleModal = vestingSchedulePage.MaintenanceActions.ModifyVestingSchedule();
            modifyVestingScheduleModal.Segments[0].EnterShares(tranche1);
            modifyVestingScheduleModal.Segments[1].EnterShares(tranche2);
            modifyVestingScheduleModal.Segments[2].EnterShares(tranche3);
            modifyVestingScheduleModal.Save();

            // Complete vesting events for the first two tranches
            ProcessRsEventsPage.Load().ViewRecords(award.AwardNumber, RsEventTypes.VestWithDeferral);
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(8));
            ProcessRsEventsPage.Grid.SelectRow(0);
            ProcessRsEventsPage.Grid.SelectRow(1);
            ProcessRsEventsPage.Grid.SelectRow(2);
            ProcessRsEventsPage.Grid.SelectRow(3);
            ProcessRsEventsPage.Actions.ProcessSelectedAndConfirm();

            // Open the award profile and verify the share amounts
            var transactionsPage = new GrantDetailsTransactions(Driver, award.AwardType, award.Id, SecuredPage).Load();
            Assert.That(transactionsPage.TaxableEventsGrid.Count, Is.EqualTo(2));
            Assert.That(transactionsPage.TaxableEventsGrid.GetColumnOfEnums<TaxEventType>(GrantDetailsTransactions.TaxableEventsGridColumn.EventType), Has.All.EqualTo(RsEventTypes.VestWithDeferral));
            Assert.That(transactionsPage.TaxableEventsGrid.GetColumnOfDecimals(GrantDetailsTransactions.TaxableEventsGridColumn.AwardSharesTaxed), Is.EquivalentTo(new[] { tranche1, tranche2 }));

            // Complete a release event
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.DeferredRelease);

            // Open the award profile again and verify the share amounts in release transactions
            transactionsPage = new GrantDetailsTransactions(Driver, award.AwardType, award.Id, SecuredPage).Load();
            Assert.That(transactionsPage.TaxableEventsGrid.Count, Is.EqualTo(4));
            transactionsPage.TaxableEventsGrid.FilterBy(GrantDetailsTransactions.TaxableEventsGridColumn.EventType, RsEventTypes.DeferredRelease.GetDescription());
            Assert.That(transactionsPage.TaxableEventsGrid.Count, Is.EqualTo(2));
            Assert.That(transactionsPage.TaxableEventsGrid.GetColumnOfDecimals(GrantDetailsTransactions.TaxableEventsGridColumn.AwardSharesTaxed), Is.EquivalentTo(new[] { tranche1, tranche2 }));
        }
    }
}
