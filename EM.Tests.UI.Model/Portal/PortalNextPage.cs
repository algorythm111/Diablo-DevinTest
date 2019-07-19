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
    public class PortalNextPage : BaseEmPage<PortalNextPage>
    {
        private const string PATH = "/sys/ParticipantPortal2/";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".navbar-nav")]
        private IWebElement navbar;

#pragma warning restore 649
        #endregion

        public PortalNextPage(IWebDriver driver) : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            ElementDisplayed(navbar);

            return true;
        }

        protected override void ExecuteLoad()
        {
        }

        public PortalDashboard OldPortal()
        {
            driver.Open("/sys/ParticipantPortal/Default.html", "/dashboard", "suid=" + driver.LocalStorage().GetItem("suid"));
            return new PortalDashboard(driver).Load();
        }
    }
}
