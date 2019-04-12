using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    /// <summary>
    /// Confirmation dialog displayed. Could be with 2 buttons "OK|Cancel" or just as info "Close/OK"
    /// </summary>
    public class ConfirmDialog : Modal<ConfirmDialog>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "button[ng-click='ctrl.okAndRedirect()']")]
        private IWebElement okAndRedirect;

        [FindsBy(How = How.CssSelector, Using = "button[ng-click='ok()']")]
        private IWebElement ok;

        [FindsBy(How = How.CssSelector, Using = "button[ng-click='cancel()']")]
        private IWebElement cancel;

        [FindsBy(How = How.CssSelector, Using = "div[uib-modal-transclude]")]
        private IWebElement body;

#pragma warning restore 649
        #endregion

        public ConfirmDialog(IWebDriver driver, int timeout = 30)
            : base(driver, timeout)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(body);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ConfirmDialog] Spinner is displayed";
                return false;
            }

            return base.EvaluateLoadedStatus();
        }

        // TODO make protected
        protected new void ClickOk()
        {
            ok.ClickOnceReady(); // TODO use Click() ?
        }

        /// <summary>
        /// Click OK and return to main page
        /// </summary>
        public void Ok()
        {
            ClickOk();
            WaitForClose();
        }

        public void OkAndRedirect()
        {
            okAndRedirect.ClickOnceReady(); // TODO use Click() ?
        }

        /// <summary>
        /// Click Cancel and return to main page
        /// </summary>
        public void Cancel()
        {
            cancel.ClickOnceReady(); // TODO use Click()? Use base method?
        }

        public void CtrlOk()
        {
            ClickCtrlOk();
        }

        public void CtrlCancel()
        {
            ClickCancel();
        }
    }
}
