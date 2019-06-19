using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Legacy;
using EM.Tests.UI.Model.OldPortal;
using EM.Tests.UI.Model.Portal;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Drawing;
using System.Threading;

namespace EM.Tests.UI.Model.Diablo.Login
{
    public class LoginPage : BaseEmPage<LoginPage>
    {
        private const string PATH = "/em/Account/Login";

        #region Elements
#pragma warning disable 649
        [FindsBy(How = How.Id)]
        private IWebElement loginUserName;

        [FindsBy(How = How.Id)]
        private IWebElement loginPassword;

        [FindsBy(How = How.Id)]
        private IWebElement loginSubmitAction;

        [FindsBy(How = How.Id)]
        private IWebElement loginForgotPasswordAction;

        [FindsBy(How = How.ClassName, Using = "login-error")]
        private IWebElement loginError;
        /*
        [FindsBy(How = How.XPath, Using = "//h1[text()='Server Error']")]
        private IWebElement serverError;

        [FindsBy(How = How.XPath, Using = "//h2[text()='Unexpected Error']")]
        private IWebElement unexpectedError;
        */
        [FindsBy(How = How.ClassName, Using = "login-page")]
        private IWebElement loginPage;

        [FindsBy(How = How.ClassName, Using = "login-center")]
        private IWebElement loginCenter;

        [FindsBy(How = How.ClassName, Using = "login-form-logo")]
        private IWebElement loginFormLogo;

        [FindsBy(How = How.CssSelector, Using = "form + .text-center .login-content-text")]
        private IWebElement versionLabel;

#pragma warning restore 649
        #endregion

        private readonly bool forceLoad;
        private readonly string path;

        /// <summary>
        /// Navigate to LoginPage
        /// </summary>
        /// <param name="driver"></param>
        public LoginPage(IWebDriver driver)
            : this(driver, true, null)
        {
        }

        public LoginPage(IWebDriver driver, bool forceLoad = true, string path = null)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.forceLoad = forceLoad;
            this.path = path ?? PATH;
        }

        protected override void ExecuteLoad()
        {
            if (forceLoad)
            {
                driver.Open(path);
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(loginUserName);
            this.ElementDisplayed(loginPassword);
            this.ElementDisplayed(loginSubmitAction);
            this.ElementDisplayed(loginForgotPasswordAction);

            driver.LocalStorage().SetItem("ngStorage-qaSettings", "{\"disablePendo\":true}");

            return true;
        }

        public string LoginFormLogo => loginFormLogo.GetAttribute("src");
        public bool LoginErrorDisplayed => loginError.IsDisplayed();
        public string LoginError => loginError.Value();
        public string BackgroundImage => loginPage.GetCssValue("background-image");
        public Size LoginPageSize => loginPage.Size;
        public string LoginBoxBorder => loginCenter.GetCssValue("border");
        public IWebElement LoginCenterElement => loginCenter;
        public string VersionLabelText => versionLabel.Value();

        public LoginPage EnterUsername(string value)
        {
            log.Debug($"EnterUsername({value})");
            loginUserName.Set(value);
            return this;
        }

        public LoginPage EnterPassword(string value)
        {
            log.Debug($"EnterPassword({value})");
            loginPassword.Set(value);
            return this;
        }

        public void ClickLogin()
        {
            log.Debug("ClickLogin()");
            loginSubmitAction.ClickOnceReady();
        }

        public SignInProfile Login()
        {
            ClickLogin();
            return new SignInProfile(driver).Load();
        }

        public DashboardPage LoginToDashboard()
        {
            ClickLogin();
            return new DashboardPage(driver).Load();
        }

        public SignInProfile Login(string username, string password)
        {
            EnterUsername(username);
            EnterPassword(password);
            return Login();
        }

        public LegacyHome LoginExpectingLegacy()
        {
            ClickLogin();
            return new LegacyHome(driver).Load();
        }

        public ChangePasswordBox LoginExpectingChangePassword()
        {
            ClickLogin();
            return new ChangePasswordBox(driver).Load();
        }

        public ChangePasswordBox LoginExpectingChangePassword(string loginId, string password)
        {
            EnterUsername(loginId);
            EnterPassword(password);
            return LoginExpectingChangePassword();
        }

        public PortalDashboard LoginToPortal()
        {
            ClickLogin();
            return new PortalNextDashboard(driver, null).Load().OldPortal();
        }

        public PortalDashboard LoginToPortal(string username, string password)
        {
            EnterUsername(username);
            EnterPassword(password);
            return LoginToPortal();
        }

        public LoginPage LoginExpectingError()
        {
            ClickLogin();
            return this;
        }

        /// <summary>
        /// Click on 'Forgot password' link
        /// </summary>
        private void ClickForgotPassword()
        {
            loginForgotPasswordAction.Click();
        }

        public LoginPage ForgotPassword()
        {
            ClickForgotPassword();
            return new LoginPage(driver, false).Load();
        }
    }
}