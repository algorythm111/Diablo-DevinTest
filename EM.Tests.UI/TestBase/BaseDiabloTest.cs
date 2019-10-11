using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Communication;
using EM.Tests.UI.Model.Diablo.Administration.Communication.DocumentLibrary;
using EM.Tests.UI.Model.Diablo.Administration.Communication.OGC;
using EM.Tests.UI.Model.Diablo.Administration.EsppDispositions;
using EM.Tests.UI.Model.Diablo.Administration.EsppNotifications;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Grants.NewGrant;
using EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods;
using EM.Tests.UI.Model.Diablo.Administration.Participants;
using EM.Tests.UI.Model.Diablo.Administration.Participants.NewParticipant;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Status;
using EM.Tests.UI.Model.Diablo.Administration.Status.BrokerIntegration;
using EM.Tests.UI.Model.Diablo.Administration.Status.EsppIntegration;
using EM.Tests.UI.Model.Diablo.Administration.Status.Orders;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.Model.Diablo.Reports;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.Settings;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
using EM.Tests.UI.Model.Diablo.Settings.Company;
using EM.Tests.UI.Model.Diablo.Settings.EsppLookups;
using EM.Tests.UI.Model.Diablo.Settings.Plans;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.Settings.Securities;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.Model.Diablo.Settings.Utilities;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.ImporterTemplates;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.LookupTables;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.PerformanceCycles;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.UserAccounts;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.VestingTemplates;
using EM.Tests.UI.Model.Diablo.SharedPages;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Enums;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Diablo.Administration.Communication.NotificationCenter;
using EM.Tests.UI.Model.Diablo.Settings.DashboardEditor;

namespace EM.Tests.UI.TestBase
{
    /// <summary>
    /// Manages Diablo page objects. Normally, inherit your test fixture from this class.
    /// </summary>
    public abstract class BaseDiabloTest : BaseWebDriverTest
    {
        protected readonly string Username;
        protected readonly string Password;
        protected readonly LoginRole Role;
        protected readonly string CompanyName;

        // Login, dashboard and top navigation
        public LoginPage LoginPage { get; private set; }
        public SecuredPage SecuredPage { get; private set; }
        public DashboardPage DashboardPage { get; private set; }
        public NavBar NavBar { get; private set; }
        public SearchBar SearchBar { get; private set; }

        // Participants
        public ParticipantsList ParticipantsList { get; private set; }
        public ParticipantsListActions ParticipantsListActions { get; private set; }
        public ParticipantDetailsActions ParticipantDetailsActions { get; private set; }
        public ParticipantDetailsTabBar ParticipantDetailsTabBar { get; private set; }
        public NewParticipantProfile NewParticipantProfile { get; private set; }
        public NewParticipantEmployment NewParticipantEmployment { get; private set; }
        public NewParticipantActions NewParticipantActions { get; private set; }
        public NewParticipantTabBar NewParticipantTabBar { get; private set; }

        // Grants
        public GrantsList GrantsList { get; private set; }
        public GrantsListActions GrantsListActions { get; private set; }
        public GrantDetailsActions GrantDetailsActions { get; private set; }
        public GrantDetailsTabBar GrantDetailsTabBar { get; private set; }
        public NewGrantParticipant NewGrantParticipant { get; private set; }
        public VestingScheduleMaintenanceActions VestingScheduleMaintenanceActions { get; private set; }
        public ProcessRsEventsPage ProcessRsEventsPage { get; private set; }
        public ProcessPerformanceEvents ProcessPerformanceEvents { get; private set; }

        // Transactions
        public EquityTransactionsList EquityTransactionsList { get; private set; }
        public EquityTransactionsActions EquityTransactionsActions { get; private set; }
        public NewOptionExercisePage NewOptionExercisePage { get; private set; }
        public TransactionsTabBar TransactionsTabBar { get; private set; }
        public TransactionDetailsTabBar TransactionDetailsTabBar { get; private set; }

        public SecurityTransactionsList SecurityTransactionsList { get; private set; }
        public SecurityTransactionsListActions SecurityTransactionsListActions { get; private set; }
        public SecurityTransactionDetailsActions SecurityTransactionDetailsActions { get; private set; }
        public SecurityTransactionsRepurchaseSharesActions SecurityTransactionsRepurchaseSharesActions { get; private set; }
        public NewSecurityTransactionOwner NewSecurityTransactionOwner { get; private set; }
        public NewSecurityTransactionActions NewSecurityTransactionActions { get; private set; }
        public NewSecurityTransactionTabBar NewSecurityTransactionTabBar { get; private set; }

        public SeedCapitalTransactionsList SeedCapitalTransactionsList { get; private set; }
        public NewSeedCapitalIssuanceParticipant NewSeedCapitalIssuanceParticipant { get; private set; }

        public Warrants Warrants { get; private set; }
        public WarrantsListActions WarrantsListActions { get; private set; }
        public WarrantDetailsActions WarrantDetailsActions { get; private set; }
        public NewWarrantSelectSecurityOwner NewWarrant { get; private set; }
        public NewWarrantActions NewWarrantActions { get; private set; }

        public DividendsAndDeusTabBar DividendsAndDeusTabBar { get; private set; }
        public DividendsAndDeusSummary DividendsAndDeusSummary { get; private set; }
        public DividendsAndDeusSummaryActions DividendsAndDeusSummaryActions { get; private set; }
        public DividendsAndDeusDetail DividendsAndDeusDetail { get; private set; }
        public NewDividend NewDividend { get; private set; }
        public NewDividendActions NewDividendActions { get; private set; }
        public NewDividendPreviewActions NewDividendPreviewActions { get; private set; }

        public BankingCycleEvents BankingCycleEvents { get; private set; }
        public BankingCycleEventsActions BankingCycleEventsActions { get; private set; }
        public PnqVestingEvents PnqVestingEvents { get; private set; }

        public ProcessEventsActions ProcessEventsActions { get; private set; }

        public LongShares LongShares { get; private set; }
        public LongSharesActions LongSharesActions { get; private set; }

        // Status
        public StatusTabBar StatusTabBar { get; private set; }
        public ExerciseApprovals ExerciseApprovals { get; private set; }
        public ExerciseApprovalsActions ExerciseApprovalsActions { get; private set; }
        public UploadStatus UploadStatus { get; private set; }
        public UploadStatusActions UploadStatusActions { get; private set; }
        public Section16EventLog Section16EventLog { get; private set; }
        public Section16EventLogActions Section16EventLogActions { get; private set; }
        public BrokerIntegrationList BrokerIntegrationList { get; private set; }
        public Orders Orders { get; private set; }

        // Communications
        public DocumentLibrary DocumentLibrary { get; private set; }
        public DocumentLibraryActions DocumentLibraryActions { get; private set; }
        public DocumentDetails NewDocument { get; private set; }
        public NotificationsDashboard NotificationsDashboard { get; private set; }
        public CustomNotifications CustomNotifications { get; private set; }
        public NotificationCenterTabBar NotificationCenterTabBar { get; private set; }
        public OnlineGrantCommunications OnlineGrantCommunications { get; private set; }
        public OnlineGrantCommunicationsActions OnlineGrantCommunicationsActions { get; private set; }
        public CommunicationsTabBar CommunicationsTabBar { get; private set; }
        public ActivationNotifications ActivationNotifications { get; private set; }
        public NotificationStatus NotificationStatus { get; set; }

        // Reports
        public ReportsList ReportsList { get; private set; }
        public ReportLaunchActions ReportLaunchActions { get; private set; }

        // Batch Reporting
        public BatchReportsTabBar BatchReportsTabBar { get; private set; }
        public BatchList BatchList { get; private set; }
        public BatchListActions BatchListActions { get; private set; }
        public BatchQueue BatchQueue { get; private set; }
        public BatchQueueActions BatchQueueActions { get; private set; }
        public BatchDetails NewBatchReport { get; private set; }
        public BatchDetailsActions BatchDetailsActions { get; private set; }

        // Company
        public CompanyTabBar CompanyTabBar { get; private set; }
        public CompanyGeneral CompanyGeneral { get; private set; }
        public CompanyBrokers CompanyBrokers { get; private set; }
        public CompanyConfigurePortal CompanyConfigurePortal { get; private set; }
        public CompanyActions CompanyActions { get; private set; }

        // Securities
        public SecuritiesList SecuritiesList { get; private set; }
        public SecuritiesListActions SecuritiesListActions { get; private set; }
        public SecurityDetailGeneral NewSecurity { get; private set; }
        public SecurityDetailsActions SecurityDetailsActions { get; private set; }
        public SecurityDetailsTabBar SecurityDetailsTabBar { get; private set; }

        // Plans
        public PlansList PlansList { get; private set; }
        public PlansListActions PlansListActions { get; private set; }
        public PlanDetailsTabBar PlanDetailsTabBar { get; private set; }
        public PlanDetailsGeneral NewPlanGeneral { get; private set; }
        public PlanDetailsActions PlanDetailsActions { get; private set; }

        // Accounting
        public AccountingTabBar AccountingTabBar { get; private set; }
        public AccountingSetup AccountingSetup { get; private set; }
        public FiscalPeriodSetup FiscalPeriodSetup { get; private set; }
        public CorporateTaxEntities CorporateTaxEntities { get; private set; }
        public EstimatedForfeitures EstimatedForfeitures { get; private set; }
        public ValuationAssumptions ValuationAssumptions { get; private set; }
        public PerformanceSettings PerformanceSettings { get; private set; }
        public AccountingModeling AccountingModeling { get; private set; }

        // Utilities
        public UtilitiesTabBar UtilitiesTabBar { get; private set; }
        public UserAccountsList UserAccountsList { get; private set; }
        public UserAccountsListActions UserAccountsListActions { get; private set; }

        public LookupTablesList LookupTables { get; private set; }
        public LookupDetails NewLookup { get; private set; }
        public LookupTablesActions LookupTablesActions { get; private set; }
        public LookupDetailsActions LookupDetailsActions { get; private set; }

        public TaxItemsList TaxItemsList { get; private set; }
        public TaxItemsListActions TaxItemsListActions { get; private set; }
        public TaxItemDetailsActions TaxItemDetailsActions { get; private set; }
        public TaxItemDetail NewTaxItem { get; private set; }
        public TaxItemTransactions TaxItemTransactions { get; private set; }

        public VestingTemplatesList VestingTemplatesList { get; private set; }
        public VestingTemplatesListActions VestingTemplatesListActions { get; private set; }
        public VestingTemplateDetails NewVestingTemplate { get; private set; }
        public VestingTemplateDetailsActions VestingTemplateDetailsActions { get; private set; }

        public PerformanceCyclesList PerformanceCyclesList { get; private set; }
        public PerformanceCyclesListActions PerformanceCyclesListActions { get; private set; }
        public NewPerformanceCycle NewPerformanceCycle { get; private set; }
        public NewPerformanceCycleActions NewPerformanceCycleActions { get; private set; }
        public PerformanceCycleDetailsActions PerformanceCycleDetailsActions { get; private set; }

        public ImporterTemplatesPage ImporterTemplatesPage { get; private set; }

        public DashboardEditorMessagesEditor DashboardEditorMessagesEditor { get; private set; }
        public DashboardEditorImagesEditor DashboardEditorImagesEditor { get; private set; }

        // ESPP Status
        public EsppIntegrations EsppIntegrations { get; private set; }

        // ESPP Dispositions
        public EsppDispositionsDetail NewEsppDisposition { get; private set; }

        // ESPP Notification Center
        public EsppNotificationCenterTabBar EsppNotificationCenterTabBar { get; private set; }
        public EsppNotificationCenterProfile EsppNotificationCenterProfile { get; private set; }
        public EsppNotificationCenterAdministration EsppNotificationCenterAdministration { get; private set; }
        public EsppNotificationCenterHistory EsppNotificationCenterHistory { get; private set; }

        // ESPP Offering Periods
        public OfferingPeriodsList OfferingPeriodsList { get; private set; }
        public OfferingPeriodsDetailsProfile NewOfferingPeriodProfile { get; private set; }
        public OfferingPeriodDetailsTabBar OfferingPeriodDetailsTabBar { get; private set; }

        // ESPP Settings
        public EsppPlansList EsppPlansList { get; private set; }
        public EsppPlanDetailTabBar EsppPlanDetailTabBar { get; private set; }
        public EsppPlanDetailProfile NewEsppPlanProfile { get; private set; }
        public EsppPlanDetailElectionSettings NewEsppPlanElectionSettings { get; private set; }

        public EsppSalaries EsppSalaries { get; private set; }
        public EsppSalariesDetail NewSalary { get; private set; }
        public EsppForfeiturePercentageList EsppForfeiturePercentageList { get; private set; }
        public EsppValuationAssumptions EsppValuationAssumptions { get; private set; }
        public EsppLookups EsppLookups { get; private set; }
        public EsppParticipantPortal EsppParticipantPortal { get; private set; }

        // Managers
        public ReportsManager ReportsManager { get; private set; }

        protected SecuredPage.LoginType LoginType { get; private set; }

        // this is needed unless WebDriver issue is fixed: https://github.com/SeleniumHQ/selenium/pull/4029
        private static object thisLock = new object();

        protected BaseDiabloTest()
                : this(null, true, null, EnvironmentManager.Instance.CompanyId) { }


        protected BaseDiabloTest(LoginRole role, bool writeAccess)
            : this(role, writeAccess, EnvironmentManager.Instance.Company, EnvironmentManager.Instance.CompanyId) { }

        /// <summary>
        /// Base Diablo UI Test
        /// </summary>
        protected BaseDiabloTest(LoginRole? role, bool writeAccess, string companyName, int companyId)
            : base(companyId)
        {
            Username = writeAccess ? EnvironmentManager.Instance.MultipleRolesRW.Name : EnvironmentManager.Instance.MultipleRolesRO.Name;
            Password = writeAccess ? EnvironmentManager.Instance.MultipleRolesRW.Password : EnvironmentManager.Instance.MultipleRolesRO.Password;
            Role = role ?? LoginRole.StockOptionAdmin;
            CompanyName = companyName ?? EnvironmentManager.Instance.Company;
        }

        protected BaseDiabloTest(LoginRole? role, bool writeAccess, TemporaryCompany temporaryCompany)
            : base(temporaryCompany)
        {
            Username = writeAccess ? EnvironmentManager.Instance.MultipleRolesRW.Name : EnvironmentManager.Instance.MultipleRolesRO.Name;
            Password = writeAccess ? EnvironmentManager.Instance.MultipleRolesRW.Password : EnvironmentManager.Instance.MultipleRolesRO.Password;
            Role = role ?? LoginRole.StockOptionAdmin;
            CompanyName = temporaryCompany.CompanyName;
        }

        protected BaseDiabloTest(TestingEnvironmentUser user, LoginRole role, string companyName = null, int companyId = 0)
            : base(companyId > 0 ? companyId : EnvironmentManager.Instance.CompanyId)
        {
            Username = user.Name;
            Password = user.Password;
            Role = role;
            CompanyName = companyName ?? EnvironmentManager.Instance.Company;
        }

        private SecuredPage.LoginType GetLoginType(int rolesCount, int companyCount, Version Version)
        {
            SecuredPage.LoginType loginType;
            //if (Version > new Version(17, 8, 0, 28))
            {
                if (rolesCount == 1 && companyCount == 1)
                    loginType = SecuredPage.LoginType.SingleRoleSingleCompany;
                else if (rolesCount > 1 && companyCount == 0)
                    loginType = SecuredPage.LoginType.MultiRoleNoCompany;
                else if (rolesCount > 1 && companyCount == 1)
                    loginType = SecuredPage.LoginType.MultiRoleSingleCompany;
                else
                    loginType = SecuredPage.LoginType.MultiRoleMultiCompany;
            }
            return loginType;
        }

        [OneTimeSetUp]
        public void __baseDiabloTest_OneTimeSetUp()
        {
            var currentUserApiClient = WebApiClient.Login(Username, Password, (int)Role, CompanyId);
            var roles = currentUserApiClient.GetRoles().Where(x => x.Id != (int)LoginRole.ReportBuilder).ToList();
            var companyNames = currentUserApiClient.GetCompanyNames();
            LoginType = GetLoginType(roles.Count, companyNames.Count, currentUserApiClient.Version);

            Assume.That(roles.Select(r => r.Id), Does.Contain((int)Role), "Missing role");
            if (!string.IsNullOrEmpty(CompanyName))
                Assume.That(companyNames.Select(r => r.Value), Does.Contain(CompanyName), "Missing company");

            if (!string.IsNullOrEmpty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema))
            {
                Db.SetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_PENDO", "OFF");
            }

            lock (thisLock)
            {
                // Login, dashboard, top navigation bar, search bar
                LoginPage = new LoginPage(Driver);
                SecuredPage = new SecuredPage(Driver, Username, Password, Role, CompanyName, LoginType);
                DashboardPage = new DashboardPage(Driver, SecuredPage);
                NavBar = new NavBar(Driver);
                SearchBar = new SearchBar(Driver);

                // Participants
                ParticipantsList = new ParticipantsList(Driver, SecuredPage);
                NewParticipantActions = new NewParticipantActions(Driver);
                NewGrantParticipant = new NewGrantParticipant(Driver, SecuredPage);
                NewParticipantProfile = new NewParticipantProfile(Driver, SecuredPage);
                NewParticipantEmployment = new NewParticipantEmployment(Driver, SecuredPage);
                NewParticipantTabBar = new NewParticipantTabBar(Driver);
                ParticipantDetailsTabBar = new ParticipantDetailsTabBar(Driver);
                ParticipantsListActions = new ParticipantsListActions(Driver);
                ParticipantDetailsActions = new ParticipantDetailsActions(Driver);

                // Grants
                GrantsList = new GrantsList(Driver, SecuredPage);
                GrantsListActions = new GrantsListActions(Driver);
                GrantDetailsTabBar = new GrantDetailsTabBar(Driver);
                GrantDetailsActions = new GrantDetailsActions(Driver);
                VestingScheduleMaintenanceActions = new VestingScheduleMaintenanceActions(Driver);
                ProcessRsEventsPage = new ProcessRsEventsPage(Driver, SecuredPage);
                ProcessPerformanceEvents = new ProcessPerformanceEvents(Driver, SecuredPage);

                // Transactions
                EquityTransactionsList = new EquityTransactionsList(Driver, SecuredPage);
                EquityTransactionsActions = new EquityTransactionsActions(Driver);
                NewOptionExercisePage = new NewOptionExercisePage(Driver, SecuredPage);
                SecurityTransactionsList = new SecurityTransactionsList(Driver, SecuredPage);
                SecurityTransactionsListActions = new SecurityTransactionsListActions(Driver);
                TransactionsTabBar = new TransactionsTabBar(Driver);
                TransactionDetailsTabBar = new TransactionDetailsTabBar(Driver);
                SecurityTransactionDetailsActions = new SecurityTransactionDetailsActions(Driver);
                SecurityTransactionsRepurchaseSharesActions = new SecurityTransactionsRepurchaseSharesActions(Driver);
                NewSecurityTransactionOwner = new NewSecurityTransactionOwner(Driver, SecuredPage);
                NewSecurityTransactionActions = new NewSecurityTransactionActions(Driver);
                NewSecurityTransactionTabBar = new NewSecurityTransactionTabBar(Driver);
                SeedCapitalTransactionsList = new SeedCapitalTransactionsList(Driver, SecuredPage);
                NewSeedCapitalIssuanceParticipant = new NewSeedCapitalIssuanceParticipant(Driver, SecuredPage);
                Warrants = new Warrants(Driver, SecuredPage);
                WarrantsListActions = new WarrantsListActions(Driver);
                WarrantDetailsActions = new WarrantDetailsActions(Driver);
                NewWarrant = new NewWarrantSelectSecurityOwner(Driver, SecuredPage);
                NewWarrantActions = new NewWarrantActions(Driver);
                DividendsAndDeusTabBar = new DividendsAndDeusTabBar(Driver);
                DividendsAndDeusSummary = new DividendsAndDeusSummary(Driver, SecuredPage);
                DividendsAndDeusSummaryActions = new DividendsAndDeusSummaryActions(Driver);
                DividendsAndDeusDetail = new DividendsAndDeusDetail(Driver, SecuredPage);
                NewDividend = new NewDividend(Driver, SecuredPage);
                NewDividendActions = new NewDividendActions(Driver);
                NewDividendPreviewActions = new NewDividendPreviewActions(Driver);

                BankingCycleEvents = new BankingCycleEvents(Driver, SecuredPage);
                BankingCycleEventsActions = new BankingCycleEventsActions(Driver);
                PnqVestingEvents = new PnqVestingEvents(Driver, SecuredPage);

                ProcessEventsActions = new ProcessEventsActions(Driver);
                LongShares = new LongShares(Driver, SecuredPage);
                LongSharesActions = new LongSharesActions(Driver);

                // Status
                StatusTabBar = new StatusTabBar(Driver);
                ExerciseApprovals = new ExerciseApprovals(Driver, SecuredPage);
                ExerciseApprovalsActions = new ExerciseApprovalsActions(Driver);
                UploadStatus = new UploadStatus(Driver, SecuredPage);
                UploadStatusActions = new UploadStatusActions(Driver);
                Section16EventLog = new Section16EventLog(Driver, SecuredPage);
                Section16EventLogActions = new Section16EventLogActions(Driver);
                BrokerIntegrationList = new BrokerIntegrationList(Driver, SecuredPage);
                Orders = new Orders(Driver, SecuredPage);

                // Communications
                DocumentLibrary = new DocumentLibrary(Driver, SecuredPage);
                DocumentLibraryActions = new DocumentLibraryActions(Driver);
                NewDocument = new DocumentDetails(Driver, DocumentLibrary, 0);
                NotificationsDashboard = new NotificationsDashboard(Driver, SecuredPage);
                CustomNotifications = new CustomNotifications(Driver, SecuredPage);
                NotificationCenterTabBar = new NotificationCenterTabBar(Driver);
                OnlineGrantCommunications = new OnlineGrantCommunications(Driver, SecuredPage);
                OnlineGrantCommunicationsActions = new OnlineGrantCommunicationsActions(Driver);
                CommunicationsTabBar = new CommunicationsTabBar(Driver);
                ActivationNotifications = new ActivationNotifications(Driver, SecuredPage);
                NotificationStatus = new NotificationStatus(Driver, SecuredPage);

                // Reports
                ReportsList = new ReportsList(Driver, SecuredPage);
                ReportLaunchActions = new ReportLaunchActions(Driver);

                // Batch Reporting
                BatchReportsTabBar = new BatchReportsTabBar(Driver);
                NewBatchReport = new BatchDetails(Driver, 0, SecuredPage);
                BatchList = new BatchList(Driver, SecuredPage);
                BatchListActions = new BatchListActions(Driver);
                BatchQueue = new BatchQueue(Driver, SecuredPage);
                BatchQueueActions = new BatchQueueActions(Driver);
                BatchDetailsActions = new BatchDetailsActions(Driver);

                // Company
                CompanyTabBar = new CompanyTabBar(Driver);
                CompanyActions = new CompanyActions(Driver);
                CompanyGeneral = new CompanyGeneral(Driver, SecuredPage);
                CompanyBrokers = new CompanyBrokers(Driver, SecuredPage);
                CompanyConfigurePortal = new CompanyConfigurePortal(Driver, SecuredPage);

                // Securities
                SecuritiesList = new SecuritiesList(Driver, SecuredPage);
                SecuritiesListActions = new SecuritiesListActions(Driver);
                SecurityDetailsTabBar = new SecurityDetailsTabBar(Driver);
                SecurityDetailsActions = new SecurityDetailsActions(Driver);
                NewSecurity = new SecurityDetailGeneral(Driver, SecuredPage);

                // Plans
                PlansList = new PlansList(Driver, SecuredPage);
                PlansListActions = new PlansListActions(Driver);
                PlanDetailsTabBar = new PlanDetailsTabBar(Driver);
                NewPlanGeneral = new PlanDetailsGeneral(Driver, SecuredPage);
                PlanDetailsActions = new PlanDetailsActions(Driver);

                // Accounting
                AccountingTabBar = new AccountingTabBar(Driver);
                AccountingSetup = new AccountingSetup(Driver, SecuredPage);
                FiscalPeriodSetup = new FiscalPeriodSetup(Driver, SecuredPage);
                CorporateTaxEntities = new CorporateTaxEntities(Driver, SecuredPage);
                EstimatedForfeitures = new EstimatedForfeitures(Driver, SecuredPage);
                ValuationAssumptions = new ValuationAssumptions(Driver, SecuredPage);
                PerformanceSettings = new PerformanceSettings(Driver, SecuredPage);
                AccountingModeling = new AccountingModeling(Driver, SecuredPage);

                // Utilities
                UtilitiesTabBar = new UtilitiesTabBar(Driver);
                UserAccountsList = new UserAccountsList(Driver, SecuredPage);
                UserAccountsListActions = new UserAccountsListActions(Driver);
                TaxItemsList = new TaxItemsList(Driver, SecuredPage);
                TaxItemsListActions = new TaxItemsListActions(Driver);
                TaxItemDetailsActions = new TaxItemDetailsActions(Driver);
                NewTaxItem = new TaxItemDetail(Driver, TaxItemsList);
                TaxItemTransactions = new TaxItemTransactions(Driver, SecuredPage);

                LookupTables = new LookupTablesList(Driver, SecuredPage);
                NewLookup = new LookupDetails(Driver, SecuredPage);
                LookupDetailsActions = new LookupDetailsActions(Driver);
                LookupTablesActions = new LookupTablesActions(Driver);

                VestingTemplatesList = new VestingTemplatesList(Driver, SecuredPage);
                VestingTemplatesListActions = new VestingTemplatesListActions(Driver);
                VestingTemplateDetailsActions = new VestingTemplateDetailsActions(Driver);
                NewVestingTemplate = new VestingTemplateDetails(Driver, SecuredPage, null);

                PerformanceCyclesList = new PerformanceCyclesList(Driver, SecuredPage);
                PerformanceCycleDetailsActions = new PerformanceCycleDetailsActions(Driver);
                PerformanceCyclesListActions = new PerformanceCyclesListActions(Driver);
                NewPerformanceCycle = new NewPerformanceCycle(Driver, SecuredPage);
                NewPerformanceCycleActions = new NewPerformanceCycleActions(Driver);

                ImporterTemplatesPage = new ImporterTemplatesPage(Driver, SecuredPage);

                DashboardEditorMessagesEditor = new DashboardEditorMessagesEditor(Driver, SecuredPage);
                DashboardEditorImagesEditor = new DashboardEditorImagesEditor(Driver, SecuredPage);

                // ESPP
                EsppIntegrations = new EsppIntegrations(Driver, SecuredPage);
                EsppPlansList = new EsppPlansList(Driver, SecuredPage);
                EsppPlanDetailTabBar = new EsppPlanDetailTabBar(Driver);
                NewEsppPlanProfile = new EsppPlanDetailProfile(Driver, -1, SecuredPage);
                NewEsppPlanElectionSettings = new EsppPlanDetailElectionSettings(Driver, -1, SecuredPage);
                OfferingPeriodsList = new OfferingPeriodsList(Driver, SecuredPage);
                NewOfferingPeriodProfile = new OfferingPeriodsDetailsProfile(Driver, 0, SecuredPage);
                OfferingPeriodDetailsTabBar = new OfferingPeriodDetailsTabBar(Driver);
                EsppSalaries = new EsppSalaries(Driver, SecuredPage);
                NewSalary = new EsppSalariesDetail(Driver, -1, SecuredPage);
                EsppForfeiturePercentageList = new EsppForfeiturePercentageList(Driver, SecuredPage);
                EsppNotificationCenterTabBar = new EsppNotificationCenterTabBar(Driver);
                EsppNotificationCenterProfile = new EsppNotificationCenterProfile(Driver, SecuredPage);
                EsppNotificationCenterAdministration = new EsppNotificationCenterAdministration(Driver, SecuredPage);
                EsppNotificationCenterHistory = new EsppNotificationCenterHistory(Driver, SecuredPage);
                NewEsppDisposition = new EsppDispositionsDetail(Driver, -1, SecuredPage);
                EsppValuationAssumptions = new EsppValuationAssumptions(Driver, SecuredPage);
                EsppLookups = new EsppLookups(Driver, SecuredPage);
                EsppParticipantPortal = new EsppParticipantPortal(Driver, SecuredPage);

                //Managers
                ReportsManager = new ReportsManager(Driver, SecuredPage);
            }
        }
    }
}
