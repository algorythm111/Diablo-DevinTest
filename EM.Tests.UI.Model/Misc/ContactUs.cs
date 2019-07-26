using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Misc
{
    public class ContactUs : BaseEmPage<ContactUs>
    {
        private const string PATH = "/contact-us/";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".main > .hero h1")]
        private IWebElement h1;

        [FindsBy(How = How.CssSelector, Using = ".contact_frm .hs-form-iframe")]
        private IWebElement contactFormFrame;

        [FindsBy(How = How.CssSelector, Using = ".site-main .page .entry-content")]
        private IWebElement entryContent;

#pragma warning restore 649
        #endregion

        public ContactUs(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(30))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            ElementDisplayed(h1);
            ElementDisplayed(entryContent);

            return true;
        }

        protected override void ExecuteLoad()
        {
            // no-op
        }

        public bool ContactFormDisplayed => contactFormFrame.IsDisplayed();
    }
}
