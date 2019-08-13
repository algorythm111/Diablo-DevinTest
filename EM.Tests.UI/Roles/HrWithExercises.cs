using EM.BusinessLogic.Awards.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    [Category(TestCategory.Bvt)]
    public class HrWithExercises : BaseDiabloTest
    {
        public HrWithExercises()
            : base(LoginRole.HrWithExercises, true)
        {
        }

        /*
        [Fact(Skip = "TODO")]
        public void Dashboard()
        {
            DashboardPage.Load();
            Assert.True(DashboardPage.AlertsWidgetDisplayed);
            Assert.True(DashboardPage.AnnouncementsDisplayed);
            Assert.True(DashboardPage.NewsDisplayed);
            Assert.True(DashboardPage.ShareBalanceDisplayed);
        }
        */

        [Test]
        [Priority(1)]
        public void RoleHrWithExercisesNavigationBar_TC28563()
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
        public void RoleHrWithExercisesOpenParticipantsList()
        {
            DashboardPage.Load();
            NavBar.Participants();
        }

        [Test]
        [Priority(1)]
        public void RoleHrWithExercisesParticipantDetailsTabs()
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
        public void RoleHrWithExercisesOpenGrantsList()
        {
            DashboardPage.Load();
            NavBar.Grants();
        }

        [Test]
        [Priority(1)]
        public void RoleHrWithExercisesGrantDetailsTabs()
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
        public void RoleHrWithExercisesOpenTransactionsListAndTabs()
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
        public void RoleHrWithExercisesTransactionsListActionsMenu()
        {
            DashboardPage.Load();
            NavBar.Transactions();
            EquityTransactionsActions.Load();
            Assert.True(EquityTransactionsActions.DeleteSelectedDisplayed);
            Assert.True(EquityTransactionsActions.NewOptionExerciseDisplayed);
            Assert.True(EquityTransactionsActions.NewRsEventDisplayed);
            Assert.True(EquityTransactionsActions.NewPerformanceEventDisplayed);
            Assert.True(EquityTransactionsActions.ViewParticipantRecordDisplayed);
            Assert.True(EquityTransactionsActions.ViewGrantsDisplayed);
            Assert.True(EquityTransactionsActions.ExportSelectedDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleHrWithExercisesPerformanceEventActionsMenu()
        {
            var transactionDetails = new TransactionDetails(Driver, FixtureEntityBin.PssmEvent.Id, TransactionDetails.TransactionDetailsType.PerformanceEvent, SecuredPage).Load();
            transactionDetails.Actions.Load();
            Assert.True(transactionDetails.Actions.SaveDisplayed);
            Assert.True(transactionDetails.Actions.SaveAndExitDisplayed);
            Assert.True(transactionDetails.Actions.ExitWithoutSavingDisplayed);
            Assert.True(transactionDetails.Actions.ViewParticipantRecordDisplayed);
            Assert.True(transactionDetails.Actions.ViewGrantRecordDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleHrWithExercisesRsEventActionsMenu()
        {
            var transactionDetails = new TransactionDetails(Driver, FixtureEntityBin.RsaRsEvent.Id, TransactionDetails.TransactionDetailsType.RSEvent, SecuredPage).Load();
            transactionDetails.Actions.Load();
            Assert.True(transactionDetails.Actions.SaveDisplayed);
            Assert.True(transactionDetails.Actions.SaveAndExitDisplayed);
            Assert.True(transactionDetails.Actions.ExitWithoutSavingDisplayed);
            Assert.True(transactionDetails.Actions.ViewParticipantRecordDisplayed);
            Assert.True(transactionDetails.Actions.ViewGrantRecordDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleHrWithExercisesExerciseDetailsTabsAndMenu()
        {
            var transactionDetails = new TransactionDetails(Driver, FixtureEntityBin.IsoExercise.Id, TransactionDetails.TransactionDetailsType.Detail, SecuredPage).Load();

            Assert.True(TransactionDetailsTabBar.ExerciseDetailsDisplayed);
            Assert.True(TransactionDetailsTabBar.OrderDetailsDisplayed);

            transactionDetails.Actions.Load();
            Assert.True(transactionDetails.Actions.SaveDisplayed);
            Assert.True(transactionDetails.Actions.SaveAndExitDisplayed);
            Assert.True(transactionDetails.Actions.ExitWithoutSavingDisplayed);
            Assert.True(transactionDetails.Actions.ViewParticipantRecordDisplayed);
            Assert.True(transactionDetails.Actions.ViewGrantRecordDisplayed);
        }
    }
}