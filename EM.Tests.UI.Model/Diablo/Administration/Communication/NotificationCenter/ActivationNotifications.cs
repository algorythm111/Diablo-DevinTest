using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication.NotificationCenter
{
    public class ActivationNotifications : BaseEmPage<ActivationNotifications>
    {
        private const string PATH = "/em/Administration/Communication/Index";
        private const string FRAGMENT = "/NotificationCenter/ActivationNotifications";

        public static class Column
        {
            public static readonly string Name = "NAME";
            public static readonly string JobTitle = "JOB TITLE";
            public static readonly string EmailAddress = "EMAIL ADDRESS";
            public static readonly string Dob = "DOB";
            //EQUITYHOLDERCODE field should be changed to PARTICIPANT ID in the future
            public static readonly string EquityHolderCode = "EQUITYHOLDERCODE";
            public static readonly string Address1 = "ADDRESS LINE 1";
            public static readonly string ZipCode = "ZIP CODE";
        }

        #region Elements

#pragma warning disable 649, 169

        [FindsBy(How = How.CssSelector, Using = "a[ui-sref='NotificationCenter.ActivationNotifications']")]
        private IWebElement activationNotificationsTab;

        [FindsBy(How = How.CssSelector, Using = "a[ui-sref='NotificationCenter.ActivationNotifications'].tab-title-active")]
        private IWebElement activationNotificationsTabActive;

        [FindsBy(How = How.Id, Using = "notificationType")]
        private IWebElement notificationType;

        [FindsBy(How = How.Id, Using = "notificationTemplate")]
        private IWebElement notificationTemplate;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;


#pragma warning restore 649, 169

        #endregion

        public UiGrid Grid { get; }

        public ActivationNotifications(IWebDriver driver)
            : this(driver, null)
        {
        }

        public ActivationNotifications(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, parentPage)
        {
            Grid = new UiGrid(driver, gridContainer);
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }


        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            FragmentEqual(FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ActivationNotifications] spinner is displayed";
                log.Debug(UnableToLoadMessage);
                return false;
            }

            ElementDisplayed(activationNotificationsTabActive);
            ElementDisplayed(notificationType);
            ElementDisplayed(notificationTemplate);

            return true;
        }

        public ActivationNotifications SelectNotificationType(string value)
        {
            notificationType.Set(value);
            return this;
        }

        public ActivationNotifications SelectNotificationTemplate(string value)
        {
            notificationTemplate.Set(value);
            Grid.Load();
            return this;
        }

        public ActivationNotifications ShowListQualifiedParticipants(string notificationType, string notificationTemplate)
        {
            SelectNotificationType(notificationType);
            SelectNotificationTemplate(notificationTemplate);
            return this;
        }
    }
}