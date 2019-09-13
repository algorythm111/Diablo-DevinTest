using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Legacy
{
    public class LegacyAuthorizationFailed : BaseLegacyPage<LegacyAuthorizationFailed>
    {
        private const string PATH = "/sys/sso/authfailed.aspx";

        #region Elements

#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".FormHdrCell")]
        private IWebElement header;

#pragma warning restore 649

        #endregion

        public LegacyAuthorizationFailed(IWebDriver driver)
            : base(driver)
        { }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(header);

            if (header.Text != "Authorization Failed")
            {
                UnableToLoadMessage = $"Header is \"{header.Text}\"";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
        }
    }
}