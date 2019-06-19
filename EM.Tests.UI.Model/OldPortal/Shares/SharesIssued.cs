using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.OldPortal
{
    public class SharesIssued : BaseEmPage<SharesIssued>
    {
        #region Elements
#pragma warning disable 649
        [FindsBy(How = How.CssSelector, Using = "div.txt-page-title")]
        IWebElement pageTitle;
#pragma warning restore 649
        #endregion

        static readonly string FRAGMENT = "/shares";
        readonly ILoadableComponent parentPage;

        public SharesIssued(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            log.Debug("Current URL: " + driver.Url);

            this.PathEqual(PortalHelper.PortalPath);
            this.FragmentEqual(FRAGMENT);

            if (pageTitle.Text == "Blocked Shares Issued Tab")
            {
                UnableToLoadMessage = "[Portal SharesIssued] Title not loaded";
                return false;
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
    }
}
