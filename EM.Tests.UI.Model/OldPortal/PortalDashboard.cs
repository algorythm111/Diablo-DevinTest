using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.OldPortal
{
    public class PortalDashboard : BaseEmPage<PortalDashboard>
    {
        private static readonly string FRAGMENT = "/dashboard";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "div.txt-page-title")]
        IWebElement pageTitle;

        [FindsBy(How = How.CssSelector, Using = "th[ng-if='acctSvc.company.showChartValues']")]
        IWebElement estimatedValueHeader;

        [FindsBy(How = How.CssSelector, Using = "td[ng-if='acctSvc.company.showChartValues']")]
        IList<IWebElement> estimatedValueRows;

        [FindsBy(How = How.CssSelector, Using = "div[ng-controller='chartCtrl']")]
        IWebElement pieChartWidget;

        [FindsBy(How = How.CssSelector, Using = "div[ng-controller='dashboardTasksCtrl']")]
        IWebElement actionsWidget;

        [FindsBy(How = How.CssSelector, Using = "div[ng-controller='dashboardActivitiesCtrl']")]
        IWebElement activityWidget;

        [FindsBy(How = How.CssSelector, Using = "div[ng-controller='dashboardNewsCtrl']")]
        IWebElement newsWidget;

        [FindsBy(How = How.CssSelector, Using = "[st-table='displayedCollections.chartData']")]
        [FindsBy(How = How.CssSelector, Using = "[ng-repeat='row in displayedCollections.chartData']")]
        IList<IWebElement> chartData;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;
        readonly bool suppressWelcomeModal;

        public PortalDashboard(IWebDriver driver) : this(driver, null) { }

        public PortalDashboard(IWebDriver driver, ILoadableComponent parentPage, bool suppressWelcomeModal = true)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.suppressWelcomeModal = suppressWelcomeModal;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PortalHelper.PortalPath);
            this.FragmentEqual(FRAGMENT);

            if (pageTitle.Text.Trim() != "Dashboard")
            {
                UnableToLoadMessage = "[PortalDashboard] Invalid Title: " + pageTitle.Text;
                return false;
            }

            if (PortalHelper.IsPortalSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[PortalDashboard] Spinner is displayed";
                return false;
            }

            if (!chartData.Any())
            {
                UnableToLoadMessage = "[PortalDashboard] !chartData.Any()";
                return false;
            }

            if (suppressWelcomeModal)
            {
                var modal = new WelcomeModal(driver);
                System.Threading.Thread.Sleep(1000);
                if (modal.Displayed())
                {
                    UnableToLoadMessage = "[PortalDashboard] WelcomeModal is displayed";
                    modal.CheckGotIt();
                    modal.ClickContinueToSite();
                    return false;
                }
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.OpenPortal(FRAGMENT);
            }
        }

        public bool PieChartDisplayed => pieChartWidget.IsDisplayed();
        public bool EstimatedDisplayed => estimatedValueHeader.IsDisplayed() && estimatedValueRows.Count > 0;
        public bool ActionsDisplayed => actionsWidget.IsDisplayed();
        public bool ActivityDisplayed => activityWidget.IsDisplayed();
        public bool NewsDisplayed => newsWidget.IsDisplayed();

        public IReadOnlyList<ActionsWidgetItem> Actions =>
            actionsWidget.FindElements(By.CssSelector("[ng-repeat='t in tasks']")).
            Select(e => new ActionsWidgetItem(driver, e)).ToList().AsReadOnly();

        public class ActionsWidgetItem
        {
            readonly IWebDriver driver;
            readonly IWebElement element;

            public string TaskText => element.FindElement(By.CssSelector(".col-lg-9")).GetNodeText().Trim();
            public string ActionText => element.FindElement(By.CssSelector(".col-lg-3 a")).GetNodeText().Trim();

            public ActionsWidgetItem(IWebDriver driver, IWebElement element)
            {
                this.element = element;
                this.driver = driver;
            }
        }
    }
}