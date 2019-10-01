using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Communication.DocumentLibrary;
using EM.Tests.UI.Model.Diablo.Administration.EsppDispositions;
using EM.Tests.UI.Model.Diablo.Administration.EsppNotifications;
using EM.Tests.UI.Model.Diablo.Administration.EsppTransactions;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods;
using EM.Tests.UI.Model.Diablo.Administration.Participants;
using EM.Tests.UI.Model.Diablo.Administration.Status;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Help;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.Model.Diablo.Reports;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.Settings;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
using EM.Tests.UI.Model.Diablo.Settings.Company;
using EM.Tests.UI.Model.Diablo.Settings.EsppLookups;
using EM.Tests.UI.Model.Diablo.Settings.Plans;
using EM.Tests.UI.Model.Diablo.Settings.Securities;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.ImporterTemplates;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.LookupTables;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.UserAccounts;
using EM.Tests.UI.Model.Legacy;
using EM.Tests.UI.Model.Misc;
using EM.Tests.UI.Model.OldPortal;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using EM.Tests.UI.Model.Diablo.Settings.DashboardEditor;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    public class NavBar : BaseComponent
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.TagName, Using = "nav")]
        private IWebElement nav;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Dashboard/Index')]")]
        private IWebElement dashboard;

        [FindsBy(How = How.XPath, Using = "//nav//a[text()='Administration']")]
        private IWebElement administration;

        [FindsBy(How = How.XPath, Using = "//nav//a[text()='Reports']")]
        private IWebElement reports;

        [FindsBy(How = How.XPath, Using = "//nav//a[text()='Settings']")]
        private IWebElement settings;

        [FindsBy(How = How.CssSelector, Using = "nav img[alt='help']")]
        private IWebElement helpMenu;

        // TODO Remove "or contains(@onmouseover, 'icon-user-on')" after 16.5 released or check
        [FindsBy(How = How.XPath, Using = "//nav//img[contains(@src, 'icon-user-on') or contains(@onmouseover, 'icon-user-on')]")]
        private IWebElement user;

        // administration
        [FindsBy(How = How.XPath, Using = "//li[./a[text()='Administration']]/ul")]
        private IWebElement administrationMenuBox;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Administration/Participants/Index')]")]
        private IWebElement participants;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Administration/ESPPOfferingPeriods/Index')]")]
        private IWebElement offeringPeriods;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Administration/EsppDispositions/Index')]")]
        private IWebElement dispositions;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Administration/Grants/Index')]")]
        private IWebElement grants;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Administration/Transactions/Index')]")]
        private IWebElement transactions;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Administration/Status/Index')]")]
        private IWebElement status;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Administration/Communication/Index')]")]
        private IWebElement communications;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Administration/EsppTransactions/Index')]")]
        private IWebElement participantTransactions;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Administration/EsppEnrollments/Index')]")]
        private IWebElement enrolmentList;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Administration/ESPPNotifications/Index')]")]
        private IWebElement notifications;


        // Reports
        [FindsBy(How = How.XPath, Using = "//li[./a[text()='Reports']]/ul")]
        private IWebElement reportsMenuBox;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Reports/Index')]")]
        private IWebElement runReports;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Reports/Batch/Index')]")]
        private IWebElement batchReporting;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Reports/ReportsBuilder')]")]
        private IWebElement reportsBuilder;


        // Settings
        [FindsBy(How = How.XPath, Using = "//li[./a[text()='Settings']]/ul")]
        private IWebElement settingsMenuBox;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Settings/Company/Index')]")]
        private IWebElement company;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Settings/Securities/Index')]")]
        private IWebElement securities;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Settings/Plan/Index')]")]
        private IWebElement plans;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Settings/Accounting/Index')]")]
        private IWebElement accounting;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Settings/Utilities/Index')]")]
        private IWebElement utilities;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Settings/DashboardEditor/Index')]")]
        private IWebElement dashboardEditor;

        [FindsBy(How = How.CssSelector, Using = "#searchBox > input")]
        private IWebElement searchBox;

        // Settings ESPP
        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Settings/EsppPlans/Index')]")]
        private IWebElement esppPlans;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Settings/EsppParticipantPortal/Index')]")]
        private IWebElement esppParticipantPortal;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Settings/EsppSalaries/Index')]")]
        private IWebElement esppSalaries;

        //[FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Settings/EsppForfeiturePercentage/Index')]")]
        //private IWebElement esppForfeiturePercentage;

        //[FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Settings/EsppVolatilityRate/Index')]")]
        //private IWebElement esppVolatilityRate;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Settings/EsppLookups/Index')]")]
        private IWebElement esppLookups;


        // Help
        [FindsBy(How = How.XPath, Using = "//li[./a/img[@alt='help']]/ul")]
        private IWebElement helpMenuBox;

        [FindsBy(How = How.CssSelector, Using = "nav a[ng-click='ctrl.currentContextHelp();']")]
        //[FindsBy(How = How.CssSelector, Using = "[onclick^='currentContext.go(']")] // TODO old locator as of 29-NOV-2018
        private IWebElement help;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@ng-click, '/Header/Netsuite')]")]
        private IWebElement support;

        // user
        [FindsBy(How = How.XPath, Using = "//li[./a/img[@alt='user']]/ul")]
        private IWebElement userMenuBox;

        [FindsBy(How = How.XPath, Using = "//nav//a[contains(@href, '/Account/SignInProfile')]")]
        private IWebElement switchProfile;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.showChangePassword()']")]
        private IWebElement showChangePassword;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.goToLegacy()']")]
        private IWebElement goToLegacy;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.logout()']")]
        private IWebElement logout;

#pragma warning restore 649
        #endregion

        private readonly IWebDriver driver;

        public NavBar(IWebDriver driver)
            : base(driver)
        {
            this.driver = driver;
        }

        public Typeahead SearchBox => new Typeahead(searchBox);

        public bool DashboardDisplayed => dashboard.IsDisplayed();
        public bool AdministrationDisplayed => administration.IsDisplayed();
        public bool ReportsDisplayed => reports.IsDisplayed();
        public bool SettingsDisplayed => settings.IsDisplayed();
        public bool HelpMenuDisplayed => helpMenu.IsDisplayed();
        public bool UserMenuDisplayed => user.IsDisplayed();

        // Administration
        public bool ParticipantsDisplayed => participants.IsDisplayed();
        public bool OfferingPeriodsDisplayed => offeringPeriods.IsDisplayed();
        public bool GrantsDisplayed => grants.IsDisplayed();
        public bool TransactionsDisplayed => transactions.IsDisplayed();
        public bool StatusDisplayed => status.IsDisplayed();
        public bool DispositionsDisplayed => dispositions.IsDisplayed();
        public bool CommunicationsDisplayed => communications.IsDisplayed();
        public bool ParticipantTransactionsDisplayed => participantTransactions.IsDisplayed();
        public bool EnrolmentListDisplayed => enrolmentList.IsDisplayed();
        public bool NotificationsDisplayed => notifications.IsDisplayed();


        // Reports
        public bool RunReportsDisplayed => runReports.IsDisplayed();
        public bool BatchReportingDisplayed => batchReporting.IsDisplayed();
        public bool ReportsBuilderDisplayed => reportsBuilder.IsDisplayed();

        // Settings
        public bool CompanyDisplayed => company.IsDisplayed();
        public bool SecuritiesDisplayed => securities.IsDisplayed();
        public bool PlansDisplayed => plans.IsDisplayed();
        public bool AccountingDisplayed => accounting.IsDisplayed();
        public bool UtilitiesDisplayed => utilities.IsDisplayed();
        public bool DashboardEditorDisplayed => dashboardEditor.IsDisplayed();

        // ESPP Settings
        public bool EsppPlansDisplayed => esppPlans.IsDisplayed();
        public bool EsppParticipantPortalDisplayed => esppParticipantPortal.IsDisplayed();
        public bool EsppSalariesDisplayed => esppSalaries.IsDisplayed();
        //public bool EsppForfeiturePercentageDisplayed => esppForfeiturePercentage.IsDisplayed();
        //public bool EsppVolatilityRateDisplayed => esppVolatilityRate.IsDisplayed();
        public bool EsppLookupsDisplayed => esppLookups.IsDisplayed();

        // Help
        public bool HelpDisplayed => help.IsDisplayed();
        public bool SupportDisplayed => support.IsDisplayed();

        // User
        public bool ChangePasswordDisplayed => showChangePassword.IsDisplayed();
        public bool GoToLegacyDisplayed => goToLegacy.IsDisplayed();
        public bool LogoutDisplayed => logout.IsDisplayed();

        // menu boxes
        public bool AdministrationMenuElementDisplayed => administrationMenuBox.IsDisplayed() && administrationMenuBox.IsVisibleInViewport();
        public bool ReportsMenuElementDisplayed => reportsMenuBox.IsDisplayed() && reportsMenuBox.IsVisibleInViewport();
        public bool SettingsMenuElementDisplayed => settingsMenuBox.IsDisplayed() && settingsMenuBox.IsVisibleInViewport();
        public bool HelpMenuElementDisplayed => helpMenuBox.IsDisplayed() && helpMenuBox.IsVisibleInViewport();
        public bool UserMenuElementDisplayed => userMenuBox.IsDisplayed() && userMenuBox.IsVisibleInViewport();

        // Root level

        public DashboardPage OpenDashboard()
        {
            dashboard.Click();
            return new DashboardPage(driver).Load();
        }

        public SessionTimeout ClickDashboardExpectingTimeout()
        {
            dashboard.Click();
            return new SessionTimeout(driver).Load();
        }

        public NavBar ExpandAdministration()
        {
            return ExpandMenu(administration, () => AdministrationMenuElementDisplayed);
        }

        public NavBar ExpandReports()
        {
            return ExpandMenu(reports, () => ReportsMenuElementDisplayed);
        }

        public NavBar ExpandSettings()
        {
            return ExpandMenu(settings, () => SettingsMenuElementDisplayed);
        }

        public NavBar ExpandHelp()
        {
            return ExpandMenu(helpMenu, () => HelpMenuElementDisplayed);
        }

        public NavBar ExpandUser()
        {
            return ExpandMenu(user, () => UserMenuElementDisplayed);
        }

        private NavBar ExpandMenu(IWebElement element, Func<bool> condition)
        {
            if (!condition())
            {
                element.Click();
                System.Threading.Thread.Sleep(200);
            }
            new WebDriverWait(driver, TimeSpan.FromSeconds(5)).Until(d => condition());
            return this;
        }

        // Administration

        public ParticipantsList OpenParticipants()
        {
            participants.Click();
            return new ParticipantsList(driver).Load();
        }

        public OfferingPeriodsList OpenOfferingPeriods()
        {
            offeringPeriods.Click();
            return new OfferingPeriodsList(driver).Load();
        }

        public EsppDispositionList OpenDispositions()
        {
            dispositions.Click();
            return new EsppDispositionList(driver).Load();
        }

        public EsppTransactionList OpenParticipantTransactions()
        {
            participantTransactions.Click();
            return new EsppTransactionList(driver).Load();
        }

        public EsppEnrollmentList OpenEnrollmentList()
        {
            enrolmentList.Click();
            return new EsppEnrollmentList(driver).Load();
        }

        public EsppNotificationCenterProfile OpenEsppNotifications()
        {
            notifications.Click();
            return new EsppNotificationCenterProfile(driver).Load();
        }

        public GrantsList OpenGrants()
        {
            grants.Click();
            return new GrantsList(driver).Load();
        }

        public EquityTransactionsList OpenTransactions()
        {
            transactions.Click();
            return new EquityTransactionsList(driver).Load();
        }

        public ExerciseApprovals OpenStatus()
        {
            status.Click();
            return new ExerciseApprovals(driver).Load();
        }

        public UploadStatus OpenUploadStatus()
        {
            status.Click();
            return new UploadStatus(driver).Load();
        }

        public DocumentLibrary OpenCommunications()
        {
            communications.Click();
            return new DocumentLibrary(driver).Load();
        }

        // Reports

        public ReportsList OpenRunReports()
        {
            runReports.Click();
            return new ReportsList(driver).Load();
        }

        public BatchList OpenBatchReporting()
        {
            batchReporting.Click();
            return new BatchList(driver).Load();
        }

        public LegacyReportBuilder OpenReportsBuilder()
        {
            reportsBuilder.Click();
            return new LegacyReportBuilder(driver).Load();
        }

        // Settings

        public CompanyGeneral OpenCompany()
        {
            company.Click();
            return new CompanyGeneral(driver).Load();
        }

        public CompanyGeneralEspp OpenCompanyEspp()
        {
            company.Click();
            return new CompanyGeneralEspp(driver).Load();
        }

        public SecuritiesList OpenSecurities()
        {
            securities.Click();
            return new SecuritiesList(driver).Load();
        }

        public PlansList OpenPlans()
        {
            plans.Click();
            return new PlansList(driver).Load();
        }

        public EsppPlansList OpenEsppPlans()
        {
            esppPlans.Click();
            return new EsppPlansList(driver).Load();
        }

        public AccountingSetup OpenAccounting()
        {
            accounting.Click();
            return new AccountingSetup(driver).Load();
        }

        public AccountingModeling OpenAccountingExpectingModeling()
        {
            accounting.Click();
            return new AccountingModeling(driver).Load();
        }

        public UserAccountsList OpenUtilities()
        {
            utilities.Click();
            return new UserAccountsList(driver).Load();
        }

        public ImporterTemplatesPage OpenUtilitiesExpectingImporterTemplates()
        {
            utilities.Click();
            return new ImporterTemplatesPage(driver).Load();
        }

        public LookupTablesList OpenUtilitiesExpectingLookupTables()
        {
            utilities.Click();
            return new LookupTablesList(driver).Load();
        }

        public DashboardEditorMessagesEditor OpenDashboardEditor()
        {
            dashboardEditor.Click();
            return new DashboardEditorMessagesEditor(driver).Load();
        }

        public EsppParticipantPortal OpenParticipantPortalConfiguration()
        {
            esppParticipantPortal.Click();
            return new EsppParticipantPortal(driver).Load();
        }

        public EsppSalaries OpenSalaries()
        {
            esppSalaries.Click();
            return new EsppSalaries(driver).Load();
        }

        //public EsppForfeiturePercentageList OpenForfeiturePercentage()
        //{
        //    esppForfeiturePercentage.Click();
        //    return new EsppForfeiturePercentageList(driver).Load();
        //}

        //public EsppValuationAssumptions OpenVolatilityRate()
        //{
        //    esppVolatilityRate.Click();
        //    return new EsppValuationAssumptions(driver).Load();
        //}

        public EsppLookups OpenLookupTables()
        {
            esppLookups.Click();
            return new EsppLookups(driver).Load();
        }

        // Help and Support

        public EmHelpPage OpenHelp()
        {
            var currentHandle = driver.CurrentWindowHandle;
            var newHandle = new PopupWindowFinder(driver).Click(help);
            driver.SwitchTo().Window(newHandle);
            return new EmHelpPage(driver, currentHandle).Load();
        }

        public EsppHelpHome OpenEsppHelp()
        {
            var currentHandle = driver.CurrentWindowHandle;
            var newHandle = new PopupWindowFinder(driver).Click(help);
            driver.SwitchTo().Window(newHandle);
            return new EsppHelpHome(driver, currentHandle).Load();
        }

        public SupportModal OpenSupport()
        {
            support.Click();
            return new SupportModal(driver).Load();
        }

        // Profile

        public SignInProfile OpenSwitchProfile()
        {
            switchProfile.Click();
            return new SignInProfile(driver).Load();
        }

        public ChangePasswordModal OpenChangePassword()
        {
            showChangePassword.Click();
            return new ChangePasswordModal(driver).Load();
        }

        public LegacyHome OpenClassicExperience()
        {
            goToLegacy.Click();
            return new LegacyHome(driver).Load();
        }

        public LoginPage OpenLogout()
        {
            logout.Click();
            return new LoginPage(driver, false).Load();
        }

        public void ClickLogout()
        {
            logout.Click();
        }

        public string GetBackgroundColor()
        {
            return nav.GetCssValue("background-color");
        }

        #region Convenience methods

        public ParticipantsList Participants()
        {
            return ExpandAdministration().OpenParticipants();
        }

        public OfferingPeriodsList OfferingPeriods()
        {
            return ExpandAdministration().OpenOfferingPeriods();
        }

        public EsppDispositionList Dispositions()
        {
            return ExpandAdministration().OpenDispositions();
        }

        public EsppTransactionList ParticipantTransactions()
        {
            return ExpandAdministration().OpenParticipantTransactions();
        }

        public EsppEnrollmentList EnrollmentList()
        {
            return ExpandAdministration().OpenEnrollmentList();
        }

        public EsppNotificationCenterProfile EsppNotifications()
        {
            return ExpandAdministration().OpenEsppNotifications();
        }

        public GrantsList Grants()
        {
            return ExpandAdministration().OpenGrants();
        }

        public EquityTransactionsList Transactions()
        {
            return ExpandAdministration().OpenTransactions();
        }

        public ExerciseApprovals Status()
        {
            return ExpandAdministration().OpenStatus();
        }

        public UploadStatus UploadStatus()
        {
            return ExpandAdministration().OpenUploadStatus();
        }

        public DocumentLibrary Communications()
        {
            return ExpandAdministration().OpenCommunications();
        }

        public ReportsList RunReports()
        {
            return ExpandReports().OpenRunReports();
        }

        public BatchList BatchReporting()
        {
            return ExpandReports().OpenBatchReporting();
        }

        public LegacyReportBuilder ReportsBuilder()
        {
            return ExpandReports().OpenReportsBuilder();
        }

        public CompanyGeneral Company()
        {
            return ExpandSettings().OpenCompany();
        }

        public CompanyGeneralEspp CompanyEspp()
        {
            return ExpandSettings().OpenCompanyEspp();
        }

        public SecuritiesList Securities()
        {
            return ExpandSettings().OpenSecurities();
        }

        public PlansList Plans()
        {
            return ExpandSettings().OpenPlans();
        }

        public EsppPlansList EsppPlans()
        {
            return ExpandSettings().OpenEsppPlans();
        }

        public EsppParticipantPortal EsppParticipantPortal()
        {
            return ExpandSettings().OpenParticipantPortalConfiguration();
        }

        public EsppSalaries Salaries()
        {
            return ExpandSettings().OpenSalaries();
        }

        public EsppLookups EsppLookupTables()
        {
            return ExpandSettings().OpenLookupTables();
        }

        public AccountingSetup Accounting()
        {
            return ExpandSettings().OpenAccounting();
        }

        public UserAccountsList Utilities()
        {
            return ExpandSettings().OpenUtilities();
        }

        public ImporterTemplatesPage UtilitiesExpectingImporterTemplates()
        {
            return ExpandSettings().OpenUtilitiesExpectingImporterTemplates();
        }

        public LookupTablesList UtilitiesExpectingLookupTables()
        {
            return ExpandSettings().OpenUtilitiesExpectingLookupTables();
        }

        public DashboardEditorMessagesEditor DashboardEditor()
        {
            return ExpandSettings().OpenDashboardEditor();
        }

        public EmHelpPage Help()
        {
            return ExpandHelp().OpenHelp();
        }

        public EsppHelpHome EsppHelp()
        {
            return ExpandHelp().OpenEsppHelp();
        }

        public SignInProfile SwitchProfile()
        {
            return ExpandUser().OpenSwitchProfile();
        }

        public ChangePasswordModal ChangePassword()
        {
            return ExpandUser().OpenChangePassword();
        }

        public LegacyHome ClassicExperience()
        {
            return ExpandUser().OpenClassicExperience();
        }

        public LoginPage Logout()
        {
            return ExpandUser().OpenLogout();
        }
        #endregion
    }
}
