using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Portal2
{
    public abstract class ModalWindow<T> : Portal2BasePage<T>, IDisposable where T : Portal2BasePage<T>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.TagName, Using = "ngb-modal-window")]
        private IWebElement ngbModalWindow;

        [FindsBy(How = How.ClassName, Using = "modal-header")]
        private IWebElement modalHeader;

        [FindsBy(How = How.ClassName, Using = "modal-body")]
        private IWebElement modalBody;

        [FindsBy(How = How.ClassName, Using = "modal-footer")]
        private IWebElement modalFooter;

        [FindsBy(How = How.ClassName, Using = "modal-title")]
        private IWebElement modalTitle;

        [FindsBy(How = How.CssSelector, Using = ".modal-header > button.close")]
        private IWebElement closeButton;

#pragma warning restore 649
        #endregion

        protected ModalWindow(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            ElementDisplayed(ngbModalWindow);
            ElementDisplayed(modalHeader);
            ElementDisplayed(modalBody);
            ElementDisplayed(modalFooter);
            ElementDisplayed(modalTitle);

            return true;
        }

        protected override void ExecuteLoad()
        {
            // no-op
        }

        public override void Dispose()
        {
            new Actions(driver).SendKeys(Keys.Escape).Perform();
            base.Dispose();
        }

        public string ModalTitle => modalTitle.Value();
        public string ModalBody => modalBody.Value();

        public void X()
        {
            closeButton.Click();
        }
    }
}
