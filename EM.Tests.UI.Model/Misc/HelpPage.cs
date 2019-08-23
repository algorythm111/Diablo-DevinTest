using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Misc
{
    public class HelpPage : BaseEmPage<HelpPage>
    {
        private const string PATH = "/em/help/Content/";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "search-field")]
        private IWebElement searchField;

        [FindsBy(How = How.ClassName, Using = "search-submit")]
        private IWebElement searchSubmit;

        [FindsBy(How = How.TagName)]
        IWebElement h1;

#pragma warning restore 649
        #endregion

        public string Title => h1.Value();

        public HelpPage(IWebDriver driver, string parentHandle)
            : base(driver, parentHandle)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathContains(PATH);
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
