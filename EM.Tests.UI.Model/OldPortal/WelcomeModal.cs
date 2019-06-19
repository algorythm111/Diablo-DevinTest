using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.OldPortal
{
    public class WelcomeModal : Modal<WelcomeModal>
    {

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "input[ng-model='dontshowagain.selected']")]
        private IWebElement gotIt;

        [FindsBy(How = How.CssSelector, Using = ".modal-content [ng-click='close()']")]
        private IWebElement close;

#pragma warning restore 649
        #endregion

        public WelcomeModal(IWebDriver driver)
            : base(driver)
        {
        }

        public void ClickContinueToSite()
        {
            close.Click();
        }

        public bool Displayed()
        {
            //  close.WaitDisplayed(1);
            return close.IsDisplayed();
        }

        public WelcomeModal CheckGotIt()
        {
            if (gotIt.Selected != true) gotIt.Click();
            return this;
        }
    }
}
