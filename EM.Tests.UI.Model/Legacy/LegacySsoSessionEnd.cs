using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Legacy
{
    public class LegacySsoSessionEnd : BaseLegacyPage<LegacySsoSessionEnd>
    {
        private const string PATH = "/sys/sso/sessionend.aspx";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".FormHdrCell")]
        private IWebElement header;

#pragma warning restore 649
        #endregion

        public LegacySsoSessionEnd(IWebDriver driver)
            : base(driver)
        { }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(header);

            if (header.Text != "Session Ended")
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
