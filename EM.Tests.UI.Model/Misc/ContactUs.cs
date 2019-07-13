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

        //[FindsBy(How = How.CssSelector, Using = ".tab-frame > h4")]
        //private IWebElement h4;

        [FindsBy(How = How.CssSelector, Using = ".main > .hero h1")]
        private IWebElement h1;

        //[FindsBy(How = How.CssSelector, Using = ".wp-image-6844")]
        //private IWebElement wpImage;

        [FindsBy(How = How.Name, Using = "First Name")]
        private IWebElement firstName;

        [FindsBy(How = How.CssSelector, Using = ".ao-submit-block button")]
        private IWebElement submit;

        [FindsBy(How = How.CssSelector, Using = ".contact_frm .hs-form-iframe")]
        private IWebElement contactFormFrame;

#pragma warning restore 649
        #endregion

        public ContactUs(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(30))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            //ElementDisplayed(submit);
            //ElementDisplayed(firstName);
            //ElementDisplayed(h4);
            //ElementDisplayed(wpImage);
            ElementDisplayed(h1);
            ElementDisplayed(contactFormFrame);

            return true;
        }

        protected override void ExecuteLoad()
        {
            // no-op
        }

        public bool FirstNameDisplayed => firstName.IsDisplayed();
        public bool SubmitDisplayed => submit.IsDisplayed();
    }
}
