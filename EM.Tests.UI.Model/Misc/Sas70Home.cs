using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Misc
{
    public class Sas70Home : BaseEmPage<Sas70Home>
    {
        private const string URL = "https://4129487128391287312.easiadmin.com/Documentation/SAS_70/SAS_70_home.htm";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.TagName)]
        IWebElement h1;

#pragma warning restore 649
        #endregion

        public Sas70Home(IWebDriver driver, string parentHandle)
            : base(driver, TimeSpan.FromSeconds(10), parentHandle)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (!driver.Url.Equals(URL))
            {
                UnableToLoadMessage = "[Sas70Home] Invalid URL";
                return false;
            }

            this.ElementDisplayed(h1);

            if (string.IsNullOrWhiteSpace(Title))
            {
                UnableToLoadMessage = "[Sas70Home] string.IsNullOrWhiteSpace(Title)";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            // no op
        }

        public string Title => h1.Value();
    }
}
