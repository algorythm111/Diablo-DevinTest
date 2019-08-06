using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.TransactionDetails;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    public class HrAdminRO : BaseDiabloTest
    {
        public HrAdminRO()
            : base(LoginRole.HrAdmin, false)
        {
        }

        // Bug 30224:UX - UE when logging in as HR Admin Read Only or HR with Exercises Read Only
        // Bug 31349:UX - UE when opening participant details page under HR Admin Read Only role

        [Test]
        [Priority(1)]
        public void RoleHrAdminReadOnlyNavigationBar_TC28747()
        {
            DashboardPage.Load();
            Assert.True(NavBar.DashboardDisplayed, "DashboardDisplayed");
            Assert.True(NavBar.AdministrationDisplayed, "AdministrationDisplayed");
            Assert.True(NavBar.ReportsDisplayed, "ReportsDisplayed");
            Assert.False(NavBar.SettingsDisplayed, "SettingsDisplayed");
            Assert.True(NavBar.HelpMenuDisplayed, "HelpMenuDisplayed");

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
        public void RoleHrAdminReadOnlyOpenParticipantsList_TC28747()
        {
            DashboardPage.Load();
            NavBar.Participants();
        }

        [Test]
        [Priority(1)]
        public void RoleHrAdminReadOnlyParticipantDetailsTabs_TC28747()
        {
            new ParticipantDetailsProfile(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
            Assert.True(ParticipantDetailsTabBar.ProfileDisplayed, "ProfileDisplayed");
            Assert.True(ParticipantDetailsTabBar.EmploymentDisplayed, "EmploymentDisplayed");
            Assert.True(ParticipantDetailsTabBar.ContactDisplayed, "ContactDisplayed");
            Assert.True(ParticipantDetailsTabBar.TaxWithholdingDisplayed, "TaxWithholdingDisplayed");
            Assert.True(ParticipantDetailsTabBar.CompensationDisplayed, "CompensationDisplayed");

            ParticipantDetailsTabBar.OpenEmployment();
            ParticipantDetailsTabBar.OpenContact();
            ParticipantDetailsTabBar.OpenTax();
            ParticipantDetailsTabBar.OpenCompensation();
            ParticipantDetailsTabBar.OpenProfile();
        }

        [Test]
        [Priority(1)]
        public void RoleHrAdminReadOnlyOpenGrantsList_TC28747()
        {
            DashboardPage.Load();
            NavBar.Grants();
        }

        [Test]
        [Priority(1)]
        public void RoleHrAdminReadOnlyGrantDetailsTabs_TC28747()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, awardDate: DateTime.Today);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetails = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            grantDetails.Load();
            Assert.True(GrantDetailsTabBar.ProfileDisplayed);
            Assert.True(GrantDetailsTabBar.VestingScheduleDisplayed);
            Assert.True(GrantDetailsTabBar.OverridesDisplayed);
            Assert.True(GrantDetailsTabBar.TransactionsDisplayed);
            Assert.True(GrantDetailsTabBar.CancellationsDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleHrAdminReadOnlyOpenTransactionsListAndTabs_TC28747()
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
        public void RoleHrAdminReadOnlyTransactionsListActionsMenu_TC28747()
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
        public void RoleHrAdminReadOnlyPerformanceEventActionsMenu_TC28747()
        {
            var transactionDetails = new TransactionDetails(Driver, FixtureEntityBin.PssmEvent.Id, TransactionDetailsType.PerformanceEvent, SecuredPage).Load();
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
        public void RoleHrAdminReadOnlyRsEventActionsMenu_TC28747()
        {
            var transactionDetails = new TransactionDetails(Driver, FixtureEntityBin.RsaRsEvent.Id, TransactionDetailsType.RSEvent, SecuredPage).Load();
            transactionDetails.Actions.Load();
            Assert.False(transactionDetails.Actions.SaveDisplayed, "TransactionDetailsActions.SaveDisplayed");
            Assert.False(transactionDetails.Actions.SaveAndExitDisplayed, "TransactionDetailsActions.SaveAndExitDisplayed");
            Assert.True(transactionDetails.Actions.ExitWithoutSavingDisplayed, "TransactionDetailsActions.ExitWithoutSavingDisplayed");
            Assert.True(transactionDetails.Actions.ViewParticipantRecordDisplayed, "TransactionDetailsActions.ViewParticipantRecordDisplayed");
            Assert.True(transactionDetails.Actions.ViewGrantRecordDisplayed, "TransactionDetailsActions.ViewGrantRecordDisplayed");
        }

        [Test]
        [Priority(1)]
        // Bug 30224:UX - UE when logging in as HR Admin Read Only or HR with Exercises Read Only // fixed?
        public void RoleHrAdminReadOnlyExerciseDetailsTabsAndMenu_TC28747()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateISO(equityHolder.Id);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award);

            var exercise = TransactionFactory.CreateExerciseSubmission(award);
            exercise.Id = TestTemporaryEntities.CreateExercise(exercise);
            var transactionDetails = new TransactionDetails(Driver, exercise.Id, TransactionDetailsType.Detail, SecuredPage);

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