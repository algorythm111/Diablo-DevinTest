using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication
{
    public class NotificationCenterTabBar : TabBar
    {
        private const string TAB_NOFITICATION_DASHBOARD = "Notification Dashboard";
        private const string TAB_CUSTOM_NOTIFICATIONS = "Custom Notifications";

        public NotificationCenterTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public bool NotificationDashboardDisplayed => IsDisplayedByUiSref("NotificationCenter.Dashboard");
        public bool CustomNotificationsDisplayed => IsDisplayedByUiSref("NotificationCenter.CustomNotifications");

        public NotificationsDashboard OpenNotificationDashboard()
        {
            ClickTabByText(TAB_NOFITICATION_DASHBOARD);
            return new NotificationsDashboard(driver).Load();
        }

        public CustomNotifications OpenNotificationCenter()
        {
            ClickTabByText(TAB_CUSTOM_NOTIFICATIONS);
            return new CustomNotifications(driver).Load();
        }
    }
}
