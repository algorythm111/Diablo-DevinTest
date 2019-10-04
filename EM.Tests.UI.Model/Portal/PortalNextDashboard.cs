using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.OldPortal;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Portal
{
    public class PortalNextDashboard : BaseEmPage<PortalNextDashboard>
    {
        private const string PATH = "/sys/ParticipantPortal2/";
        private const string FRAGMENT = "/dashboard";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.TagName, Using = "app-dashboard")]
        private IWebElement appdashboard;

        [FindsBy(How = How.CssSelector, Using = "#breadcrumbs h5")]
        private IWebElement breadcrumbs;

#pragma warning restore 649
        #endregion

        public string BreadcrumbsText => breadcrumbs.Value();

        public PortalNextDashboard(IWebDriver driver) : this(driver, null) { }

        public PortalNextDashboard(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, parentPage)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            FragmentEqual(FRAGMENT);
            ElementDisplayed(breadcrumbs);

            if (BreadcrumbsText != "Dashboard")
            {
                SetUnableToLoadMessage($"BreadcrumbsText == \"{BreadcrumbsText}\"");
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        public PortalDashboard OldPortal()
        {
            driver.Open("/sys/ParticipantPortal/Default.html", "/dashboard", "suid=" + driver.LocalStorage().GetItem("suid"));
            return new PortalDashboard(driver).Load();
        }
    }
}
