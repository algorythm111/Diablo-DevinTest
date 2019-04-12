using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Misc
{
    public class EsppHelpHome : BaseEmPage<EsppHelpHome>
    {
        private const string PATH = "/em/help_espp/Content/ESPP%20Home.htm";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "search-field")]
        private IWebElement searchField;

        [FindsBy(How = How.ClassName, Using = "search-submit")]
        private IWebElement searchSubmit;

#pragma warning restore 649
        #endregion

        public EsppHelpHome(IWebDriver driver, string parentHandle)
            : base(driver, parentHandle)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            ElementDisplayed(searchField);
            ElementDisplayed(searchSubmit);
            return true;
        }

        protected override void ExecuteLoad()
        {
            // no op
        }
    }
}
