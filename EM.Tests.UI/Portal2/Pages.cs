using EM.BusinessLogic.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Portal2;
using EM.Tests.UI.TestBase;
using OpenQA.Selenium;
using System;
using EM.Tests.Core;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.Portal2
{
    public class Pages
    {
        public Portal2Secured Secured => lazySecured.Value;
        public Portal2Dashboard Dashboard => lazyDashboard.Value;
        public Portal2Portfolio Portfolio => lazyPortfolio.Value;
        public Portal2Transactions Transactions => lazyTransactions.Value;
        public Portal2Shares Shares => lazyShares.Value;
        public Portal2Espp Espp => lazyEspp.Value;
        public Portal2Documents Documents => lazyDocumnets.Value;
        public Portal2Account Account => lazyAccount.Value;
        public Portal2Contact Contact => lazyContact.Value;

        private Lazy<Portal2Secured> lazySecured;
        private Lazy<Portal2Dashboard> lazyDashboard;
        private Lazy<Portal2Portfolio> lazyPortfolio;
        private Lazy<Portal2Transactions> lazyTransactions;
        private Lazy<Portal2Shares> lazyShares;
        private Lazy<Portal2Espp> lazyEspp;
        private Lazy<Portal2Documents> lazyDocumnets;
        private Lazy<Portal2Account> lazyAccount;
        private Lazy<Portal2Contact> lazyContact;

        private readonly IWebDriver driver;
        private readonly string loginId;
        private readonly string password;
        private readonly string equityHolderCode;
        private readonly int roleId;
        private readonly decimal companyId;
        private readonly decimal proxyCompanyId;
        private readonly decimal proxyEquityHolderId;

        public Pages(IWebDriver driver, string loginId, string password, string equityHolderCode)
            : this(driver, loginId, password, equityHolderCode, -1, -1, -1, -1)
        {

        }

        public Pages(IWebDriver driver, string loginId, string password, string equityHolderCode, int roleId, decimal companyId, decimal proxyCompanyId, decimal proxyEquityHolderId)
        {
            this.driver = driver;
            this.loginId = loginId;
            this.password = password;
            this.equityHolderCode = equityHolderCode;

            this.roleId = roleId;
            this.companyId = companyId;
            this.proxyCompanyId = proxyCompanyId;
            this.proxyEquityHolderId = proxyEquityHolderId;

            lazySecured = new Lazy<Portal2Secured>(GetSecuredPage);

            lazyDashboard = new Lazy<Portal2Dashboard>(() => new Portal2Dashboard(driver, Secured));
            lazyPortfolio = new Lazy<Portal2Portfolio>(() => new Portal2Portfolio(driver, Secured));
            lazyTransactions = new Lazy<Portal2Transactions>(() => new Portal2Transactions(driver, Secured));
            lazyShares = new Lazy<Portal2Shares>(() => new Portal2Shares(driver, Secured));
            lazyEspp = new Lazy<Portal2Espp>(() => new Portal2Espp(driver, Secured));
            lazyDocumnets = new Lazy<Portal2Documents>(() => new Portal2Documents(driver, Secured));
            lazyAccount = new Lazy<Portal2Account>(() => new Portal2Account(driver, Secured));
            lazyContact = new Lazy<Portal2Contact>(() => new Portal2Contact(driver, Secured));
        }

        private Portal2Secured GetSecuredPage()
        {
            WebApiClient apiClient;

            if (roleId < 0 || companyId < 0 || proxyCompanyId < 0 || proxyEquityHolderId < 0)
            {
                apiClient = WebApiClient.LoginToPortal(loginId, password);
            }
            else
            {
                apiClient = WebApiClient.LoginToPortal(loginId, password, (int)RoleEnum.CSR_Read_Only, companyId, proxyCompanyId, proxyEquityHolderId);
            }

            return new Portal2Secured(driver, equityHolderCode, apiClient.SUID, apiClient.Cookies.ToWebDriverCookies());
        }
    }
}
