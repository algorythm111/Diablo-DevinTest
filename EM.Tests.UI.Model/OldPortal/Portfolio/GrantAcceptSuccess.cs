using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.OldPortal
{
    public class GrantAcceptSuccess : BaseEmPage<GrantAcceptSuccess>
    {
        const string FRAGMENT = "/grants/grant-accept/success";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement backtogrants;

#pragma warning restore 649
        #endregion

        public GrantAcceptSuccess(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(30))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            log.Debug("Current URL: " + driver.Url);

            this.PathEqual(PortalHelper.PortalPath);
            this.FragmentEqual(FRAGMENT);

            return true;
        }

        protected override void ExecuteLoad()
        {
            // --
        }

        public PortalDashboard GoToDashboard()
        {
            backtogrants.Click();
            return new PortalDashboard(driver).Load();
        }
    }
}
