using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Data;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using static EM.Tests.UI.Model.Diablo.Reports.ReportLaunch.ReportsList;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    public class AccountingAnonymous : BaseDiabloTest
    {
        public AccountingAnonymous()
            : base(LoginRole.AccountingAnonymous, true)
        {
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void RoleAccountingAnonymousDashboard()
        {
            DashboardPage.Load();
            // Assert.False(DashboardPage.AlertsWidgetDisplayed, "AlertsWidgetDisplayed");
            // Assert.False(DashboardPage.AnnouncementsWidgetDisplayed, "AnnouncementsDisplayed");
            // Assert.False(DashboardPage.NewsWidgetDisplayed, "NewsDisplayed");
            // Assert.False(DashboardPage.ShareBalanceWidgetDisplayed, "ShareBalanceDisplayed");
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void RoleAccountingAnonymousNavigationBar_TC28147()
        {
            DashboardPage.Load();
            Assert.True(NavBar.DashboardDisplayed, "DashboardDisplayed");
            Assert.False(NavBar.AdministrationDisplayed, "AdministrationDisplayed");
            Assert.True(NavBar.ReportsDisplayed, "ReportsDisplayed");
            Assert.True(NavBar.SettingsDisplayed, "SettingsDisplayed");
            Assert.True(NavBar.HelpMenuDisplayed, "HelpMenuDisplayed");

            NavBar.ExpandReports();
            Assert.True(NavBar.RunReportsDisplayed, "RunReportsDisplayed");
            Assert.True(NavBar.BatchReportingDisplayed, "BatchReportingDisplayed");

            NavBar.ExpandSettings();
            Assert.False(NavBar.CompanyDisplayed, "CompanyDisplayed");
            Assert.False(NavBar.SecuritiesDisplayed, "SecuritiesDisplayed");
            Assert.False(NavBar.PlansDisplayed, "PlansDisplayed");
            Assert.True(NavBar.AccountingDisplayed, "AccountingDisplayed");
            Assert.False(NavBar.UtilitiesDisplayed, "UtilitiesDisplayed");

            NavBar.ExpandHelp();
            Assert.True(NavBar.HelpDisplayed, "HelpDisplayed");
            Assert.True(NavBar.SupportDisplayed, "SupportDisplayed");
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void RoleAccountingAnonymousBatchReportsTabs()
        {
            DashboardPage.Load();
            NavBar.BatchReporting();
            Assert.True(BatchReportsTabBar.BatchAdministrationDisplayed, "BatchAdministrationDisplayed");
            Assert.True(BatchReportsTabBar.BatchQueueDisplayed, "BatchQueueDisplayed");
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void RoleAccountingAnonymousReportCategories()
        {
            var options = ReportsList.Load().Grid.GetFilter(Column.Category).Options;
            Assert.That(options.Count, Is.EqualTo(4));
            Assert.That(options, Does.Contain("Accounting"));
            Assert.That(options, Does.Contain("Activity"));
            Assert.That(options, Does.Contain("Admin"));
            Assert.That(options, Does.Contain("User Defined"));
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void RoleAccountingAnonymousAccountingTabs()
        {
            DashboardPage.Load();
            NavBar.Accounting();
            Assert.True(AccountingTabBar.AccountingSetupDisplayed, "AccountingSetupDisplayed");
            Assert.True(AccountingTabBar.FiscalPeriodSetupDisplayed, "FiscalPeriodSetupDisplayed");
            Assert.True(AccountingTabBar.CorporateTaxEntitiesDisplayed, "CorporateTaxEntitiesDisplayed");
            Assert.True(AccountingTabBar.ExpectedForfeituresDisplayed, "ExpectedForfeituresDisplayed");
            Assert.True(AccountingTabBar.ValuationAssumptionsDisplayed, "ValuationAssumptionsDisplayed");
            Assert.True(AccountingTabBar.PerformanceSettingsDisplayed, "PerformanceSettingsDisplayed");
            Assert.True(AccountingTabBar.ModelingDisplayed, "ModelingDisplayed");
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void RoleAccountingAnonymousOpenAccountingPerformanceSettingsTab_TC27281()
        {
            DashboardPage.Load();
            NavBar.Accounting();
            AccountingTabBar.OpenPerformanceSettingsTab();
        }

        [IncludeBrowser(Browser.Chrome)]
        [Priority(2)]
        [Test]
        public void RoleAccountingAnonymousReportsShouldNotShowParticipantNames_TC29273()
        {
            // SA > Roles - QA-Diablo Automation Company > Accounting Anonymous > Check to Hide Report Names
            Db.Database.EMS_REPORT_ROLE_VISIBILITY
                .Single(x => x.COMPANYID == CompanyId && x.ROLEID == (int)Role)
                .ISVISIBLE = "N";
            Db.Database.SaveChanges();

            // All Awards - Expense Accrual - By Susidiary
            var report = ReportsManager.RunCsv(ReportsEnum.AllAwardsExpenseAccrualbySubsidiary);
            var eqNames = report.AsEnumerable().Select(r => r.StringField("EQHNAME"));
            Assert.That(eqNames, Is.All.EqualTo("----------"));
        }
    }
}