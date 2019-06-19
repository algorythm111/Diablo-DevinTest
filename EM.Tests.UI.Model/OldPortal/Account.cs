using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.OldPortal
{
    /// <summary>
    /// Page opens after click on link with username at page top
    /// </summary>
    public class Account : BaseEmPage<Account>
    {
        static readonly string FRAGMENT = "/account";
        readonly ILoadableComponent parentPage;

#pragma warning disable 649
        [FindsBy(How = How.CssSelector, Using = "div.txt-page-title")]
        IWebElement pageTitle;
#pragma warning restore 649

        public Account(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PortalHelper.PortalPath);
            this.FragmentEqual(FRAGMENT);

            if (pageTitle.Text != "Account Details")
            {
                UnableToLoadMessage = "[Portal Account] Title not loaded";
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
