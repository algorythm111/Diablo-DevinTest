using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Legacy;
using EM.Tests.UI.Model.OldPortal;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Portal;

namespace EM.Tests.UI.Model.Diablo.Login
{
    public class SignInProfile : BaseEmPage<SignInProfile>
    {
        private const string PATH = "/em/Account/SignInProfile";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement roles;

        [FindsBy(How = How.Id)]
        private IWebElement companies;

        [FindsBy(How = How.Id)]
        private IWebElement proxyCompanies;

        [FindsBy(How = How.Id)]
        private IWebElement proxyEquityholders;

        [FindsBy(How = How.CssSelector, Using = "ul.dropdown-menu")]
        private IWebElement dropdownMenu;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.login()']")]
        private IWebElement continueButton;

        [FindsBy(How = How.CssSelector, Using = "div.login-error")]
        private IWebElement loginError;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public bool LoginErrorDisplayed => loginError.IsDisplayed();
        public string LoginError => loginError.Value();

        public string SelectedRole => new SelectElement(roles).SelectedOption.Value();
        public LoginRole SelectedRoleAsEnum => SelectedRole.GetValueFromDescription<LoginRole>();
        public string SelectedCompany => new SelectElement(companies).SelectedOption.Value();
        public string SelectedProxyCompany => new SelectElement(proxyCompanies).SelectedOption.Value();
        public int SelectedCompanyId => new SelectElement(companies).SelectedOption.GetAttribute("value").ToInt();
        public int SelectedProxyCompanyId => new SelectElement(proxyCompanies).SelectedOption.GetAttribute("value").ToInt();


        public SignInProfile(IWebDriver driver) : this(driver, null) { }

        public SignInProfile(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (loginError.IsDisplayed())
            {
                var errorText = loginError.GetNodeText().Trim();
                if (errorText != "")
                {
                    UnableToLoadMessage = $"[SignInProfile] Login error: {errorText}";
                    return false;
                }
            }

            this.PathEqual(PATH);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[SignInProfile] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
            }
        }

        public IList<string> Roles
        {
            get
            {
                return roles.InvokeOnceReady(e => e.Values(), 21).Except(new[] { "select role" }).ToList().AsReadOnly();
            }
        }

        public IList<string> Companies
        {
            get
            {
                return companies.InvokeOnceReady(e => e.Values(), 28).Except(new[] { "select company" }).ToList().AsReadOnly();
            }
        }

        private void _selectRole(string value)
        {
            log.Debug($"SelectRole(label: {value})");
            roles.SelectOptionOnceReady(value, 19);
            DiabloHelper.WaitForUniversalSpinner(driver);
            driver.WaitForPendingRequestsAndDigestCycle();
        }

        private void _selectRole(int roleId)
        {
            log.Debug($"SelectRole(roleId: {roleId})");
            roles.InvokeOnceReady(e => new SelectElement(e).SelectByValue($"{roleId}"), 30);
            DiabloHelper.WaitForUniversalSpinner(driver);
            driver.WaitForPendingRequestsAndDigestCycle();
        }

        public SignInProfile SelectRole(string value)
        {
            _selectRole(value);
            return new SignInProfile(driver).Load();
        }

        public SignInProfile SelectRole(int value)
        {
            _selectRole(value);
            return new SignInProfile(driver).Load();
        }

        public SignInProfile SelectRole(LoginRole value)
        {
            return SelectRole(value.GetDescription());
        }


        public DashboardPage SelectRoleExpectingDashboard(string role)
        {
            _selectRole(role);
            return new DashboardPage(driver).Load();
        }

        public DashboardPage SelectRoleExpectingDashboard(LoginRole role)
        {
            return SelectRoleExpectingDashboard(role.GetDescription());
        }

        /// <summary>
        /// Select company by Company Name
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public SignInProfile SelectCompany(string value)
        {
            log.Debug($"SelectCompany({value})");
            companies.SelectOptionOnceReady(value, 29);
            //new WebDriverWait(driver, TimeSpan.FromSeconds(15)).Until(d => continueButton.IsDisplayed() || LoginErrorDisplayed);
            return this;
        }

        /// <summary>
        /// Select company by Company ID
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        public SignInProfile SelectCompany(int companyId)
        {
            var value = companyId.ToString();
            log.Debug($"SelectCompany({value})");
            companies.InvokeOnceReady(e => new SelectElement(e).SelectByValue(value), 29);
            return this;
        }

        public SignInProfile SelectProxyCompany(string value)
        {
            log.Debug($"SelectProxyCompany({value})");
            proxyCompanies.SelectOptionOnceReady(value, 28);
            driver.WaitForDiabloSpinner();
            return this;
        }

        public SignInProfile SelectProxyCompany(int companyId)
        {
            var value = proxyCompanies.ToString();
            log.Debug($"SelectProxyCompany({value})");
            proxyCompanies.InvokeOnceReady(e => new SelectElement(e).SelectByValue(value), 29);
            return this;
        }

        public SignInProfile EnterProxyEquityholders(string value, string eqCode = null)
        {
            proxyEquityholders.Set(value);

            new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d =>
                dropdownMenu.IsDisplayed() && dropdownMenu.FindElements(By.PartialLinkText(eqCode ?? value)).Any());
            proxyEquityholders.SendKeys(Keys.Enter);
            return this;
        }

        public void ClickContinue()
        {
            log.Debug("ClickContinue()");
            continueButton.ClickOnceReady(30);
        }

        public DashboardPage ContinueToDashboard()
        {
            ClickContinue();
            return new DashboardPage(driver).Load();
        }

        public LegacyHome ContinueToLegacy()
        {
            ClickContinue();
            return new LegacyHome(driver).Load();
        }

        public LegacyCompanyList ContinueToLegacyCompanyList()
        {
            ClickContinue();
            return new LegacyCompanyList(driver).Load();
        }

        public PortalNextDashboard ContinueToPortal()
        {
            ClickContinue();
            return new PortalNextDashboard(driver).Load();
        }
    }
}
