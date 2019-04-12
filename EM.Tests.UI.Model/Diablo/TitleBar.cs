using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo
{
    public class TitleBar : BaseComponent
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".title-bar-container > .title-bar")]
        private IWebElement titleBar;

#pragma warning restore 649
        #endregion

        public TitleBar(IWebDriver driver)
            : base(driver)
        {

        }

        public bool Displayed => titleBar.IsDisplayed();

        public string Text => titleBar.Value();
    }
}
