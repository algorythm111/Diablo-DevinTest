using EM.BusinessLogic.Companies.Enums;
using EM.DTO.Companies;
using EM.DTO.Users;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using EM.Tests.Core.Enums;

namespace EM.Tests.UI.Model.Diablo.Login
{
    public class SecuredPage : BasePage<SecuredPage>
    {
        public enum LoginType
        {
            MultiRoleMultiCompany = 0,
            MultiRoleSingleCompany,
            MultiRoleNoCompany,
            SingleRoleSingleCompany,
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "li.ng-scope div.navbar-company-name p")]
        private IWebElement navbarCompanyName;

#pragma warning restore 649
        #endregion

        private string username;
        private string password;
        private LoginRole? role;
        private string companyName;
        private LoginType loginType;

        private string accessToken;

        public SecuredPage(IWebDriver driver, string accessToken)
            : base(driver, TimeSpan.FromSeconds(60))
        {
            this.accessToken = accessToken;
        }

        public SecuredPage(IWebDriver driver, string username, string password, LoginRole role, string companyName, LoginType loginType = LoginType.MultiRoleMultiCompany)
            : base(driver, TimeSpan.FromSeconds(60))
        {
            ChangeCredentials(username, password, role, companyName, loginType);
        }

        public SecuredPage ChangeCredentials(string username, string password, LoginRole role, string companyName, LoginType loginType = LoginType.MultiRoleMultiCompany)
        {
            this.username = username;
            this.password = password;
            this.role = role;
            this.companyName = companyName;
            this.loginType = loginType;
            return this;
        }

        protected override bool EvaluateLoadedStatus()
        {
            // navbarCompanyName is not visible for users that have only one company assigned
            if (companyName != null && navbarCompanyName.IsDisplayed() && !NavbarCompanyName.Equals(companyName))
            {
                UnableToLoadMessage = "[SecuredPage] Invalid displayed company name";
                return false;
            }

            if (!new NavBar(driver).UserMenuDisplayed)
            {
                UnableToLoadMessage = "[SecuredPage] UserMenuDisplayed not displayed";
                return false;
            }

            //if (TemplateSessionStorage == "{}")
            //{
            //    UnableToLoadMessage = "[SecuredPage] ngStorage-templateSessionStorage == {}";
            //    return false;
            //}

            if (role != null && UserProfile.RoleId != (int)role)
            {
                UnableToLoadMessage = "[SecuredPage] Invalid RoleId";
                return false;
            }

            if (companyName != null && BasicCompany.CompanyName.Trim() != companyName)
            {
                UnableToLoadMessage = "[SecuredPage] BasicCompany.CompanyName != company";
                return false;
            }
            /*
            if (SUID == null || SUID.Length != 32)
            {
                UnableToLoadMessage = "[SecuredPage] Invalid SUID";
                return false;
            }
            */
            // Dismiss the "Scheduled Maintenance" modal message or the message bar at the bottom of the page.
            //driver.DismissPendoMessages();

            return true;
        }

        protected override void ExecuteLoad()
        {
            var loginPage = new LoginPage(driver);

            if (accessToken != null)
            {
                loginPage.Load();
                driver.Manage().Cookies.AddCookie(new Cookie("Access", "AccessToken=" + accessToken + "&Expires=11/11/2111 00:00:00", "/"));
                driver.Open("/em/Dashboard/Index");
                return;
            }

            loginPage.Load();
            loginPage.EnterUsername(username);
            loginPage.EnterPassword(password);

            switch (loginType)
            {
                case LoginType.MultiRoleMultiCompany:
                    loginPage.Login().SelectRole(role.Value).SelectCompany(companyName).ClickContinue();
                    break;
                case LoginType.MultiRoleSingleCompany:
                    loginPage.Login().SelectRoleExpectingDashboard(role.Value);
                    break;
                case LoginType.MultiRoleNoCompany:
                    loginPage.Login().SelectRole(role.Value).ClickContinue();
                    break;
                case LoginType.SingleRoleSingleCompany:
                    loginPage.LoginToDashboard();
                    break;
            }
        }

        protected override void HandleLoadError(WebDriverException ex)
        {
            log.Debug("SecuredPage.HandleLoadError(...)");
            base.HandleLoadError(ex);
            throw new InvalidOperationException("Login failure", ex);
        }

        /// <summary>
        /// Log in using the provided credentials, role, and company.
        /// If already logged in, the method will log out and then relogin.
        /// Note that this will affect all pages this page is a parent of (such as GrantsList or NewParticipantProfile).
        /// </summary>
        public void Login(string username, string password, LoginRole role, string company)
        {
            var navBar = new NavBar(driver);
            if (navBar.UserMenuDisplayed)
            {
                navBar.Logout();
            }

            this.username = username;
            this.password = password;
            this.role = role;
            this.companyName = company;
            Load();
        }

        public string NavbarCompanyName => navbarCompanyName.Value();
        public string AccessToken => driver.SessionStorage().GetItem("ngStorage-accessToken");
        public string SUID => DeserializeObject<string>(driver.SessionStorage().GetItem("ngStorage-suid"));
        public string TemplateSessionStorage => driver.SessionStorage().GetItem("ngStorage-templateSessionStorage");
        public string CompanyDateFormat => DeserializeObject<string>(driver.LocalStorage().GetItem("ngStorage-companyDateFormat"));
        public DateFormatEnum CompanyDateFormatAsEnum => CompanyDateFormat.GetValueFromDescription<DateFormatEnum>();
        public string UserProfileLocal => driver.LocalStorage().GetItem("ngStorage-userProfileLocal");

        //TODO Replace UserProfileDTO and BasicCompanyDTO with an appropriate type
        public UserProfileDTO UserProfile => DeserializeObject<UserProfileDTO>(UserProfileLocal);
        public BasicCompanyDTO BasicCompany => DeserializeObject<BasicCompanyDTO>(UserProfileLocal);

        private static T DeserializeObject<T>(string value)
        {
            return value == null ? default(T) : JsonConvert.DeserializeObject<T>(value);
        }
    }
}
