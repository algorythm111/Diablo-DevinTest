using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    /// <summary>
    /// Represents the Unauthorized and Unexpected Error pages
    /// </summary>
    public class ErrorPage : BaseEmPage<ErrorPage>
    {
        private const string PATH_PATTERN = "(?i)/em/error/(unauthorized|unexpectederror)";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "body > h2, .FormHdr")]
        [FindsBy(How = How.CssSelector, Using = ".certent-main-content > .container-fluid > div > h2")]
        private IWebElement headerElement;

        [FindsBy(How = How.CssSelector, Using = "body > b, .FormInstr")]
        [FindsBy(How = How.CssSelector, Using = ".certent-main-content > .container-fluid > div > b")]
        private IWebElement messageElement;

#pragma warning restore 649
        #endregion

        private readonly string path;
        private readonly string fragment;

        public ErrorPage(IWebDriver driver, string pathAndFragment)
            : base(driver, TimeSpan.FromSeconds(15))
        {
            if (null != pathAndFragment)
            {
                var array = pathAndFragment.Split('#');
                path = array[0];
                if (array.Length > 1) fragment = array[1];
            }
        }

        protected override void ExecuteLoad()
        {
            if (null != path) driver.Open(path, fragment);
        }

        protected override bool EvaluateLoadedStatus()
        {
            var path = new UriBuilder(driver.Url).Path;
            if (path.Equals("/em/error/unexpectederror", StringComparison.InvariantCultureIgnoreCase) ||
                path.Equals("/em/error/unauthorized", StringComparison.InvariantCultureIgnoreCase) ||
                driver.Title == "Unexpected Error")
            {
                return true;
            }

            this.ElementDisplayed(headerElement);
            this.ElementDisplayed(messageElement);

            return true;
        }

        public new bool IsLoaded => base.IsLoaded;

        public string Header => headerElement.Text;
        public string Message => messageElement.Text;
    }
}
