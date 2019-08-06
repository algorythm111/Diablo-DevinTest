using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    public class SOATransactionsRO : BaseDiabloTest
    {
        public SOATransactionsRO()
            : base(LoginRole.SoaTransactionsRo, true)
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

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsRONavigationBar_TC28565()
        {
            DashboardPage.Load();
            Assert.True(NavBar.DashboardDisplayed);
            Assert.True(NavBar.AdministrationDisplayed);
            Assert.True(NavBar.ReportsDisplayed);
            Assert.True(NavBar.SettingsDisplayed);
            Assert.True(NavBar.HelpMenuDisplayed);

            NavBar.ExpandAdministration();
            Assert.True(NavBar.ParticipantsDisplayed);
            Assert.True(NavBar.GrantsDisplayed);
            Assert.True(NavBar.TransactionsDisplayed);
            Assert.True(NavBar.StatusDisplayed);
            Assert.True(NavBar.CommunicationsDisplayed);

            NavBar.ExpandReports();
            Assert.True(NavBar.RunReportsDisplayed);
            Assert.True(NavBar.BatchReportingDisplayed);

            NavBar.ExpandSettings();
            Assert.True(NavBar.CompanyDisplayed);
            Assert.True(NavBar.SecuritiesDisplayed);
            Assert.True(NavBar.PlansDisplayed);
            Assert.True(NavBar.AccountingDisplayed);
            Assert.True(NavBar.UtilitiesDisplayed);

            NavBar.ExpandHelp();
            Assert.True(NavBar.HelpDisplayed);
            Assert.True(NavBar.SupportDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROParticipantsActionsMenu()
        {
            DashboardPage.Load();
            NavBar.Participants();
            ParticipantsListActions.Load();
            Assert.True(ParticipantsListActions.NewParticipantDisplayed);
            // Assert.True(ParticipantsListActions.BulkEditDisplayed);
            // Assert.False(ParticipantsListActions.NewGrantDisplayed);
            Assert.True(ParticipantsListActions.ViewTransactionsDisplayed);
            Assert.True(ParticipantsListActions.DeleteSelectedDisplayed);
            Assert.True(ParticipantsListActions.ViewGrantsDisplayed);
            Assert.True(ParticipantsListActions.ExportSelectedDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROParticipantDetailsActionsMenu()
        {
            new ParticipantDetailsProfile(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
            ParticipantDetailsActions.Load();
            Assert.True(ParticipantDetailsActions.SaveDisplayed);
            Assert.True(ParticipantDetailsActions.SaveAndExitDisplayed);
            Assert.True(ParticipantDetailsActions.ExitWithoutSavingDisplayed);
            Assert.True(ParticipantDetailsActions.ViewGrantsDisplayed);
            Assert.True(ParticipantDetailsActions.ViewTransactionsDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROOpenParticipantsList()
        {
            DashboardPage.Load();
            NavBar.Participants();
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROParticipantDetailsTabs()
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
        public void RoleSOATransactionsROGrantsListActionMenu()
        {
            DashboardPage.Load();
            NavBar.Grants();
            GrantsListActions.Load();

            Assume.That(GrantsListActions.NewGrantDisplayed, Is.False,
                "Bug 31572:Grant creation is allowed when logged in as 'SOA - Transactions R/O'");

            Assert.Multiple(() =>
            {
                Assert.False(GrantsListActions.NewGrantDisplayed, "GrantsListActions.NewGrantDisplayed");
                Assert.False(GrantsListActions.DeleteSelectedDisplayed, "GrantsListActions.DeleteSelectedDisplayed");
                Assert.False(GrantsListActions.ActivateAllPendingDisplayed, "GrantsListActions.ActivateAllPendingDisplayed");
                Assert.False(GrantsListActions.ActivateSelectedPendingDisplayed, "GrantsListActions.ActivateSelectedPendingDisplayed");
                Assert.False(GrantsListActions.NewOptionExerciseDisplayed, "GrantsListActions.NewOptionExerciseDisplayed");
                Assert.False(GrantsListActions.ProcessRsEventsDisplayed, "GrantsListActions.ProcessRsEventsDisplayed");
                Assert.False(GrantsListActions.ProcessPerformanceEventsDisplayed, "GrantsListActions.ProcessPerformanceEventsDisplayed");
                Assert.True(GrantsListActions.ViewParticipantRecordDisplayed, "GrantsListActions.ViewParticipantRecordDisplayed");
                Assert.True(GrantsListActions.ViewTransactionsDisplayed, "GrantsListActions.ViewTransactionsDisplayed");
                Assert.True(GrantsListActions.ExportSelectedDisplayed, "GrantsListActions.ExportSelectedDisplayed");
            });
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROGrantDetailsTabs()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, awardDate: DateTime.Today);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetails = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
            grantDetails.Load();
            Assert.True(GrantDetailsTabBar.ProfileDisplayed);
            Assert.False(GrantDetailsTabBar.VestingScheduleDisplayed);
            Assert.True(GrantDetailsTabBar.OverridesDisplayed);
            Assert.True(GrantDetailsTabBar.TransactionsDisplayed);
            Assert.True(GrantDetailsTabBar.CancellationsDisplayed);
        }

        /// <summary>
        /// Actions: New Option Exercise, Process RS Events, and Process Performance Events should be disabled.  As should Cancel/Replace Grant.
        /// </summary>
        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROGrantDetailsActionsMenu()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, awardDate: DateTime.Today);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetails = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
            grantDetails.Load();
            GrantDetailsActions.Load();
            Assert.True(GrantDetailsActions.SaveDisplayed);
            Assert.True(GrantDetailsActions.SaveAndExitDisplayed);
            Assert.True(GrantDetailsActions.ExitWithoutSavingDisplayed);
            Assert.False(GrantDetailsActions.NewOptionExerciseDisplayed);
            Assert.False(GrantDetailsActions.NewRsEventDisplayed);
            Assert.False(GrantDetailsActions.NewPerformanceEventDisplayed);
            Assert.True(GrantDetailsActions.ViewParticipantRecordDisplayed);
            Assert.True(GrantDetailsActions.ViewGrantPackageDisplayed);
            Assert.False(GrantDetailsActions.CancelOrReplaceGrantDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROTransactionsListAndTabs()
        {
            DashboardPage.Load();
            NavBar.Transactions();
            Assert.True(TransactionsTabBar.EquityTransactionsDisplayed);
            Assert.True(TransactionsTabBar.SecurityTransactionsDisplayed);
            Assert.True(TransactionsTabBar.WarrantsDisplayed);
            Assert.True(TransactionsTabBar.DividendsDisplayed);
            Assert.True(TransactionsTabBar.BankingCycleEventsDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROTransactionsActionsMenu()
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

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROSecurityTransactionDetailsActionsMenu()
        {
            new SecurityTransactionDetails(Driver, SecuredPage, FixtureEntityBin.SecurityTransaction.Id).Load();
            SecurityTransactionDetailsActions.Load();
            Assert.True(SecurityTransactionDetailsActions.SaveDisplayed);
            Assert.True(SecurityTransactionDetailsActions.SaveAndExitDisplayed);
            Assert.True(SecurityTransactionDetailsActions.ExitWithoutSavingDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROWarrantsListActionsMenu1()
        {
            Warrants.Load();
            WarrantsListActions.Load();
            Assert.True(WarrantsListActions.NewWarrantDisplayed);
            Assert.True(WarrantsListActions.DeleteSelectedDisplayed);
            Assert.True(WarrantsListActions.ExportSelectedDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROWarrantDetailsActionsMenu()
        {
            new WarrantDetails(Driver, SecuredPage, FixtureEntityBin.Warrant.Id).Load();
            WarrantDetailsActions.Load();
            Assert.True(WarrantDetailsActions.SaveDisplayed);
            Assert.True(WarrantDetailsActions.SaveAndExitDisplayed);
            Assert.True(WarrantDetailsActions.ExerciseWarrantDisplayed);
            Assert.True(WarrantDetailsActions.ExitWithoutSavingDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsRODividendsAndDEUsTabs()
        {
            DividendsAndDeusSummary.Load();
            Assert.True(DividendsAndDeusTabBar.SummaryDisplayed);
            Assert.True(DividendsAndDeusTabBar.DetailDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROStatusAndTabs()
        {
            DashboardPage.Load();
            NavBar.Status();
            Assert.True(StatusTabBar.ExerciseApprovalsDisplayed);
            Assert.True(StatusTabBar.UploadStatusDisplayed);
            Assert.True(StatusTabBar.Section16EventLogDisplayed);
            Assert.True(StatusTabBar.OrdersDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROCommunicationsAndTabs()
        {
            DashboardPage.Load();
            NavBar.Communications();
            Assert.True(CommunicationsTabBar.DocumentLibraryDisplayed);
            Assert.True(CommunicationsTabBar.NotificationCenterDisplayed);
            Assert.True(CommunicationsTabBar.OnlineGrantCommunicationsDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROBatchReportsTabs()
        {
            DashboardPage.Load();
            NavBar.BatchReporting();
            Assert.True(BatchReportsTabBar.BatchAdministrationDisplayed);
            Assert.True(BatchReportsTabBar.BatchQueueDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROCompanyTabs()
        {
            DashboardPage.Load();
            NavBar.Company();
            Assert.True(CompanyTabBar.GeneralDisplayed);
            Assert.True(CompanyTabBar.BrokerListDisplayed);
            Assert.True(CompanyTabBar.ConfigureParticipantPortalDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROOpenSecuritiesList()
        {
            DashboardPage.Load();
            NavBar.Securities();
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROSecurityDetailsTabs()
        {
            new SecurityDetailGeneral(Driver, FixtureEntityBin.Security.Id, SecuredPage).Load();
            Assert.True(SecurityDetailsTabBar.GeneralDisplayed);
            Assert.True(SecurityDetailsTabBar.PricesDisplayed);
            Assert.True(SecurityDetailsTabBar.AuthorizedSharesDisplayed);
            Assert.True(SecurityDetailsTabBar.SplitsDisplayed);
            Assert.True(SecurityDetailsTabBar.BlackoutPeriodsDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROPlanDetailsTabs()
        {
            new PlanDetailsGeneral(Driver, FixtureEntityBin.Plan.Id, SecuredPage).Load();
            Assert.True(PlanDetailsTabBar.GeneralDisplayed);
            Assert.True(PlanDetailsTabBar.AccountingDisplayed);
            Assert.True(PlanDetailsTabBar.FMVDisplayed);
            Assert.True(PlanDetailsTabBar.RoundingDisplayed);
            Assert.True(PlanDetailsTabBar.DividendEquivalentsDisplayed);
            Assert.True(PlanDetailsTabBar.TransactionsDisplayed);
            Assert.True(PlanDetailsTabBar.TerminationDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROAccountingTabs()
        {
            DashboardPage.Load();
            NavBar.Accounting();
            Assert.True(AccountingTabBar.AccountingSetupDisplayed);
            Assert.True(AccountingTabBar.FiscalPeriodSetupDisplayed);
            Assert.True(AccountingTabBar.CorporateTaxEntitiesDisplayed);
            Assert.True(AccountingTabBar.ExpectedForfeituresDisplayed);
            Assert.True(AccountingTabBar.ValuationAssumptionsDisplayed);
            Assert.True(AccountingTabBar.PerformanceSettingsDisplayed);
            Assert.True(AccountingTabBar.ModelingDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSOATransactionsROUtilitiesTabs()
        {
            DashboardPage.Load();
            NavBar.Utilities();
            Assert.True(UtilitiesTabBar.UserAccountsDisplayed);
            Assert.True(UtilitiesTabBar.LookupTablesDisplayed);
            Assert.True(UtilitiesTabBar.TaxItemsDisplayed);
            Assert.True(UtilitiesTabBar.VestingTemplatesDisplayed);
            Assert.True(UtilitiesTabBar.PerformanceCyclesDisplayed);
            Assert.True(UtilitiesTabBar.ImporterTemplatesDisplayed);
        }
    }
}