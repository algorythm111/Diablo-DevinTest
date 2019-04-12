using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication
{
    public class NotificationsDashboard : BaseEmPage<NotificationsDashboard>
    {
        private const string PATH = "/em/Administration/Communication/Index";
        private const string FRAGMENT = "/NotificationCenter/Dashboard";

        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveDashboardSetting()']")]
        private IWebElement saveDashboardSetting;

        [FindsBy(How = How.Id)]
        private IWebElement masterCheck;

        [FindsBy(How = How.Id, Using = "preference-0")]
        private IWebElement optionCreationNotificationCheck;

        [FindsBy(How = How.Id, Using = "preference-18")]
        private IWebElement nextTaxableEventNotificationCheck;

        [FindsBy(How = How.CssSelector, Using = "label[for='masterCheck']")]
        private IWebElement masterCheckLabel;

        [FindsBy(How = How.CssSelector, Using = "[ui-sref='NotificationCenter.Dashboard']")]
        private IWebElement notificationDashboardTab;

        [FindsBy(How = How.CssSelector, Using = "[ui-sref='NotificationCenter.CustomNotifications']")]
        private IWebElement customNotificationsTab;

#pragma warning restore 649, 169
        #endregion

        private readonly ILoadableComponent parentPage;

        public NotificationsDashboard(IWebDriver driver)
            : this(driver, null) { }

        public NotificationsDashboard(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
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
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(masterCheckLabel);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[NotificationsDashboard] Spinner is displayed";
                return false;
            }

            return true;
        }

        public bool SaveDisplayed => saveDashboardSetting.IsDisplayed();

        public NotificationsDashboard Save()
        {
            saveDashboardSetting.ScrollIntoView(false).Click();
            new Alert(driver).ExpectingSucccess().Load();
            return new NotificationsDashboard(driver).Load();
        }

        public CheckboxElement MasterCheck => new CheckboxElement(masterCheck);
        public CheckboxElement OptionCreationNotificationCheck => new CheckboxElement(optionCreationNotificationCheck);
        public CheckboxElement NextTaxableEventNotificationCheck => new CheckboxElement(nextTaxableEventNotificationCheck);
    }
}
