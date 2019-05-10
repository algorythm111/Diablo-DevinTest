using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    public class SoaRoSingleCompany : BaseDiabloTest
    {
        public SoaRoSingleCompany()
            : base(EnvironmentManager.Instance.StockOptionAdminRO, LoginRole.StockOptionAdmin)
        { }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var apiClient = WebApiClient.Login(Username, Password, (int)Role, CompanyId);
            var roles = apiClient.GetRoles();
            var companyNames = apiClient.GetCompanyNames();

            Assert.That(roles.Where(x => x.Id != (int)LoginRole.ReportBuilder), Has.Exactly(1).Items);
            Assert.That(companyNames, Has.Exactly(1).Items);
        }

        [Test] // the test also covers Bug 28514 
        [Priority(1)]
        //must be execured for a user that has only one role
        public void ClassicExperienceOptionExists_TC30509()
        {
            DashboardPage.Load();
            NavBar.ExpandUser();
            Assert.That(NavBar.GoToLegacyDisplayed, "NavBar.GoToLegacyDisplayed");
        }

        [Test]
        [Priority(1)]
        //this must be execured for a single company user
        public void DropDownMenuCutOff_TC28772()
        {
            DashboardPage.Load();

            //test menu is not cut off
            Assert.False(NavBar.AdministrationMenuElementDisplayed, "AdministrationMenuElementDisplayed");
            NavBar.ExpandAdministration();
            Assert.True(NavBar.AdministrationMenuElementDisplayed, "AdministrationMenuElementDisplayed");

            Assert.False(NavBar.ReportsMenuElementDisplayed, "ReportsMenuElementDisplayed");
            NavBar.ExpandReports();
            Assert.True(NavBar.ReportsMenuElementDisplayed, "ReportsMenuElementDisplayed");

            Assert.False(NavBar.SettingsMenuElementDisplayed, "SettingsMenuElementDisplayed");
            NavBar.ExpandSettings();
            Assert.True(NavBar.SettingsMenuElementDisplayed, "SettingsMenuElementDisplayed");

            Assert.False(NavBar.HelpMenuElementDisplayed, "HelpMenuElementDisplayed");
            NavBar.ExpandHelp();
            Assert.True(NavBar.HelpMenuElementDisplayed, "HelpMenuElementDisplayed");

            Assert.False(NavBar.UserMenuElementDisplayed, "UserMenuElementDisplayed");
            NavBar.ExpandUser();
            Assert.True(NavBar.UserMenuElementDisplayed, "UserMenuElementDisplayed");
        }

        [Test]
        [Priority(2)]
        //this must be execured for a single company user
        public void IfAssignedOnlyOneRoleDoesNotReturnUnexpectedError_TC29259()
        {
            DashboardPage.Load();

            NavBar.ExpandUser();
            Assert.That(NavBar.GoToLegacyDisplayed, "GoToLegacyDisplayed");

            NavBar.Participants();
            var page = NavBar.OpenDashboard();
            Assert.That(page.AnnouncementsWidgetDisplayed, "AnnouncementsWidgetDisplayed");
            Assert.That(page.ShareBalanceWidgetDisplayed, "ShareBalanceWidgetDisplayed");
            Assert.That(page.NewsWidgetDisplayed, "NewsWidgetDisplayed");
            Assert.That(page.AlertsWidgetDisplayed, "AlertsWidgetDisplayed");
        }
    }
}
