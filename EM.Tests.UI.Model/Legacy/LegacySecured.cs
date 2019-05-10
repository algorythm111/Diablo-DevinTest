using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Login;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using EM.Tests.Core.Enums;

namespace EM.Tests.UI.Model.Legacy
{
    public class LegacySecured : BaseLegacyPage<LegacySecured>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".headerlogout")]
        private IWebElement headerlogout;

#pragma warning restore 649
        #endregion

        private readonly string loginId;
        private readonly string password;
        private readonly int roleId;

        public LegacySecured(IWebDriver driver, string loginId, string password, int roleId)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.loginId = loginId;
            this.password = password;
            this.roleId = roleId;
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathMatch("^/sys/");
            ElementDisplayed(headerlogout);

            return true;
        }

        protected override void ExecuteLoad()
        {
            var LoginPage = new LoginPage(driver);
            var signInProfile = LoginPage.Load()
                .EnterUsername(loginId)
                .EnterPassword(password)
                .Login();

            signInProfile.SelectRole(roleId);

            if (roleId == (int)LoginRole.SystemAdministrator)
            {
                signInProfile.ContinueToLegacyCompanyList();
            }
        }
    }
}
