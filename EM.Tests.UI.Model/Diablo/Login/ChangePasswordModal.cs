using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.Login
{
    // Page was migrated in 'blind' mode - without real page verifications, so please use it carefully
    public class ChangePasswordModal : Modal<ChangePasswordModal>
    {
        #region Elements
#pragma warning disable 649
        [FindsBy(How = How.Id)]
        private IWebElement loginId;

        [FindsBy(How = How.Id)]
        private IWebElement currentPassword;

        [FindsBy(How = How.Id)]
        private IWebElement newPassword;

        [FindsBy(How = How.Id)]
        private IWebElement confirmPassword;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.ok()']")]
        private IWebElement changePasswordButton;

#pragma warning restore 649
        #endregion

        public ChangePasswordModal(IWebDriver driver) : base(driver)
        {
        }


        protected override void ExecuteLoad()
        {
            // no-op
        }

        public string LoginId => loginId.Value();
        public string CurrentPassword => currentPassword.Value();
        public string NewPassword => newPassword.Value();
        public string ConfirmPassword => confirmPassword.Value();

        public ChangePasswordModal EnterLoginId(string value)
        {
            loginId.Set(value);
            return this;
        }

        public ChangePasswordModal EnterCurrentPassword(string value)
        {
            currentPassword.Set(value);
            return this;
        }

        public ChangePasswordModal EnterNewPassword(string value)
        {
            newPassword.Set(value);
            return this;
        }

        public ChangePasswordModal EnterConfirmPassword(string value)
        {
            confirmPassword.Set(value);
            return this;
        }

        private void ClickChangePassword()
        {
            changePasswordButton.Click();
        }

        public void ChangePassword()
        {
            ClickChangePassword();
            throw new NotImplementedException();
        }

        public Alert ChangePasswordExpectingError()
        {
            ClickChangePassword();
            DiabloHelper.WaitForUniversalSpinner(driver);
            return new Alert(driver).ExpectingError().Load();
        }
    }
}
