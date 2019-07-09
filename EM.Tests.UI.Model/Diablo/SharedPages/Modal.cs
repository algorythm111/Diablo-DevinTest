using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    public abstract class Modal<T> : BaseEmPage<T> where T : BaseEmPage<T>
    {
        private const int ANIMATION_TIMEOUT = 30;

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "modal-backdrop")]
        private IWebElement modalBackdrop;

        [FindsBy(How = How.ClassName, Using = "modal-body")]
        private IWebElement modalBody;

        [FindsBy(How = How.ClassName, Using = "modal-content")]
        private IWebElement modalContent;

        [FindsBy(How = How.ClassName, Using = "modal-title")]
        private IWebElement modalTitle;

        [FindsBy(How = How.XPath, Using = "//*[contains(@class, ' in-add') or contains(@class, ' in-remove') or contains(@class, ' leave-active')]")]
        private IWebElement fadeElement;


        // Buttons
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.close()']")]
        private IWebElement closeButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.exit()']")]
        private IWebElement exitButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.exitModal()']")]
        private IWebElement exitModalButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.save()']")]
        private IWebElement saveButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.submit()']")]
        private IWebElement submitButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ok()']")]
        private IWebElement okButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.ok()']")]
        private IWebElement ctrlOk;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.continue()']")]
        private IWebElement continueButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.cancel()']")]
        private IWebElement cancelButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveAndClose()']")]
        private IWebElement saveAndCloseButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.saveAndExit()']")]
        private IWebElement saveAndExitButton;

#pragma warning restore 649
        #endregion

        protected Modal(IWebDriver driver, int openTimeoutInSec = ANIMATION_TIMEOUT)
            : base(driver, TimeSpan.FromSeconds(openTimeoutInSec))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (IsModalAnimating())
            {
                UnableToLoadMessage = "[Modal] is animating";
                return false;
            }
            if (!IsModalContentDisplayed())
            {
                UnableToLoadMessage = "[Modal] content is not displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            // no-op
        }

        public override void Dispose()
        {
            new Actions(driver).SendKeys(Keys.Escape).Perform();
            WaitForClose();
            base.Dispose();
        }

        public string ModalTitle => modalTitle.Value();
        public string ModalBodyText => modalBody.Value();
        public bool IsCloseButtonDisplayed => closeButton.IsDisplayed();
        public bool IsExitButtonDisplayed => exitButton.IsDisplayed();
        public bool IsSaveButtonDisplayed => saveButton.IsDisplayed();
        public bool IsSubmitButtonDisplayed => submitButton.IsDisplayed();
        public bool IsOkButtonDisplayed => okButton.IsDisplayed();
        public bool IsCtrlOkDisplayed => ctrlOk.IsDisplayed();
        public bool IsCancelButtonDisplayed => cancelButton.IsDisplayed();
        public bool IsSaveAndCloseButtonDisplayed => saveAndCloseButton.IsDisplayed();
        public bool IsSaveAndExitButtonDisplayed => saveAndExitButton.IsDisplayed();

        protected bool IsModalContentDisplayed()
        {
            var modalContentDisplayed = modalContent.IsDisplayed();
            log.Debug($"Modal.modalContentDisplayed = {modalContentDisplayed}");
            return modalContentDisplayed;
        }

        protected bool IsModalAnimating()
        {
            var status = fadeElement.IsDisplayed();
            log.Debug($"Modal.IsModalAnimating = {status}");
            return status;
        }

        protected bool IsModalBackdropAttached()
        {
            var modalBackdropAttached = modalBackdrop.IsEnabled();
            log.Debug($"Modal.modalBackdropAttached = {modalBackdropAttached}");
            return modalBackdropAttached;
        }

        /// <summary>
        /// Waits for modal's fading in/out animation.
        /// </summary>
        protected virtual void WaitForClose(int timeoutInSeconds = ANIMATION_TIMEOUT)
        {
            log.Debug("Modal.WaitForClose()");
            Thread.Sleep(500); // TODO debug

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
            wait.Message = "Waiting for the modal dialog to close";
            wait.Until(e => !IsModalContentDisplayed() && !IsModalAnimating() && !IsModalBackdropAttached());

            log.Debug("Modal closed!");
        }

        protected void ClickSave()
        {
            saveButton.ClickOnceReady();
            WaitForClose();
        }

        protected Alert ClickSaveExpectingAlert()
        {
            saveButton.ClickOnceReady();
            Alert.WaitSpinning(driver);
            return new Alert(driver).Load();
        }

        protected void ClickOk()
        {
            okButton.Click();
            WaitForClose();
        }

        protected void ClickCtrlOk()
        {
            ctrlOk.Click();
            WaitForClose();
        }

        protected void ClickContinue()
        {
            continueButton.Click();
            WaitForClose();
        }

        protected void ClickExit()
        {
            exitButton.Click();
            WaitForClose();
        }

        protected void ClickExitModal()
        {
            exitModalButton.Click();
            WaitForClose();
        }

        protected void ClickClose()
        {
            closeButton.Click();
            WaitForClose();
        }

        protected void ClickSaveAndExit()
        {
            saveAndExitButton.Click();
            WaitForClose();
        }

        protected void ClickSaveAndClose()
        {
            saveAndCloseButton.Click();
            WaitForClose();
        }

        protected Alert ClickSaveAndCloseExpectingAlert()
        {
            saveAndCloseButton.Click();
            Alert.WaitSpinning(driver);
            return new Alert(driver).Load();
        }

        [Obsolete("Use ClickSaveAndClose()")]
        protected void ClickSaveAndCloseClick()
        {
            saveAndCloseButton.ClickOnceReady();
        }

        protected void ClickCancel()
        {
            cancelButton.ClickOnceReady();
            WaitForClose();
        }

        protected void ClickSubmit()
        {
            submitButton.Click();
            WaitForClose();
        }
    }
}
