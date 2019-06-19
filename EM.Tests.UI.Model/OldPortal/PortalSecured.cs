using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Login;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.OldPortal
{
    public class PortalSecured : BaseEmPage<PortalSecured>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".header-item.ng-binding:nth-child(1)")]
        private IWebElement accountNameAndCode;

        [FindsBy(How = How.CssSelector, Using = "a[ui-sref='account']")]
        private IWebElement accountRef;

        [FindsBy(How = How.CssSelector, Using = ".ng-binding[ng-if='crtHeaderCtrl.company.companyname != null']")]
        private IWebElement companyName;

#pragma warning restore 649
        #endregion

        private readonly string loginId;
        private readonly string password;
        private readonly string equityHolderCode;

        private readonly string suid;
        private readonly Cookie[] cookies;

        public PortalSecured(IWebDriver driver, string loginId, string password, string equityHolderCode)
            : base(driver)
        {
            this.loginId = loginId;
            this.password = password;
            this.equityHolderCode = equityHolderCode;
        }

        public PortalSecured(IWebDriver driver, string equityHolderCode, string suid, Cookie[] cookies)
            : base(driver)
        {
            this.equityHolderCode = equityHolderCode;
            this.suid = suid;
            this.cookies = cookies;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(companyName);
            this.ElementDisplayed(accountRef);

            var eqCode = EquityHolderCode;
            if (!eqCode.Equals(equityHolderCode, StringComparison.OrdinalIgnoreCase))
            {
                base.UnableToLoadMessage = "[PortalSecured] Invalid equityHolderCode. Expected: " + equityHolderCode + " , but was: " + eqCode;
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (suid != null && cookies != null)
            {
                new LoginPage(driver).Load();
                cookies.ToList().ForEach(c => driver.Manage().Cookies.AddCookie(c));
                driver.Open("/sys/ParticipantPortal/Default.html", null, $"suid={suid}");
                return;
            }

            new LoginPage(driver)
                .Load()
                .EnterUsername(loginId)
                .EnterPassword(password)
                .LoginToPortal();
        }

        public string AccountNameAndCode => accountNameAndCode.Value();

        public string EquityHolderCode => new Regex($"(?<=\\(ID:)(.+)(?=\\))").Match(AccountNameAndCode).Value;
    }
}
