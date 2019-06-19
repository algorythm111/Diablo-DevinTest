using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.OldPortal
{
    /// <summary>
    /// Page opens after click on 'Contact' link in page footer
    /// </summary>
    public class Contact : BaseEmPage<Contact>
    {
        const string FRAGMENT = "/contact";

        readonly ILoadableComponent parentPage;

#pragma warning disable 649
        [FindsBy(How = How.CssSelector, Using = "div.txt-page-title")]
        IWebElement pageTitle;
#pragma warning restore 649

        public Contact(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PortalHelper.PortalPath);
            this.FragmentEqual(FRAGMENT);

            if (pageTitle.Text != "Contact Information")
            {
                UnableToLoadMessage = "[PortalContact] Invalid Title";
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
