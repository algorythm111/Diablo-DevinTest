using NUnit.Framework;

namespace EM.Tests.UI.Portal2.Dashboard
{
    public class ShowHideTests : BasePortal2Test
    {
        // Execute these tests on a temporary company
        public ShowHideTests() : base(nameof(ShowHideTests)) { }


        [TestCase("ShowChartWidget", "OverviewDisplayed", true)]
        [TestCase("ShowChartWidget", "OverviewDisplayed", false)] // Bug 40420: Dashboard does not respect the ShowChartWidget company setting

        [TestCase("ShowActionsWidget", "ActionsDisplyed", true)]
        [TestCase("ShowActionsWidget", "ActionsDisplyed", false)]

        [TestCase("ShowActivityWidget", "ActivityDisplayed", true)]
        [TestCase("ShowActivityWidget", "ActivityDisplayed", false)]

        [TestCase("ShowNewsAndUpdatesWidget", "NewsDisplayed", true)]
        [TestCase("ShowNewsAndUpdatesWidget", "NewsDisplayed", false)]
        public void ShowHideWidget(string dashboardSettingPropertyName, string dashboardPagePropertyName, bool showOrHide)
        {
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.DashboardSettings.ShowChartWidget = true;
            company.ParticipantPortalConfiguration.TabsSettings.ShowDashboardTab = true;
            var dashboardSettings = company.ParticipantPortalConfiguration.DashboardSettings;
            dashboardSettings.GetType().GetProperty(dashboardSettingPropertyName).SetValue(dashboardSettings, showOrHide);
            company.ParticipantPortalConfiguration.DashboardSettings = dashboardSettings;
            ApiClient.UpdateCompany(company);

            Page.Dashboard.Reload();
            Assert.That(Page.Dashboard.GetType().GetProperty(dashboardPagePropertyName).GetValue(Page.Dashboard), Is.EqualTo(showOrHide));
        }

        [Test]
        public void ShowHideModelerFmv([Values] bool showOrHide)
        {
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.DashboardSettings.ShowChartWidget = true;
            company.ParticipantPortalConfiguration.DashboardSettings.ShowFMVModeler = showOrHide;
            ApiClient.UpdateCompany(company);

            Page.Dashboard.Reload();
            Assert.That(Page.Dashboard.ModelerFmvDisplayed, Is.EqualTo(showOrHide));
        }
    }
}
