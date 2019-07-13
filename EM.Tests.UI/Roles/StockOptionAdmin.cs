using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Roles
{
    [Category(TestCategory.Bvt)]
    public class StockOptionAdmin : RolesBaseTest
    {
        public StockOptionAdmin()
            : base(LoginRole.StockOptionAdmin)
        {
        }

        [Test]
        public void NavigationBar()
        {
            Assert.That(DashboardPage.CompanyName, Does.Contain(CompanyName));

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
    }
}