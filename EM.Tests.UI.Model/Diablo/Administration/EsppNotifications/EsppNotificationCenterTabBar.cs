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

        public EsppNotificationCenterProfile OpenProfile()
        {
            ClickTabByText(TAB_PROFILE);
            return new EsppNotificationCenterProfile(driver).Load();
        }

        public EsppNotificationCenterAdministration OpenAdministration()
        {
            ClickTabByText(TAB_ADMINISTRATION);
            return new EsppNotificationCenterAdministration(driver).Load();
        }

        public EsppNotificationCenterHistory OpenHistory()
        {
            ClickTabByText(TAB_HISTORY);
            return new EsppNotificationCenterHistory(driver).Load();
        }
    }
}
