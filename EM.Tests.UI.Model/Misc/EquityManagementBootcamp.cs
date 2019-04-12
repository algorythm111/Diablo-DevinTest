using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Misc
{
    public class EquityManagementBootcamp : BaseEmPage<EquityManagementBootcamp>
    {
        private static string URL = "http://insight.certent.com/acton/media/30815/equity-management-bootcamp";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.TagName)]
        private IWebElement h2;

#pragma warning restore 649
        #endregion

        public EquityManagementBootcamp(IWebDriver driver, string parentHandle)
            : base(driver, parentHandle)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (!driver.Url.Equals(URL))
            {
                UnableToLoadMessage = $"[{GetType().Name}] Invalid URL";
                return false;
            }

            if (!driver.GetReadyState().Equals("complete", StringComparison.OrdinalIgnoreCase))
            {
                UnableToLoadMessage = $"[{GetType().Name}] readyState != complete";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            // no op
        }

        public string Title => h2.Value();
    }
}
