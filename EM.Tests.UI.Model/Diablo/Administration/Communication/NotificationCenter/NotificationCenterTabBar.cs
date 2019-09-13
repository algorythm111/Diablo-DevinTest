using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Communication.NotificationCenter;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication
{
    public class NotificationCenterTabBar : TabBar
    {
        private const string TAB_NOFITICATION_DASHBOARD = "Notification Dashboard";
        private const string TAB_CUSTOM_NOTIFICATIONS = "Custom Notifications";
        private const string TAB_ACTIVATION_NOTIFICATIONS = "Activation Notifications";
        private const string TAB_NOTIFICATION_STATUS = "Notification Status";

        public NotificationCenterTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public bool NotificationDashboardDisplayed => IsDisplayedByUiSref("NotificationCenter.Dashboard");
        public bool CustomNotificationsDisplayed => IsDisplayedByUiSref("NotificationCenter.CustomNotifications");
        public bool ActivationNotificationsDisplayed => IsDisplayedByUiSref("NotificationCenter.ActivationNotifications");
        public bool NotificationStatusDisplayed => IsDisplayedByUiSref("NotificationCenter.NotificationStatus");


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

        public ActivationNotifications OpenActivationNotifications()
        {
            ClickTabByText(TAB_ACTIVATION_NOTIFICATIONS);
            return new ActivationNotifications(driver).Load();
        }

        public NotificationStatus OpenNotificationStatus()
        {
            ClickTabByText(TAB_NOTIFICATION_STATUS);
            return new NotificationStatus(driver).Load();
        }
    }
}
