using EM.BusinessLogic.Awards.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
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
    public class HrAdmin : BaseDiabloTest
    {
        public HrAdmin()
            : base(LoginRole.HrAdmin, true)
        {
        }

        [Test]
        [Priority(1)]
        public void RoleHrAdminNavigationBar_TC28562()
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
        public void RoleHrAdminParticipantListOpen_TC28562()
        {
            DashboardPage.Load();
            NavBar.Participants();
        }

        [Test]
        [Priority(1)]
        public void RoleHrAdminParticipantDetailsTabs_TC28562()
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
        public void RoleHrAdminGrantListOpen_TC28562()
        {
            DashboardPage.Load();
            NavBar.Grants();
        }

        [Test]
        [Priority(1)]
        public void RoleHrAdminGrantDetailsTabs_TC28562()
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
        public void RoleHrAdminEquityTransactionsListAndTabs_TC28562()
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
        public void RoleHrAdminEquityTransactionsListActions_TC28562()
        {
            DashboardPage.Load();
            NavBar.Transactions();
            EquityTransactionsActions.Load();
            Assert.False(EquityTransactionsActions.DeleteSelectedDisplayed);
            Assert.False(EquityTransactionsActions.NewOptionExerciseDisplayed);
            Assert.False(EquityTransactionsActions.NewRsEventDisplayed);
            Assert.False(EquityTransactionsActions.NewPerformanceEventDisplayed);
            Assert.True(EquityTransactionsActions.ViewParticipantRecordDisplayed);
            Assert.True(EquityTransactionsActions.ViewGrantsDisplayed);
            Assert.True(EquityTransactionsActions.ExportSelectedDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleHrAdminPerformanceEventActions_TC28562()
        {
            var transactionDetails = new TransactionDetails(Driver, SecuredPage, FixtureEntityBin.PssmEvent.Id, TransactionDetails.TransactionDetailsType.PerformanceEvent).Load();
            transactionDetails.Actions.Load();
            Assert.False(transactionDetails.Actions.SaveDisplayed);
            Assert.False(transactionDetails.Actions.SaveAndExitDisplayed);

            // TODO should show? Not visible as of 25/10/2017
            // Bug 28525:UX - The EXIT WITHOUT SAVING action menu item does not show on Performance Event Details page for R/O roles
            // Assert.True(TransactionDetailsActions.ExitWithoutSavingDisplayed); 

            Assert.True(transactionDetails.Actions.ViewParticipantRecordDisplayed);
            Assert.True(transactionDetails.Actions.ViewGrantRecordDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleHrAdminRsEventActions_TC28562()
        {
            var transactionDetails = new TransactionDetails(Driver, SecuredPage, FixtureEntityBin.RsaRsEvent.Id, TransactionDetails.TransactionDetailsType.RSEvent).Load();
            transactionDetails.Actions.Load();
            Assert.False(transactionDetails.Actions.SaveDisplayed, "TransactionDetailsActions.SaveDisplayed");
            Assert.False(transactionDetails.Actions.SaveAndExitDisplayed, "TransactionDetailsActions.SaveAndExitDisplayed");
            Assert.True(transactionDetails.Actions.ExitWithoutSavingDisplayed, "TransactionDetailsActions.ExitWithoutSavingDisplayed");
            Assert.True(transactionDetails.Actions.ViewParticipantRecordDisplayed, "TransactionDetailsActions.ViewParticipantRecordDisplayed");
            Assert.True(transactionDetails.Actions.ViewGrantRecordDisplayed, "TransactionDetailsActions.ViewGrantRecordDisplayed");
        }

        [Test]
        [Priority(1)]
        public void RoleHrAdminExerciseDetailsTabsAndActions_TC28562()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateISO(equityHolder.Id);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var exercise = TransactionFactory.CreateExerciseSubmission(award);
            exercise.Id = TestTemporaryEntities.CreateExercise(exercise);
            var transactionDetails = new TransactionDetails(Driver, SecuredPage, exercise.Id, TransactionDetails.TransactionDetailsType.Detail);

            transactionDetails.Load();
            Assert.True(TransactionDetailsTabBar.ExerciseDetailsDisplayed);
            Assert.True(TransactionDetailsTabBar.OrderDetailsDisplayed);

            transactionDetails.Actions.Load();
            Assert.False(transactionDetails.Actions.SaveDisplayed);
            Assert.False(transactionDetails.Actions.SaveAndExitDisplayed);
            Assert.True(transactionDetails.Actions.ExitWithoutSavingDisplayed);
            Assert.True(transactionDetails.Actions.ViewParticipantRecordDisplayed);
            Assert.True(transactionDetails.Actions.ViewGrantRecordDisplayed);
            Assert.False(transactionDetails.Actions.RecalculateAndSaveDisplayed);
            Assert.False(transactionDetails.Actions.SaveAsTransactedDisplayed);
            Assert.False(transactionDetails.Actions.SaveAsSettledDisplayed);
        }
    }
}