using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.Model.Portal;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Portal2
{
    public class Portal2Secured : Portal2BasePage<Portal2Secured>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "#header-menu > li > ul > li:nth-child(1)")]
        private IWebElement accountNameAndCode;

        [FindsBy(How = How.CssSelector, Using = "li.header-item a[routerlink='/account']")]
        private IWebElement accountRef;

        [FindsBy(How = How.CssSelector, Using = "li:nth-child(3).header-item")]
        private IWebElement companyName;

#pragma warning restore 649
        #endregion

        private readonly string loginId;
        private readonly string password;
        private readonly string equityHolderCode;

        private string suid;
        private Cookie[] cookies;

        /// <summary>
        /// Login via UI
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="loginId"></param>
        /// <param name="password"></param>
        /// <param name="equityHolderCode"></param>
        public Portal2Secured(IWebDriver driver, string loginId, string password, string equityHolderCode)
            : this(driver, loginId, password, equityHolderCode, null, null)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Login via API
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="equityHolderCode"></param>
        /// <param name="suid"></param>
        /// <param name="cookies"></param>
        public Portal2Secured(IWebDriver driver, string equityHolderCode, string suid, Cookie[] cookies)
            : this(driver, null, null, equityHolderCode, suid, cookies)
        {
        }

        private Portal2Secured(IWebDriver driver, string loginId, string password, string equityHolderCode, string suid, Cookie[] cookies)
            : base(driver)
        {
            this.loginId = loginId;
            this.password = password;
            this.equityHolderCode = equityHolderCode;

            this.suid = suid;
            this.cookies = cookies;
        }

        protected override bool EvaluateLoadedStatus()
        {
            ElementDisplayed(companyName);
            ElementDisplayed(accountRef);

            var eqCode = EquityHolderCode;
            if (!eqCode.Equals(equityHolderCode, StringComparison.OrdinalIgnoreCase))
            {
                SetUnableToLoadMessageAndThrow("Invalid equityHolderCode. Expected: " + equityHolderCode + ", but was: " + eqCode);
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (suid != null && cookies != null)
            {
                new LoginPage(driver).Load();
                cookies.ToList().ForEach(c => driver.Manage().Cookies.AddCookie(c));
                driver.SessionStorage().SetItem("suid", suid);
                Open("");
            }
        }

        public string Name => accountRef.Value();
        public string AccountNameAndCode => accountNameAndCode.Value();
        public string EquityHolderCode => new Regex($"(?<=\\(ID:)(.+)(?=\\))").Match(AccountNameAndCode).Value;
    }
}
