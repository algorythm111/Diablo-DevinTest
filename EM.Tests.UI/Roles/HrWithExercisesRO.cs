using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.BusinessLogic.Awards.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.TransactionDetails;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    [Category(TestCategory.Bvt)]
    public class HrWithExercisesRO : BaseDiabloTest
    {
        // Bug 30224:UX - UE when logging in as HR Admin Read Only or HR with Exercises Read Only

        public HrWithExercisesRO()
            : base(LoginRole.HrWithExercises, false)
        {
        }

        [Test]
        [Priority(1)]
        public void RoleHrWithExercisesReadOnlyNavigationBar_TC28748()
        {
            DashboardPage.Load();
            Assert.True(NavBar.DashboardDisplayed);
            Assert.True(NavBar.AdministrationDisplayed);
            Assert.True(NavBar.ReportsDisplayed);
            Assert.False(NavBar.SettingsDisplayed);
            Assert.True(NavBar.HelpMenuDisplayed);

            NavBar.ExpandAdministration();
            Assert.True(NavBar.ParticipantsDisplayed);
            Assert.True(NavBar.GrantsDisplayed);
            Assert.True(NavBar.TransactionsDisplayed);
            Assert.False(NavBar.StatusDisplayed);
            Assert.False(NavBar.CommunicationsDisplayed);

            NavBar.ExpandReports();
            Assert.True(NavBar.RunReportsDisplayed);
            Assert.False(NavBar.BatchReportingDisplayed);

            NavBar.ExpandHelp();
            Assert.True(NavBar.HelpDisplayed);
            Assert.True(NavBar.SupportDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleHrWithExercisesReadOnlyOpenParticipantsList_TC28748()
        {
            DashboardPage.Load();
            NavBar.Participants();
        }

        [Test]
        [Priority(1)]
        public void RoleHrWithExercisesReadOnlyParticipantDetailsTabs_TC28748()
        {
            new ParticipantDetailsProfile(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
            Assert.True(ParticipantDetailsTabBar.ProfileDisplayed);
            Assert.True(ParticipantDetailsTabBar.EmploymentDisplayed);
            Assert.True(ParticipantDetailsTabBar.ContactDisplayed);
            Assert.True(ParticipantDetailsTabBar.TaxWithholdingDisplayed);
            Assert.True(ParticipantDetailsTabBar.CompensationDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleHrWithExercisesReadOnlyOpenGrantsList_TC28748()
        {
            DashboardPage.Load();
            NavBar.Grants();
        }

        [Test]
        [Priority(1)]
        public void RoleHrWithExercisesReadOnlyGrantDetailsTabs_TC28748()
        {
            new GrantDetailsProfile(Driver, AwardType.ISO, FixtureEntityBin.Iso.Id, SecuredPage).Load();
            Assert.True(GrantDetailsTabBar.ProfileDisplayed);
            Assert.True(GrantDetailsTabBar.VestingScheduleDisplayed);
            Assert.True(GrantDetailsTabBar.OverridesDisplayed);
            Assert.True(GrantDetailsTabBar.TransactionsDisplayed);
            Assert.True(GrantDetailsTabBar.CancellationsDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleHrWithExercisesReadOnlyOpenTransactionsListAndTabs_TC28748()
        {
            DashboardPage.Load();
            NavBar.Transactions();
            Assert.True(TransactionsTabBar.EquityTransactionsDisplayed);
            Assert.False(TransactionsTabBar.SecurityTransactionsDisplayed);
            Assert.False(TransactionsTabBar.WarrantsDisplayed);
            Assert.False(TransactionsTabBar.DividendsDisplayed);
            Assert.False(TransactionsTabBar.BankingCycleEventsDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleHrWithExercisesReadOnlyTransactionsListActionsMenu_TC28748()
        {
            DashboardPage.Load();
            NavBar.Transactions();
            EquityTransactionsActions.Load();
            Assert.Multiple(() =>
            {
                Assert.False(EquityTransactionsActions.DeleteSelectedDisplayed, "DeleteSelectedDisplayed");
                Assert.False(EquityTransactionsActions.NewOptionExerciseDisplayed, "NewOptionExerciseDisplayed");
                Assert.False(EquityTransactionsActions.NewRsEventDisplayed, "NewRsEventDisplayed");
                Assert.False(EquityTransactionsActions.NewPerformanceEventDisplayed, "NewPerformanceEventDisplayed");
                Assert.True(EquityTransactionsActions.ViewParticipantRecordDisplayed, "ViewParticipantRecordDisplayed");
                Assert.True(EquityTransactionsActions.ViewGrantsDisplayed, "ViewGrantsDisplayed");
                Assert.True(EquityTransactionsActions.ExportSelectedDisplayed, "ExportSelectedDisplayed");
            });
        }

        [Test]
        [Priority(1)]
        public void RoleHrWithExercisesReadOnlyPerformanceEventActionsMenu_TC28748()
        {
            var transactionDetails = new TransactionDetails(Driver, SecuredPage, FixtureEntityBin.PssmEvent.Id, TransactionDetailsType.PerformanceEvent);
            transactionDetails.Load();
            transactionDetails.Actions.Load();
            Assert.Multiple(() =>
            {
                Assert.False(transactionDetails.Actions.SaveDisplayed, "SaveDisplayed");
                Assert.False(transactionDetails.Actions.SaveAndExitDisplayed, "SaveAndExitDisplayed");
                Assert.False(transactionDetails.Actions.ExitWithoutSavingDisplayed, "ExitWithoutSavingDisplayed");
                Assert.True(transactionDetails.Actions.ViewParticipantRecordDisplayed, "ViewParticipantRecordDisplayed");
                Assert.True(transactionDetails.Actions.ViewGrantRecordDisplayed, "ViewGrantRecordDisplayed");
            });
        }

        [Test]
        [Priority(1)]
        public void RoleHrWithExercisesReadOnlyRsEventActionsMenu_TC28748()
        {
            var transactionDetails = new TransactionDetails(Driver, SecuredPage, FixtureEntityBin.RsaRsEvent.Id, TransactionDetailsType.RSEvent).Load();
            transactionDetails.Actions.Load();
            Assert.Multiple(() =>
            {
                Assert.False(transactionDetails.Actions.SaveDisplayed, "SaveDisplayed");
                Assert.False(transactionDetails.Actions.SaveAndExitDisplayed, "SaveAndExitDisplayed");
                Assert.True(transactionDetails.Actions.ExitWithoutSavingDisplayed, "ExitWithoutSavingDisplayed");
                Assert.True(transactionDetails.Actions.ViewParticipantRecordDisplayed, "ViewParticipantRecordDisplayed");
                Assert.True(transactionDetails.Actions.ViewGrantRecordDisplayed, "ViewGrantRecordDisplayed");
            });
        }

        [Test]
        [Priority(1)]
        public void RoleHrWithExercisesReadOnlyExerciseDetailsTabsAndMenu_TC28748()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateISO(equityHolder.Id, awardDate: DateTime.Today.AddDays(-1));
            award = TestTemporaryEntities.CreateAndGetAward(award);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.Id = TestTemporaryEntities.CreateExercise(exerciseSubmission);

            var TransactionDetails = new TransactionDetails(Driver, SecuredPage, exerciseSubmission.Id, TransactionDetailsType.Detail);
            TransactionDetails.Load();

            Assert.True(TransactionDetailsTabBar.ExerciseDetailsDisplayed);
            Assert.True(TransactionDetailsTabBar.OrderDetailsDisplayed);

            TransactionDetails.Actions.Load();
            Assert.Multiple(() =>
            {
                Assert.False(TransactionDetails.Actions.SaveDisplayed, "SaveDisplayed");
                Assert.False(TransactionDetails.Actions.SaveAndExitDisplayed, "SaveAndExitDisplayed");
                Assert.True(TransactionDetails.Actions.ExitWithoutSavingDisplayed, "ExitWithoutSavingDisplayed");
                Assert.True(TransactionDetails.Actions.ViewParticipantRecordDisplayed, "ViewParticipantRecordDisplayed");
                Assert.True(TransactionDetails.Actions.ViewGrantRecordDisplayed, "ViewGrantRecordDisplayed");
            });
        }
    }
}