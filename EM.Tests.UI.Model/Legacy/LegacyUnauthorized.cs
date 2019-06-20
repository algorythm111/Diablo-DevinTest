using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Legacy
{
    public class LegacyUnauthorized : BaseLegacyPage<LegacyUnauthorized>
    {
        private const string PATH = "/sys/unauthorized.aspx";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".FormHdrCell")]
        private IWebElement header;

#pragma warning restore 649
        #endregion

        public LegacyUnauthorized(IWebDriver driver)
            : base(driver)
        { }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(header);

            if (header.Text != "Unauthorized Access")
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
