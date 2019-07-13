using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Company
{
    public class CompanyConfigurePortal : SlowLoadableComponentEx<CompanyConfigurePortal>
    {
        private const string PATH = "/em/Settings/Company/Index";
        private const string FRAGMENT = "/ConfigureParticipantPortal";

        public ConfigurePortalLogo CompanyLogo { get; }
        public ConfigurePortalDashboard DashboardSettings { get; }
        public ConfigurePortalPieChartLabels DashboardPieChart { get; }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[is-open='ctrl.companyLogoAndMessagingSection.open']")]
        IWebElement companyLogoContainner;

        [FindsBy(How = How.CssSelector, Using = "[is-open='ctrl.dashboardSettingsSection.open']")]
        IWebElement dashboardSettingsContainner;

        // [FindsBy(How = How.CssSelector, Using = "[is-open='ctrl.portfolioColumnsSection.open']")]
        // IWebElement portfolioColumnsContainner;

        [FindsBy(How = How.CssSelector, Using = "[is-open='ctrl.dashboardPieChartSection.open']")]
        IWebElement dashboardPieChartContainner;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;

        public CompanyConfigurePortal(IWebDriver driver, ILineWriter output)
            : this(driver, output, null) { }

        public CompanyConfigurePortal(IWebDriver driver, ILineWriter output, ILoadableComponent parentPage)
            : base(driver, output, TimeSpan.FromSeconds(30))
        {
            PageFactory.InitElements(driver, this);

            this.parentPage = parentPage;

            CompanyLogo = new ConfigurePortalLogo(companyLogoContainner, output);
            DashboardSettings = new ConfigurePortalDashboard(dashboardSettingsContainner, output);
            DashboardPieChart = new ConfigurePortalPieChartLabels(dashboardPieChartContainner, output);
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
            this.PathEqual(driver, PATH);
            this.FragmentEqual(driver, FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[CompanyConfigurePortal] Spinner is displayed";
                return false;
            }

            return true;
        }
    }
}
