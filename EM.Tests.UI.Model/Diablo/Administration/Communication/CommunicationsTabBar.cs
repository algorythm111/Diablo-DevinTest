using EM.Tests.UI.Model.Diablo.Administration.Communication.OGC;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication
{
    public class CommunicationsTabBar : TabBar
    {
        private const string TAB_DOC_LIB = "Document Library";
        private const string TAB_NOTIF_CENTER = "Notification Center";
        private const string TAB_OGC = "Online Grant Communications";

        /// <summary>
        /// Tab bar on Status page
        /// </summary>
        /// <param name="driver"></param>
        public CommunicationsTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public bool DocumentLibraryDisplayed => IsDisplayedByUiSref("DocumentLibrary");
        public bool NotificationCenterDisplayed => IsDisplayedByUiSref("NotificationCenter.Dashboard");
        public bool OnlineGrantCommunicationsDisplayed => IsDisplayedByUiSref("OnlineGrantCommunications");

        /// <summary>
        /// Open 'Document Library' tab
        /// </summary>
        /// <returns></returns>
        public DocumentLibrary.DocumentLibrary OpenDocumentLibrary()
        {
            ClickTabByText(TAB_DOC_LIB);
            return new DocumentLibrary.DocumentLibrary(driver).Load();
        }

        /// <summary>
        /// Open 'Notification Center' tab
        /// </summary>
        /// <returns></returns>
        public NotificationsDashboard OpenNotificationCenter()
        {
            ClickTabByText(TAB_NOTIF_CENTER);
            return new NotificationsDashboard(driver, null).Load();
        }

        /// <summary>
        /// Open 'Online Grant Communications' tab
        /// </summary>
        /// <returns></returns>
        public OnlineGrantCommunications OpenOgc()
        {
            ClickTabByText(TAB_OGC);
            return new OnlineGrantCommunications(driver).Load();
        }
    }
}
