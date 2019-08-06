using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    public class SOAParticipantRORO : BaseDiabloTest
    {
        public SOAParticipantRORO()
            : base(LoginRole.SoaPptRo, false)
        {
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyNavigationBar_TC28749()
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

        // Participant

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyParticipantsListHasNoWriteActions_TC28749()
        {
            DashboardPage.Load();
            NavBar.Participants();
            ParticipantsListActions.Load();
            Assert.False(ParticipantsListActions.NewParticipantDisplayed);
            Assert.False(ParticipantsListActions.BulkEditDisplayed);
            Assert.False(ParticipantsListActions.NewGrantDisplayed);
            Assert.True(ParticipantsListActions.ViewTransactionsDisplayed);
            Assert.False(ParticipantsListActions.DeleteSelectedDisplayed);
            Assert.True(ParticipantsListActions.ViewGrantsDisplayed);
            Assert.True(ParticipantsListActions.ExportSelectedDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyParticipantDetailsHasNoWriteActions_TC28749()
        {
            new ParticipantDetailsProfile(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
            Assert.True(ParticipantDetailsTabBar.ProfileDisplayed);
            Assert.True(ParticipantDetailsTabBar.EmploymentDisplayed);
            Assert.True(ParticipantDetailsTabBar.ContactDisplayed);
            Assert.True(ParticipantDetailsTabBar.TaxWithholdingDisplayed);
            Assert.True(ParticipantDetailsTabBar.CompensationDisplayed);

            ParticipantDetailsActions.Load();
            Assert.False(ParticipantDetailsActions.SaveDisplayed);
            Assert.False(ParticipantDetailsActions.SaveAndExitDisplayed);
            Assert.True(ParticipantDetailsActions.ExitWithoutSavingDisplayed);
            Assert.True(ParticipantDetailsActions.ViewGrantsDisplayed);
            Assert.True(ParticipantDetailsActions.ViewTransactionsDisplayed);

            var tax = ParticipantDetailsTabBar.OpenTax();
            Assert.Throws<NoSuchElementException>(() => tax.Add());

            var comp = ParticipantDetailsTabBar.OpenCompensation();
            Assert.Throws<NoSuchElementException>(() => comp.Set());
        }

        // Grants

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyGrantsListHasNoWriteActions_TC28749()
        {
            DashboardPage.Load();
            NavBar.Grants();
            GrantsListActions.Load();
            Assert.False(GrantsListActions.NewGrantDisplayed);
            Assert.False(GrantsListActions.DeleteSelectedDisplayed);
            Assert.False(GrantsListActions.ActivateAllPendingDisplayed);
            Assert.False(GrantsListActions.ActivateSelectedPendingDisplayed);
            Assert.False(GrantsListActions.NewOptionExerciseDisplayed);
            Assert.False(GrantsListActions.ProcessRsEventsDisplayed);
            Assert.False(GrantsListActions.ProcessPerformanceEventsDisplayed);
            Assert.True(GrantsListActions.ViewParticipantRecordDisplayed);
            Assert.True(GrantsListActions.ViewTransactionsDisplayed);
            Assert.True(GrantsListActions.ExportSelectedDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyGrantDetailsHasNoWriteActions_TC28749()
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

            GrantDetailsActions.Load();
            Assert.False(GrantDetailsActions.NewOptionExerciseDisplayed);
            Assert.False(GrantDetailsActions.NewRsEventDisplayed);
            Assert.False(GrantDetailsActions.NewPerformanceEventDisplayed);
            Assert.False(GrantDetailsActions.CancelOrReplaceGrantDisplayed);

            GrantDetailsTabBar.OpenVestingSchedule();
            Assert.Throws<NoSuchElementException>(() => VestingScheduleMaintenanceActions.ModifyVestingSchedule());
            Assert.Throws<NoSuchElementException>(() => VestingScheduleMaintenanceActions.NewVestingSchedule());
            Assert.Throws<NoSuchElementException>(() => VestingScheduleMaintenanceActions.DeleteSchedule());
        }

        // Transactions

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        // Bug 28790:UX - Unexpected error when opening Transactions list for Read Only user with SOA PPT R/O role -- fixed
        public void RoleSoaParticipantROReadOnlyEquityTransactionsListHasNoWriteActions_TC28749()
        {
            DashboardPage.Load();
            NavBar.Transactions();
            Assert.True(TransactionsTabBar.EquityTransactionsDisplayed);
            Assert.True(TransactionsTabBar.SecurityTransactionsDisplayed);
            Assert.True(TransactionsTabBar.WarrantsDisplayed);
            Assert.True(TransactionsTabBar.DividendsDisplayed);
            Assert.True(TransactionsTabBar.BankingCycleEventsDisplayed);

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
        public void RoleSoaParticipantROReadOnlyRsEventDetailsHasNoSaveActions_TC28749()
        {
            var transactionDetails = new TransactionDetails(Driver, SecuredPage, FixtureEntityBin.RsaRsEvent.Id, TransactionDetails.TransactionDetailsType.RSEvent).Load();
            transactionDetails.Actions.Load();
            Assert.False(transactionDetails.Actions.SaveDisplayed);
            Assert.False(transactionDetails.Actions.SaveAndExitDisplayed);
        }

        /*
       [Category(TestCategory.Bvt)][Test]
        public void ExerciseDetailsHasNoSaveActions_TC28749()
        {
            // TODO
        }
        */

        // Security Transaction

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlySecurityTransactionListHasNoWriteActions_TC28749()
        {
            SecurityTransactionsList.Load();
            SecurityTransactionsListActions.Load();
            Assert.False(SecurityTransactionsListActions.NewSecurityIssuanceDisplayed);
            Assert.False(SecurityTransactionsListActions.RepurchaseSelectedSharesDisplayed);
            Assert.False(SecurityTransactionsListActions.TransferSelectedSharesDisplayed);
            Assert.False(SecurityTransactionsListActions.CancelSelectedDisplayed);
            Assert.False(SecurityTransactionsListActions.DeleteSelectedDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlySecurityTransactionDetailsHasNoWriteActions_TC28749()
        {
            new SecurityTransactionDetails(Driver, SecuredPage, FixtureEntityBin.SecurityTransaction.Id).Load();
            SecurityTransactionDetailsActions.Load();
            Assert.False(SecurityTransactionDetailsActions.SaveDisplayed);
            Assert.False(SecurityTransactionDetailsActions.SaveAndExitDisplayed);
            Assert.True(SecurityTransactionDetailsActions.ExitWithoutSavingDisplayed);
        }

        // Warrants

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyWarrantsListHasNoWriteActions_TC28749()
        {
            Warrants.Load();
            WarrantsListActions.Load();
            Assert.False(WarrantsListActions.NewWarrantDisplayed);
            Assert.False(WarrantsListActions.DeleteSelectedDisplayed);
            Assert.True(WarrantsListActions.ExportSelectedDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyWarrantDetailsHasNoWriteActions_TC28749()
        {
            new WarrantDetails(Driver, SecuredPage, FixtureEntityBin.Warrant.Id).Load();
            WarrantDetailsActions.Load();
            Assert.False(WarrantDetailsActions.SaveDisplayed);
            Assert.False(WarrantDetailsActions.SaveAndExitDisplayed);
            Assert.False(WarrantDetailsActions.ExerciseWarrantDisplayed);
            Assert.True(WarrantDetailsActions.ExitWithoutSavingDisplayed);
        }

        // DividendsAndDEUs

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyDividendsAndDEUsHasNoWriteActions_TC28749()
        {
            DividendsAndDeusSummary.Load();
            Assert.True(DividendsAndDeusTabBar.SummaryDisplayed);
            Assert.True(DividendsAndDeusTabBar.DetailDisplayed);

            DividendsAndDeusSummaryActions.Load();
            Assert.False(DividendsAndDeusSummaryActions.AddNewRecordDatePaymentDisplayed);
            Assert.False(DividendsAndDeusSummaryActions.DeleteSelectedDisplayed);
        }

        // Status

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyStatusExerciseApprovalsHasNoWriteActions_TC28749()
        {
            DashboardPage.Load();
            NavBar.Status();
            Assert.True(StatusTabBar.ExerciseApprovalsDisplayed);
            Assert.True(StatusTabBar.UploadStatusDisplayed);
            Assert.True(StatusTabBar.Section16EventLogDisplayed);
            Assert.True(StatusTabBar.OrdersDisplayed);

            ExerciseApprovalsActions.Load();
            Assert.False(ExerciseApprovalsActions.ProcessApprovalsDisplayed);
            Assert.True(ExerciseApprovalsActions.ExportSelectedDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyStatusUploadStatusHasNoWriteActions_TC28749()
        {
            UploadStatus.Load();
            UploadStatusActions.Load();
            Assert.False(UploadStatusActions.DeleteSelectedDisplayed);
            Assert.True(UploadStatusActions.ExportSelectedDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyStatusSection16EventLogHasNoWriteActions_TC28749()
        {
            Section16EventLog.Load();
            Section16EventLogActions.Load();
            Assert.False(Section16EventLogActions.DeleteSelectedDisplayed);
            Assert.False(Section16EventLogActions.UpdateFilingForSelectedDisplayed);
            Assert.True(Section16EventLogActions.ExportSelectedDisplayed);
        }

        // Communications

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyCommunicationsDocumentLibraryHasNoWriteActions_TC28749()
        {
            DashboardPage.Load();
            NavBar.Communications();
            Assert.True(CommunicationsTabBar.DocumentLibraryDisplayed);
            Assert.True(CommunicationsTabBar.NotificationCenterDisplayed);
            Assert.True(CommunicationsTabBar.OnlineGrantCommunicationsDisplayed);

            DocumentLibraryActions.Load();
            Assert.False(DocumentLibraryActions.NewDocumentDisplayed);
            Assert.False(DocumentLibraryActions.DeleteSelectedDisplayed);
            Assert.True(DocumentLibraryActions.ExportSelectedDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyCommunicationsNotificationCenterHasNoWriteActions_TC28749()
        {
            NotificationsDashboard.Load();
            Assert.That(NotificationsDashboard.SaveDisplayed, Is.False);

            var customNotifications = NotificationCenterTabBar.OpenNotificationCenter();
            customNotifications.Actions.Load();
            Assert.That(customNotifications.Actions.CloneSelectedDisplayed, Is.False);
            Assert.That(customNotifications.Actions.DeleteSelectedDisplayed, Is.False);
            Assert.That(customNotifications.Actions.NewCustomNotificationDisplayed, Is.False);
            Assert.That(customNotifications.Actions.ExportSelectedDisplayed, Is.True);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyCommunicationsOgcHasNoWriteActions_TC28749()
        {
            OnlineGrantCommunications.Load();
            OnlineGrantCommunicationsActions.Load();
            Assert.False(OnlineGrantCommunicationsActions.NewDocumentDisplayed);
            Assert.False(OnlineGrantCommunicationsActions.ReleaseGrantsInPackageForViewingDisplayed);
            Assert.False(OnlineGrantCommunicationsActions.UnreleaseAllGrantsInPackageDisplayed);
            Assert.True(OnlineGrantCommunicationsActions.SendNotificationToNotAcceptedDisplayed);
        }

        // Reports

        //[Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyBatchReportsListHasNoWriteActions_TC28749()
        {
            DashboardPage.Load();
            NavBar.BatchReporting();
            Assert.True(BatchReportsTabBar.BatchAdministrationDisplayed);
            Assert.True(BatchReportsTabBar.BatchQueueDisplayed);

            BatchListActions.Load();
            Assume.That(BatchListActions.NewBatchReportDisplayed, Is.False, "Bug 32343:UX - Read Only roles have write access on Batch Reporting");
            // Assert.False(BatchListActions.CopyBatchIntoNewDisplayed, "CopyBatchIntoNewDisplayed"); // TODO Bug?
        }

        // Settings - Company

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyCompanyGeneralHasNoWriteActions_TC28749()
        {
            DashboardPage.Load();
            NavBar.Company();
            Assert.True(CompanyTabBar.GeneralDisplayed);
            Assert.True(CompanyTabBar.BrokerListDisplayed);
            Assert.True(CompanyTabBar.ConfigureParticipantPortalDisplayed);

            CompanyActions.Load();
            Assert.False(CompanyActions.SaveDisplayed);
            Assert.False(CompanyActions.SaveAndExitDisplayed);
            Assert.True(CompanyActions.ExitWithoutSavingDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyCompanyBrokersHasNoWriteActions_TC28749()
        {
            CompanyBrokers.Load();
            Assert.False(CompanyBrokers.RemoveSelectedDisplayed);
            Assert.False(CompanyBrokers.AddBrokerDisplayed);
        }

        // Settings - Securities

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlySecurityListHasNoNewAction_TC28749()
        {
            DashboardPage.Load();
            NavBar.Securities();
            SecuritiesListActions.Load();
            Assert.False(SecuritiesListActions.NewSecurityDisplayed);
        }

        //[Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlySecurityDetailsTabsHaveNoWriteActions_TC28749()
        {
            new SecurityDetailGeneral(Driver, FixtureEntityBin.Security.Id, SecuredPage).Load();
            Assert.True(SecurityDetailsTabBar.GeneralDisplayed);
            Assert.True(SecurityDetailsTabBar.PricesDisplayed);
            Assert.True(SecurityDetailsTabBar.AuthorizedSharesDisplayed);
            Assert.True(SecurityDetailsTabBar.SplitsDisplayed);
            Assert.True(SecurityDetailsTabBar.BlackoutPeriodsDisplayed);

            SecurityDetailsActions.Load();
            Assert.False(SecurityDetailsActions.SaveDisplayed);
            Assert.False(SecurityDetailsActions.SaveAndExitDisplayed);
            Assert.True(SecurityDetailsActions.ExitWithoutSavingDisplayed);

            var tab2 = SecurityDetailsTabBar.OpenPrices();
            Assert.Throws<NoSuchElementException>(() => tab2.AddNew());
            Assert.Throws<NoSuchElementException>(() => tab2.DeleteSelected());

            var tab3 = SecurityDetailsTabBar.OpenAuthorizedShares();
            Assert.Throws<NoSuchElementException>(() => tab3.AddNew());

            var items = tab3.Items;
            if (items.Any())
            {
                Assert.Throws<NoSuchElementException>(() => items.First().ClickDelete());
            }

            var tab4 = SecurityDetailsTabBar.OpenSplits();
            Assert.Throws<NoSuchElementException>(() => tab4.RequestNew());

            var tab5 = SecurityDetailsTabBar.OpenBlackoutPeriods();
            tab5.Actions.Load();
            Assume.That(tab5.Actions.AddBlackoutPeriodDisplayed, Is.False, "Bug 35464:UX - Add and Delete Blackout Perdiod actions should be disabled for Read Only roles");
            Assume.That(tab5.Actions.DeleteSelectedDisplayed, Is.False, "Bug 35464:UX - Add and Delete Blackout Perdiod actions should be disabled for Read Only roles");
        }


        // Settings - Plan

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyPlansListNasNoWriteActions_TC28749()
        {
            PlansList.Load();
            PlansListActions.Load();
            Assert.False(PlansListActions.NewPlanDisplayed);
            Assert.False(PlansListActions.DeleteSelectedDisplayed);
            Assert.True(PlansListActions.ExportSelectedDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyPlanDetailsHasNoWriteActions_TC28749()
        {
            new PlanDetailsGeneral(Driver, FixtureEntityBin.Plan.Id, SecuredPage).Load();
            Assert.True(PlanDetailsTabBar.GeneralDisplayed);
            Assert.True(PlanDetailsTabBar.AccountingDisplayed);
            Assert.True(PlanDetailsTabBar.FMVDisplayed);
            Assert.True(PlanDetailsTabBar.RoundingDisplayed);
            Assert.True(PlanDetailsTabBar.DividendEquivalentsDisplayed);
            Assert.True(PlanDetailsTabBar.TransactionsDisplayed);
            Assert.True(PlanDetailsTabBar.TerminationDisplayed);

            PlanDetailsActions.Load();
            Assert.False(PlanDetailsActions.SaveDisplayed);
            Assert.False(PlanDetailsActions.SaveAndExitDisplayed);
            Assert.True(PlanDetailsActions.ExitWithoutSavingDisplayed);

            // Assert.Throws<NoSuchElementException>(() => tab1.ClickAddReserveShareButton()); // TODO Bug?

        }

        // Settings - Accounting

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyAccountingSetupHasNoWSaveChangesButton_TC28749()
        {
            DashboardPage.Load();
            var tab1 = NavBar.Accounting();
            Assert.True(AccountingTabBar.AccountingSetupDisplayed);
            Assert.True(AccountingTabBar.FiscalPeriodSetupDisplayed);
            Assert.True(AccountingTabBar.CorporateTaxEntitiesDisplayed);
            Assert.True(AccountingTabBar.ExpectedForfeituresDisplayed);
            Assert.True(AccountingTabBar.ValuationAssumptionsDisplayed);
            Assert.True(AccountingTabBar.PerformanceSettingsDisplayed);
            Assert.True(AccountingTabBar.ModelingDisplayed);

            Assert.Throws<NoSuchElementException>(() => tab1.SaveChanges());
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyAccountingFiscalPeriodSetupHasNoWriteActions_TC28749()
        {
            var page = FiscalPeriodSetup.Load();
            Assert.Throws<NoSuchElementException>(() => page.ClickAddNew());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelected());
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyAccountingCorporateTaxEntitiesHasNoWriteActions_TC28749()
        {
            var page = CorporateTaxEntities.Load();
            Assert.Throws<NoSuchElementException>(() => page.ClickAddNew());
            Assert.Throws<NoSuchElementException>(() => page.DeleteSelected());

            using (var modal = page.OpenTaxRatesForRow(0))
            {
                Assert.Throws<NoSuchElementException>(() => modal.AddNewClick());
                Assert.Throws<NoSuchElementException>(() => modal.DeleteSelectedClick());
            }
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyAccountingEstimatedForfeituresHasNoWriteActions_TC28749()
        {
            var page = EstimatedForfeitures.Load();
            Assert.Throws<NoSuchElementException>(() => page.ClickAddNew());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelected());

            //TODO check grid not editable
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyValuationAssumptionsHasNoAddOrDeleteButtons_TC28749()
        {
            var page = ValuationAssumptions.Load().ToggleAll();

            Assert.False(page.AddNewExpectedTermDisplayed, "AddNewExpectedTermDisplayed");
            Assert.False(page.DeleteSelectedExpectedTermDisplayed, "DeleteSelectedExpectedTermDisplayed");
            Assert.False(page.AddNewDividendYieldDisplayed, "AddNewDividendYieldDisplayed");
            Assert.False(page.DeleteSelectedDividendYieldDisplayed, "DeleteSelectedDividendYieldDisplayed");
            Assert.False(page.CalculateAddPeerGroupVolatilityDisplayed, "CalculateAddPeerGroupVolatilityDisplayed");
            Assert.False(page.DeleteSelectedVolatilityRateDisplayed, "DeleteSelectedVolatilityRateDisplayed");
            Assert.False(page.CalculateAddPeerGroupVolatilityDisplayed, "CalculateAddPeerGroupVolatilityDisplayed");
            Assert.False(page.DeleteSelectedPeerGroupVolatilityDisplayed, "DeleteSelectedPeerGroupVolatilityDisplayed");

            Assert.Throws<NoSuchElementException>(() => page.ClickAddNewExpectedTerm());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelectedExpectedTerm());

            Assert.Throws<NoSuchElementException>(() => page.AddNewDividendYield());
            Assert.Throws<NoSuchElementException>(() => page.DeleteSelectedDividendYield());

            Assert.Throws<NoSuchElementException>(() => page.ClickCalculateAddPeerGroupVolatility());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelectedVolatilityRate());

            Assert.Throws<NoSuchElementException>(() => page.ClickAddPeerGroupProfileTicker());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelectedTickers());

            Assert.Throws<NoSuchElementException>(() => page.ClickCalculateAddPeerGroupVolatility());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelectedPeerGroupVolatility());
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyPerformanceSettingsHasNoAddOrDeleteButtons_TC28749()
        {
            var page = PerformanceSettings.Load().ExpandAll();

            Assert.False(page.AddNewExpectedVestFactorDisplayed, "AddNewExpectedVestFactorDisplayed");
            Assert.False(page.DeleteSelectedExpectedVestFactorDisplayed, "DeleteSelectedExpectedVestFactorDisplayed");
            Assert.False(page.AddNewEpsPerformaceFactorDisplayed, "AddNewEpsPerformaceFactorDisplayed");
            Assert.False(page.DeleteSelectedPerformaceFactorDisplayed, "DeleteSelectedPerformaceFactorDisplayed");
            Assert.False(page.AddNewPerformanceFlagDisplayed, "AddNewPerformanceFlagDisplayed");
            Assert.False(page.DeleteSelectedPerformanceFlagDisplayed, "DeleteSelectedPerformanceFlagDisplayed");

            Assert.Throws<NoSuchElementException>(() => page.ClickAddNewExpectedVestFactor());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelectedExpectedVestFactor());

            Assert.Throws<NoSuchElementException>(() => page.ClickAddNewEpsPerformanceFactor());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelectedPerformanceFactor());

            Assert.Throws<NoSuchElementException>(() => page.ClickAddNewPerformanceFlag());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelectedPerformanceFlag());
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyOpenModelingTab_TC28749()
        {
            DashboardPage.Load();
            NavBar.Accounting();
            AccountingTabBar.OpenModeling();
        }

        // Settings - Utilities

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyUtilitiesUserAccountsListHasNoWriteActions_TC28749()
        {
            DashboardPage.Load();
            NavBar.Utilities();
            Assert.True(UtilitiesTabBar.UserAccountsDisplayed);
            Assert.True(UtilitiesTabBar.LookupTablesDisplayed);
            Assert.True(UtilitiesTabBar.TaxItemsDisplayed);
            Assert.True(UtilitiesTabBar.VestingTemplatesDisplayed);
            Assert.True(UtilitiesTabBar.PerformanceCyclesDisplayed);
            Assert.True(UtilitiesTabBar.ImporterTemplatesDisplayed);

            UserAccountsListActions.Load();
            Assert.False(UserAccountsListActions.UnlockAccountsDisplayed);
            Assert.False(UserAccountsListActions.LockAccountsDisplayed);
            Assert.False(UserAccountsListActions.ResetPasswordsDisplayed);
            Assert.False(UserAccountsListActions.RevertSsoToStandardLoginDisplayed);
            Assert.False(UserAccountsListActions.SendNotificationDisplayed);
            Assert.True(UserAccountsListActions.ExportSelectedDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyUtilitiesLookupTablesHasNoWriteActions_TC28749()
        {
            LookupTables.Load();
            LookupTablesActions.Load();
            Assert.False(LookupTablesActions.NewLookupDisplayed);
            // Assert.False(LookupTablesActions.NewLookupDisplayed); //TODO bug?
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyUtilitiesTaxItemsHasNoWriteActions_TC28749()
        {
            TaxItemsList.Load();
            TaxItemsListActions.Load();
            Assert.False(TaxItemsListActions.CreateNewDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyUtilitiesVestingSchedulesHasNoWriteActions_TC28749()
        {
            VestingTemplatesList.Load();
            VestingTemplatesListActions.Load();
            Assert.False(VestingTemplatesListActions.NewVestingTemplateDisplayed);
            Assert.False(VestingTemplatesListActions.DeleteSelectedDisplayed);
            Assert.True(VestingTemplatesListActions.ExportSelectedDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyUtilitiesPerformanceCyclesHasNoWriteActions_TC28749()
        {
            PerformanceCyclesList.Load();
            PerformanceCyclesListActions.Load();
            Assert.False(PerformanceCyclesListActions.NewScheduleDisplayed);
            Assert.False(PerformanceCyclesListActions.DeleteSelectedDisplayed);
            Assert.True(PerformanceCyclesListActions.ExportSelectedDisplayed);
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleSoaParticipantROReadOnlyLoadImiporterTemplates_TC28749()
        {
            ImporterTemplatesPage.Load();
        }
    }
}