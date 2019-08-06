using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Securities;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    public class StockOptionAdminRO : BaseDiabloTest
    {
        public StockOptionAdminRO()
            : base(LoginRole.StockOptionAdmin, false)
        {
        }

        // Participant

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROParticipantsListHasNoWriteActions_TC28546()
        {
            DashboardPage.Load();
            NavBar.Participants();
            ParticipantsListActions.Load();
            Assert.False(ParticipantsListActions.NewParticipantDisplayed, "ParticipantsListActions.NewParticipantDisplayed");
            Assert.False(ParticipantsListActions.BulkEditDisplayed, "ParticipantsListActions.BulkEditDisplayed");
            Assert.False(ParticipantsListActions.NewGrantDisplayed, "ParticipantsListActions.NewGrantDisplayed");
            Assert.True(ParticipantsListActions.ViewTransactionsDisplayed, "ParticipantsListActions.ViewTransactionsDisplayed");
            Assert.False(ParticipantsListActions.DeleteSelectedDisplayed, "ParticipantsListActions.DeleteSelectedDisplayed");
            Assert.True(ParticipantsListActions.ViewGrantsDisplayed, "ParticipantsListActions.ViewGrantsDisplayed");
            Assert.True(ParticipantsListActions.ExportSelectedDisplayed, "ParticipantsListActions.ExportSelectedDisplayed");
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROParticipantDetailsHasNoWriteActions_TC28546()
        {
            new ParticipantDetailsProfile(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
            Assert.True(ParticipantDetailsTabBar.ProfileDisplayed);
            Assert.True(ParticipantDetailsTabBar.EmploymentDisplayed);
            Assert.True(ParticipantDetailsTabBar.ContactDisplayed);
            Assert.True(ParticipantDetailsTabBar.TaxWithholdingDisplayed);
            Assert.True(ParticipantDetailsTabBar.CompensationDisplayed);

            ParticipantDetailsActions.Load();
            Assert.False(ParticipantDetailsActions.SaveDisplayed, "ParticipantDetailsActions.SaveDisplayed");
            Assert.False(ParticipantDetailsActions.SaveAndExitDisplayed, "ParticipantDetailsActions.SaveAndExitDisplayed");
            Assert.True(ParticipantDetailsActions.ExitWithoutSavingDisplayed, "ParticipantDetailsActions.ExitWithoutSavingDisplayed");
            Assert.True(ParticipantDetailsActions.ViewGrantsDisplayed, "ParticipantDetailsActions.ViewGrantsDisplayed");
            Assert.True(ParticipantDetailsActions.ViewTransactionsDisplayed, "ParticipantDetailsActions.ViewTransactionsDisplayed");

            var tax = ParticipantDetailsTabBar.OpenTax();
            Assert.Throws<NoSuchElementException>(() => tax.Add());

            var comp = ParticipantDetailsTabBar.OpenCompensation();
            Assert.Throws<NoSuchElementException>(() => comp.Set());
        }

        // Grants

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROGrantsListHasNoWriteActions_TC28546()
        {
            DashboardPage.Load();
            NavBar.Grants();
            GrantsListActions.Load();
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
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROGrantDetailsHasNoWriteActions_TC28546()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, awardDate: DateTime.Today);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetails = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            grantDetails.Load();
            Assert.True(GrantDetailsTabBar.ProfileDisplayed, "GrantDetailsTabBar.ProfileDisplayed");
            Assert.True(GrantDetailsTabBar.VestingScheduleDisplayed, "GrantDetailsTabBar.VestingScheduleDisplayed");
            Assert.True(GrantDetailsTabBar.OverridesDisplayed, "GrantDetailsTabBar.OverridesDisplayed");
            Assert.True(GrantDetailsTabBar.TransactionsDisplayed, "GrantDetailsTabBar.TransactionsDisplayed");
            Assert.True(GrantDetailsTabBar.CancellationsDisplayed, "GrantDetailsTabBar.CancellationsDisplayed");

            GrantDetailsActions.Load();
            Assert.False(GrantDetailsActions.SaveDisplayed, "GrantDetailsActions.SaveDisplayed");
            Assert.False(GrantDetailsActions.SaveAndExitDisplayed, "GrantDetailsActions.SaveAndExitDisplayed");
            Assert.True(GrantDetailsActions.ExitWithoutSavingDisplayed, "GrantDetailsActions.ExitWithoutSavingDisplayed");
            Assert.False(GrantDetailsActions.NewOptionExerciseDisplayed, "GrantDetailsActions.NewOptionExerciseDisplayed");
            Assert.False(GrantDetailsActions.NewRsEventDisplayed, "GrantDetailsActions.NewRsEventDisplayed");
            Assert.False(GrantDetailsActions.NewPerformanceEventDisplayed, "GrantDetailsActions.NewPerformanceEventDisplayed");
            Assert.True(GrantDetailsActions.ViewParticipantRecordDisplayed, "GrantDetailsActions.ViewParticipantRecordDisplayed");
            Assert.True(GrantDetailsActions.ViewGrantPackageDisplayed, "GrantDetailsActions.ViewGrantPackageDisplayed");
            Assert.False(GrantDetailsActions.CancelOrReplaceGrantDisplayed, "GrantDetailsActions.CancelOrReplaceGrantDisplayed");
            Assert.False(GrantDetailsActions.Iso422AdjustmentDisplayed, "GrantDetailsActions.Iso422AdjustmentDisplayed");
        }

        // Transactions

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROEquityTransactionsListHasNoWriteActions_TC28546()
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

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminRORsEventDetailsHasNoSaveActions_TC28546()
        {
            var transactionDetails = new TransactionDetails(Driver, FixtureEntityBin.RsaRsEvent.Id, TransactionDetails.TransactionDetailsType.RSEvent, SecuredPage).Load();
            transactionDetails.Actions.Load();
            Assert.False(transactionDetails.Actions.SaveDisplayed);
            Assert.False(transactionDetails.Actions.SaveAndExitDisplayed);
        }

        /*
        [Test]
        public void ExerciseDetailsHasNoSaveActions_TC28750()
        {
            // TODO
        }
        */

        // Security Transaction

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROSecurityTransactionListHasNoWriteActions_TC28546()
        {
            SecurityTransactionsList.Load();
            SecurityTransactionsListActions.Load();
            Assert.False(SecurityTransactionsListActions.NewSecurityIssuanceDisplayed);
            Assert.False(SecurityTransactionsListActions.RepurchaseSelectedSharesDisplayed);
            Assert.False(SecurityTransactionsListActions.TransferSelectedSharesDisplayed);
            Assert.False(SecurityTransactionsListActions.CancelSelectedDisplayed);
            Assert.False(SecurityTransactionsListActions.DeleteSelectedDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROSecurityTransactionDetailsHasNoWriteActions_TC28546()
        {
            new SecurityTransactionDetails(Driver, FixtureEntityBin.SecurityTransaction.Id, SecuredPage).Load();
            SecurityTransactionDetailsActions.Load();
            Assert.False(SecurityTransactionDetailsActions.SaveDisplayed);
            Assert.False(SecurityTransactionDetailsActions.SaveAndExitDisplayed);
            Assert.True(SecurityTransactionDetailsActions.ExitWithoutSavingDisplayed);
        }

        // Warrants

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROWarrantsListHasNoWriteActions_TC28546()
        {
            Warrants.Load();
            WarrantsListActions.Load();
            Assert.False(WarrantsListActions.NewWarrantDisplayed);
            Assert.False(WarrantsListActions.DeleteSelectedDisplayed);
            Assert.True(WarrantsListActions.ExportSelectedDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROWarrantDetailsHasNoWriteActions_TC28546()
        {
            new WarrantDetails(Driver, FixtureEntityBin.Warrant.Id, SecuredPage).Load();
            WarrantDetailsActions.Load();
            Assert.False(WarrantDetailsActions.SaveDisplayed);
            Assert.False(WarrantDetailsActions.SaveAndExitDisplayed);
            Assert.False(WarrantDetailsActions.ExerciseWarrantDisplayed);
            Assert.True(WarrantDetailsActions.ExitWithoutSavingDisplayed);
        }

        // DividendsAndDEUs

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminRODividendsAndDEUsHasNoWriteActions_TC28546()
        {
            DividendsAndDeusSummary.Load();
            Assert.True(DividendsAndDeusTabBar.SummaryDisplayed);
            Assert.True(DividendsAndDeusTabBar.DetailDisplayed);

            DividendsAndDeusSummaryActions.Load();
            Assert.False(DividendsAndDeusSummaryActions.AddNewRecordDatePaymentDisplayed);
            Assert.False(DividendsAndDeusSummaryActions.DeleteSelectedDisplayed);
        }

        // Status

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROStatusExerciseApprovalsHasNoWriteActions_TC28546()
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

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROStatusUploadStatusHasNoWriteActions_TC28546()
        {
            UploadStatus.Load();
            UploadStatusActions.Load();
            Assert.False(UploadStatusActions.DeleteSelectedDisplayed);
            Assert.True(UploadStatusActions.ExportSelectedDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROStatusSection16EventLogHasNoWriteActions_TC28546()
        {
            Section16EventLog.Load();
            Section16EventLogActions.Load();
            Assert.False(Section16EventLogActions.DeleteSelectedDisplayed);
            Assert.False(Section16EventLogActions.UpdateFilingForSelectedDisplayed);
            Assert.True(Section16EventLogActions.ExportSelectedDisplayed);
        }

        // Communications

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROCommunicationsDocumentLibraryHasNoWriteActions_TC28546()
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

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROCommunicationsNotificationCenterHasNoWriteActions_TC28546()
        {
            NotificationsDashboard.Load();
            Assert.False(NotificationsDashboard.SaveDisplayed);

            // TODO CustomNotification tab and actions https://qaintman.easiadmin.com/EM/Administration/Communication/Index#/NotificationCenter/CustomNotifications
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROCommunicationsOgcHasNoWriteActions_TC28546()
        {
            OnlineGrantCommunications.Load();
            OnlineGrantCommunicationsActions.Load();
            Assert.False(OnlineGrantCommunicationsActions.NewDocumentDisplayed);
            Assert.False(OnlineGrantCommunicationsActions.ReleaseGrantsInPackageForViewingDisplayed);
            Assert.False(OnlineGrantCommunicationsActions.UnreleaseAllGrantsInPackageDisplayed);
            Assert.True(OnlineGrantCommunicationsActions.SendNotificationToNotAcceptedDisplayed);
        }

        // Reports

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROBatchReportsListHasNoWriteActions_TC28546()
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

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROCompanyGeneralHasNoWriteActions_TC28546()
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

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROCompanyBrokersHasNoWriteActions_TC28546()
        {
            CompanyBrokers.Load();
            Assert.False(CompanyBrokers.RemoveSelectedDisplayed);
            Assert.False(CompanyBrokers.AddBrokerDisplayed);
        }

        // Settings - Securities

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROSecurityListHasNoNewAction_TC28546()
        {
            DashboardPage.Load();
            NavBar.Securities();
            SecuritiesListActions.Load();
            Assert.False(SecuritiesListActions.NewSecurityDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROSecurityDetailsTabsHaveNoWriteActions_TC28546()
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
            Assert.Throws<NoSuchElementException>(() => tab5.AddNew());
        }

        // Settings - Plan

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROPlansListNasNoWriteActions_TC28546()
        {
            PlansList.Load();
            PlansListActions.Load();
            Assert.False(PlansListActions.NewPlanDisplayed);
            Assert.False(PlansListActions.DeleteSelectedDisplayed);
            Assert.True(PlansListActions.ExportSelectedDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROPlanDetailsHasNoWriteActions_TC28546()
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

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROAccountingSetupHasNoWSaveChangesButton_TC28546()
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

        // Settings - Utilities

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROAccountingFiscalPeriodSetupHasNoWriteActions_TC28546()
        {
            var page = FiscalPeriodSetup.Load();
            Assert.Throws<NoSuchElementException>(() => page.ClickAddNew());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelected());
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROAccountingCorporateTaxEntitiesHasNoWriteActions_TC28546()
        {
            var page = CorporateTaxEntities.Load();
            Assert.Throws<NoSuchElementException>(() => page.ClickAddNew());
            Assert.Throws<NoSuchElementException>(() => page.DeleteSelected());

            var modal = page.OpenTaxRatesForRow(0);
            Assert.Throws<NoSuchElementException>(() => modal.AddNewClick());
            Assert.Throws<NoSuchElementException>(() => modal.DeleteSelectedClick());
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROAccountingEstimatedForfeituresHasNoWriteActions_TC28546()
        {
            var page = EstimatedForfeitures.Load();
            Assert.Throws<NoSuchElementException>(() => page.ClickAddNew());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelected());

            //TODO check grid not editable
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROValuationAssumptionsHasNoAddOrDeleteButtons_TC28546()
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

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROPerformanceSettingsHasNoAddOrDeleteButtons_TC28546()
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


        // Settings - Utilities

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROUtilitiesUserAccountsListHasNoWriteActions_TC28546()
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

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROUtilitiesLookupTablesHasNoWriteActions_TC28546()
        {
            LookupTables.Load();
            LookupTablesActions.Load();
            Assert.False(LookupTablesActions.NewLookupDisplayed);
            // Assert.False(LookupTablesActions.NewLookupDisplayed); //TODO bug?
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROUtilitiesTaxItemsHasNoWriteActions_TC28546()
        {
            TaxItemsList.Load();
            TaxItemsListActions.Load();
            Assert.False(TaxItemsListActions.CreateNewDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROUtilitiesVestingSchedulesHasNoWriteActions_TC28546()
        {
            VestingTemplatesList.Load();
            VestingTemplatesListActions.Load();
            Assert.False(VestingTemplatesListActions.NewVestingTemplateDisplayed);
            Assert.False(VestingTemplatesListActions.DeleteSelectedDisplayed);
            Assert.True(VestingTemplatesListActions.ExportSelectedDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROUtilitiesPerformanceCyclesHasNoWriteActions_TC28546()
        {
            PerformanceCyclesList.Load();
            PerformanceCyclesListActions.Load();
            Assert.False(PerformanceCyclesListActions.NewScheduleDisplayed);
            Assert.False(PerformanceCyclesListActions.DeleteSelectedDisplayed);
            Assert.True(PerformanceCyclesListActions.ExportSelectedDisplayed);
        }



        // ------ -- - - -

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROOpenBatchReporting_TC30509()
        {
            BatchList.Load();
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROClassicExperienceOptionExists_TC30509()
        {
            DashboardPage.Load();
            NavBar.ExpandUser();
            Assert.True(NavBar.GoToLegacyDisplayed, "GoToLegacyDisplayed");
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROCannotAddOrChangePeerGroupItem_TC28546()
        {
            ValuationAssumptions.Load().ExpandAll();
            Assert.False(ValuationAssumptions.AddPeerGroupProfileTickerDisplayed, "AddPeerGroupProfileTickerDisplayed");

            bool gridHasTicker = ValuationAssumptions.PeerGroupProfileGrid.GetData().Select("Ticker <> ''").Any();
            if (!gridHasTicker)
            {
                var ticker = new PeerGroupCalcTicker()
                {
                    TickerSymbol = "DIS",
                    StockExchange = "find"
                };
                ApiClient.AddProfileTicker(ticker);
                ValuationAssumptions.Reload().ExpandAll();
            }

            Assert.False(ValuationAssumptions.PeerGroupProfileGrid.IsEditable("Weighting Percent", 0), "Weighting Percent is editable");
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminROCannotChangeBlackoutPeriod_TC28546()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var blackoutPeriod = SecurityFactory.CreateBlackoutPeriod(GetNextName(), DateTime.Today.AddMonths(3), DateTime.Today.AddMonths(6));
            ApiClient.CreateBlackout(security.Id, blackoutPeriod);

            SecuritiesList.Reload();
            SecuritiesList.Open(security.SecurityName);
            var blackoutPeriodsPage = SecurityDetailsTabBar.OpenBlackoutPeriods();
            Assert.That(blackoutPeriodsPage.Grid.Count, Is.Not.Zero);
            var blackoutGroupDialog = blackoutPeriodsPage.Open(0);
            blackoutGroupDialog.AllEquityHolders.Deselect();
            blackoutGroupDialog.Officers.Select();
            Assert.That(blackoutGroupDialog.IsSaveAndCloseButtonDisplayed, Is.False, "blackoutGroupDialog.IsSaveAndCloseButtonDisplayed");
        }

        [Test]
        [Priority(1)]
        public void RoleStockOptionAdminReadOnlyAddNewBatch_TC32410()
        {
            var name = GetNextName();
            var reports = new[] { ReportsEnum.AwardDetail, ReportsEnum.ParticipantSummary };

            NewBatchReport.Load();
            NewBatchReport.EnterBatchName(name);
            NewBatchReport.AppendJobInName.Select();

            try
            {
                var details = NewBatchReport.Save();

                foreach (var report in reports)
                {
                    var reportName = report.Title();
                    details.Grid.FilterBy(BatchDetails.Column.ReportName, reportName);
                    details.Grid.SelectWhere(reportName, BatchDetails.Column.ReportName);
                }
                BatchDetailsActions.AddSelected();

                BatchList.Load();
                BatchList.FilterByBatchName(name);
                Assert.That(BatchList.Grid.Count, Is.EqualTo(1));
            }
            finally
            {
                var batchReport = ApiClient.GetBatchReports().Where(x => x.BatchName == name);
                if (batchReport.Any())
                {
                    ApiClient.DeleteBatchReport(batchReport.Single().Id).CheckSuccess();
                }
            }
        }
    }
}
