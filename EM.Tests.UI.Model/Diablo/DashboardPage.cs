using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Help;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Misc;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Home.Enums;

namespace EM.Tests.UI.Model.Diablo
{
    public class DashboardPage : BaseEmPage<DashboardPage>
    {
        private const string PATH = "/em/Dashboard/Index";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement dashboad;

        [FindsBy(How = How.CssSelector, Using = "[ng-if='headerCtrl.state.companyName']")]
        private IWebElement companyName;

        #region Announcements

        [FindsBy(How = How.TagName, Using = "widget-announcement")]
        private IWebElement widgetAnnouncement;

        [FindsBy(How = How.CssSelector, Using = "widget-announcement img")]
        private IWebElement widgetAnnouncementImg;

        [FindsBy(How = How.CssSelector, Using = "widget-announcement a")]
        private IWebElement widgetAnnouncementAnchor;

        [FindsBy(How = How.CssSelector, Using = "widget-announcement .widget-card [ng-repeat='item in vm.messages'] > .ng-binding")]
        private IList<IWebElement> widgetAnnouncementMessages;

        #endregion

        #region ShareBalance

        [FindsBy(How = How.TagName, Using = "widget-share-balance")]
        private IWebElement widgetShareBalance;

        [FindsBy(How = How.XPath, Using = "//widget-share-balance//a[contains(@href, '/em/Settings/Plan/Detail/')]")]
        private IList<IWebElement> plans;

        #endregion

        #region News

        [FindsBy(How = How.CssSelector, Using = "widget-text[template-name='news']")]
        private IWebElement newsWidget;

        [FindsBy(How = How.XPath, Using = "//widget-text//a[contains(@href, 'equity-management-bootcamp')]")]
        private IWebElement bootcampLink;

        [FindsBy(How = How.CssSelector, Using = "widget-text[template-name='news'] .widget-card [ng-repeat='item in vm.messages'] > .ng-binding")]
        private IList<IWebElement> widgetNewsMessages;

        #endregion

        #region Alerts

        [FindsBy(How = How.CssSelector, Using = "widget-text[template-name='alerts']")]
        private IWebElement alertsWidget;

        [FindsBy(How = How.XPath, Using = "//widget-text//a[contains(@href, 'SAS_70/SAS_70_home.htm')]")]
        private IWebElement sas70home;

        [FindsBy(How = How.XPath, Using = "//widget-text//a[contains(@href, 'soc_sec_docs.htm')]")]
        private IWebElement soc_sec_docs;

        [FindsBy(How = How.CssSelector, Using = "widget-text[template-name='alerts'] .widget-card [ng-repeat='item in vm.messages'] > .ng-binding")]
        private IList<IWebElement> widgetAlertsMessages;

        #endregion

        #region Milestones

        [FindsBy(How = How.CssSelector, Using = "widget-espp-milestones")]
        private IWebElement widgetEsppMilestones;

        [FindsBy(How = How.CssSelector, Using = "widget-espp-milestones .widget-card [ng-repeat='item in vm.messages'] > .ng-binding")]
        private IList<IWebElement> widgetMilestonesMessages;

        [FindsBy(How = How.CssSelector, Using = "widget-espp-milestones [ng-repeat='item in vm.data']")]
        private IList<IWebElement> widgetMilestoreRecords;

        #endregion

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public IReadOnlyList<string> WidgetNewsMessages => widgetNewsMessages.Select(e => e.Text).ToList().AsReadOnly();
        public IReadOnlyList<string> WidgetAnnouncementMessages => widgetAnnouncementMessages.Select(e => e.Text).ToList().AsReadOnly();
        public IReadOnlyList<string> WidgetAlertsMessages => widgetAlertsMessages.Select(e => e.Text).ToList().AsReadOnly();
        public IReadOnlyList<string> WidgetMilestonesMessages => widgetMilestonesMessages.Select(e => e.Text).ToList().AsReadOnly();

        public IReadOnlyList<MilestoneMessage> MilestoneMessages => widgetMilestoreRecords.Select(e => new MilestoneMessage(driver, e)).ToList().AsReadOnly();

        public IReadOnlyList<string> WidgetMessages(WidgetEnum widget) =>
            widget == WidgetEnum.Alt ? WidgetAlertsMessages :
            widget == WidgetEnum.Amt ? WidgetAnnouncementMessages :
            //widget == WidgetEnum.Lgy ? WidgetWelcomeMessages :
            widget == WidgetEnum.Mile ? WidgetMilestonesMessages :
            widget == WidgetEnum.Nws ? WidgetNewsMessages :
            null;

        public DashboardPage(IWebDriver driver)
            : this(driver, null) { }

        public DashboardPage(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(dashboad);
            this.ElementDisplayed(companyName);

            if (!TitleBar.Displayed || !TitleBar.Text.Contains("Dashboard"))
            {
                UnableToLoadMessage = "[DashboardPage] Missing title bar";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[DashboardPage] Spinner is displayed";
                return false;
            }

            // Dismiss the "Scheduled Maintenance" modal message or the message bar at the bottom of the page.
            //driver.DismissPendoMessages();

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH);
            }
        }

        public bool AnnouncementsWidgetDisplayed => widgetAnnouncement.IsDisplayed();

        public bool ShareBalanceWidgetDisplayed => widgetShareBalance.IsDisplayed();

        public bool NewsWidgetDisplayed => newsWidget.IsDisplayed();

        public bool AlertsWidgetDisplayed => alertsWidget.IsDisplayed();

        public bool MilestonesWidgetDisplayed => widgetEsppMilestones.IsDisplayed();

        public string CompanyName => companyName.Text;

        public bool AnnouncementsBoxLoaded => widgetAnnouncementImg.IsImageLoaded();

        public string AnnouncementsImageSource => widgetAnnouncementImg.GetAttribute("src");

        public NewExperResource OpenExperienceResource()
        {
            var currentHandle = driver.CurrentWindowHandle;
            var newHandle = new PopupWindowFinder(driver).Click(widgetAnnouncementAnchor);
            driver.SwitchTo().Window(newHandle);
            return new NewExperResource(driver, currentHandle, null);
        }

        public PlanDetailsGeneral OpenPlan(int index)
        {
            plans[index].Click();
            return new PlanDetailsGeneral(driver).Load();
        }

        public EquityManagementBootcamp OpenBootCampPage()
        {
            var currentHandle = driver.CurrentWindowHandle;
            var newHandle = new PopupWindowFinder(driver).Invoke(ClickBootcampLink);
            driver.SwitchTo().Window(newHandle);
            return new EquityManagementBootcamp(driver, currentHandle);
        }

        public HelpPage OpenSOC1()
        {
            var currentHandle = driver.CurrentWindowHandle;
            var newHandle = new PopupWindowFinder(driver).Invoke(ClickSocSecDocs);
            driver.SwitchTo().Window(newHandle);
            return new HelpPage(driver, currentHandle).Load();
        }

        private void ClickBootcampLink()
        {
            bootcampLink.ScrollIntoView().Click();
        }

        private void ClickSas70home()
        {
            sas70home.ScrollIntoView().Click();
        }

        private void ClickSocSecDocs()
        {
            soc_sec_docs.ScrollIntoView().Click();
        }

        public class MilestoneMessage : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.TagName)]
            private IWebElement a;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(2)")]
            private IWebElement td;

#pragma warning restore 649
            #endregion

            public MilestoneMessage(IWebDriver driver, IWebElement element)
                : base(element) { }

            public DateTime Date => DiabloHelper.ParseDate(a.Value());
            public string Message => td.Value();
        }
    }
}
