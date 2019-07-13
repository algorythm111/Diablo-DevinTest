using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Help
{
    public class EmHelpPage : BaseEmPage<EmHelpPage>
    {
        private const string PATH_START = "/em/help/Content/";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "nav.tab-bar")]
        private IWebElement titleBar;

        [FindsBy(How = How.CssSelector, Using = ".main-section [data-mc-content-body] #contentBody")]
        private IWebElement contentBody;

        [FindsBy(How = How.ClassName, Using = "search-field")]
        private IWebElement searchField;

        [FindsBy(How = How.ClassName, Using = "search-submit")]
        private IWebElement searchSubmit;

        [FindsBy(How = How.CssSelector, Using = ".main-section [data-mc-content-body] #contentBody h1")]
        private IWebElement titleElement;

#pragma warning restore 649
        #endregion

        public string Title => titleElement.Value();

        public EmHelpPage(IWebDriver driver, string parentHandle)
            : base(driver, parentHandle)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathContains(PATH_START);
            //ElementDisplayed(titleBar);
            ElementDisplayed(contentBody);
            ElementDisplayed(searchField);
            ElementDisplayed(searchSubmit);

            return true;
        }

        protected override void ExecuteLoad()
        {
        }
    }
}
