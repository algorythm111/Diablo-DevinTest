using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.EsppNotifications
{
    public class EsppNotificationCenterTabBar : TabBar
    {
        private const string TAB_PROFILE = "Profile";
        private const string TAB_ADMINISTRATION = "Administration";
        private const string TAB_HISTORY = "History";

        public EsppNotificationCenterTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public bool ProfileDisplayed => IsDisplayedByUiSref("Profile");
        public bool AdministrationDisplayed => IsDisplayedByUiSref("Administration");
        public bool HistoryDisplayed => IsDisplayedByUiSref("History");

        public EsppNotificationCernterProfile OpenProfile()
        {
            ClickTabByText(TAB_PROFILE);
            return new EsppNotificationCernterProfile(driver).Load();
        }

        public EsppNotificationCernterAdministration OpenAdministration()
        {
            ClickTabByText(TAB_ADMINISTRATION);
            return new EsppNotificationCernterAdministration(driver).Load();
        }

        public EsppNotificationCernterHistory OpenHistory()
        {
            ClickTabByText(TAB_HISTORY);
            return new EsppNotificationCernterHistory(driver).Load();
        }
    }
}
