using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    public class SOAParticipantRO : BaseDiabloTest
    {
        public SOAParticipantRO()
            : base(LoginRole.SoaPptRo, true)
        {
        }

        /*
        [Category(TestCategory.Bvt)]
        [Test]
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
        public void RoleSoaParticipantRONavigationBar_TC28564()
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
        public void RoleSoaParticipantROParticipantsActionsMenu()
        {
            DashboardPage.Load();
            NavBar.Participants();
            ParticipantsListActions.Load();
            Assert.False(ParticipantsListActions.NewParticipantDisplayed, "NewParticipantDisplayed");
            Assert.False(ParticipantsListActions.BulkEditDisplayed, "BulkEditDisplayed");
            Assert.False(ParticipantsListActions.NewGrantDisplayed, "NewGrantDisplayed");
            Assert.True(ParticipantsListActions.ViewTransactionsDisplayed, "ViewTransactionsDisplayed");
            Assert.False(ParticipantsListActions.DeleteSelectedDisplayed, "DeleteSelectedDisplayed");
            Assert.True(ParticipantsListActions.ViewGrantsDisplayed, "ViewGrantsDisplayed");
            Assert.True(ParticipantsListActions.ExportSelectedDisplayed, "ExportSelectedDisplayed");
        }

        //[Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROParticipantDetailsActionsMenu()
        {
            new ParticipantDetailsProfile(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
            ParticipantDetailsActions.Load();

            Assume.That(ParticipantDetailsActions.SaveDisplayed, Is.False,
                "Bug 31573:UX - Can modify participant under SOA - PPT R/O role");

            Assume.That(ParticipantDetailsActions.SaveAndExitDisplayed, Is.False,
                "Bug 31573:UX - Can modify participant under SOA - PPT R/O role");

            Assert.Multiple(() =>
            {
                Assert.False(ParticipantDetailsActions.SaveDisplayed, "ParticipantDetailsActions.SaveDisplayed");
                Assert.False(ParticipantDetailsActions.SaveAndExitDisplayed, "ParticipantDetailsActions.SaveAndExitDisplayed");
                Assert.True(ParticipantDetailsActions.ExitWithoutSavingDisplayed, "ParticipantDetailsActions.ExitWithoutSavingDisplayed");
                Assert.True(ParticipantDetailsActions.ViewGrantsDisplayed, "ParticipantDetailsActions.ViewGrantsDisplayed");
                Assert.True(ParticipantDetailsActions.ViewTransactionsDisplayed, "ParticipantDetailsActions.ViewTransactionsDisplayed");
            });
        }


        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROOpenParticipantsList()
        {
            DashboardPage.Load();
            NavBar.Participants();
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROParticipantDetailsTabs()
        {
            new ParticipantDetailsProfile(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
            Assert.True(ParticipantDetailsTabBar.ProfileDisplayed);
            Assert.True(ParticipantDetailsTabBar.EmploymentDisplayed);
            Assert.True(ParticipantDetailsTabBar.ContactDisplayed);
            Assert.True(ParticipantDetailsTabBar.TaxWithholdingDisplayed);
            Assert.True(ParticipantDetailsTabBar.CompensationDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROOpenGrantsList()
        {
            DashboardPage.Load();
            NavBar.Grants();
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROGrantDetailsTabs()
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

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROTransactionsListAndTabs()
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
        public void RoleSoaParticipantROTransactionsActionsMenu()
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

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROSecurityTransactionDetailsActionsMenu()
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
        public void RoleSoaParticipantROWarrantsListActionsMenu1()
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
        public void RoleSoaParticipantROWarrantDetailsActionsMenu()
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
        public void RoleSoaParticipantRODividendsAndDEUsTabs()
        {
            DividendsAndDeusSummary.Load();
            Assert.True(DividendsAndDeusTabBar.SummaryDisplayed);
            Assert.True(DividendsAndDeusTabBar.DetailDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROStatusAndTabs()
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
        public void RoleSoaParticipantROCommunicationsAndTabs()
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
        public void RoleSoaParticipantROBatchReportsTabs()
        {
            DashboardPage.Load();
            NavBar.BatchReporting();
            Assert.True(BatchReportsTabBar.BatchAdministrationDisplayed);
            Assert.True(BatchReportsTabBar.BatchQueueDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROCompanyTabs()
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
        public void RoleSoaParticipantROOpenSecuritiesList()
        {
            DashboardPage.Load();
            NavBar.Securities();
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROSecurityDetailsTabs()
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
        public void RoleSoaParticipantROPlanDetailsTabs()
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
        public void RoleSoaParticipantROAccountingTabs()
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
        public void RoleSoaParticipantROUtilitiesTabs()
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