using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Login
{
    public class ChangePasswordBox : BaseEmPage<ChangePasswordBox>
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
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.changePassword()']")]
        IWebElement changePassword;
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.goToLogin()']")]
        IWebElement goToLogin;
        [FindsBy(How = How.ClassName, Using = "login-error")]
        IWebElement loginError;

#pragma warning restore 649
        #endregion

        public ChangePasswordBox(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(30))
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            log.Debug("ChangePassword.EvaluateLoadedStatus()");
            this.ElementDisplayed(loginId);
            log.Debug("[ChangePassword] Loaded!");
            return true;
        }

        protected override void ExecuteLoad()
        {
            // no-op
        }

        public bool LoginErrorDisplayed => loginError.IsDisplayed();
        public string LoginError => loginError.Value();

        public ChangePasswordBox EnterLoginId(string value)
        {
            loginId.Set(value);
            return this;
        }

        public ChangePasswordBox EnterCurrentPassword(string value)
        {
            currentPassword.Set(value);
            return this;
        }

        public ChangePasswordBox EnterNewPassword(string value)
        {
            newPassword.Set(value);
            return this;
        }

        public ChangePasswordBox EnterConfirmPassword(string value)
        {
            confirmPassword.Set(value);
            return this;
        }

        public void ClickChangePassword()
        {
            changePassword.Click();
        }

        public ChangePasswordBox ChangePassword()
        {
            ClickChangePassword();
            new WebDriverWait(driver, TimeSpan.FromSeconds(15)).Until(ExpectedConditions.ElementToBeClickable(goToLogin));

            /*
            new WebDriverWait(driver, TimeSpan.FromSeconds(15)).Until(d =>
            {
                if (LoginErrorDisplayed && LoginError.Contains("Invalid"))
                {
                    throw new InvalidOperationException(LoginError);
                }
                return ExpectedConditions.ElementToBeClickable(goToLogin)(d);
            });
            */

            return this;
        }

        public LoginPage ContinueToLogin()
        {
            goToLogin.Click();
            return new LoginPage(driver).Load();
        }

        public LoginPage ChangePassword(string loginId, string currentPasswd, string newPasswd)
        {
            EnterLoginId(loginId);
            EnterCurrentPassword(currentPasswd);
            EnterNewPassword(newPasswd);
            EnterConfirmPassword(newPasswd);
            ChangePassword();
            return ContinueToLogin();
        }
    }
}
