using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.Model.OldPortal.Documents;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.OldPortal
{
    public class PortalNavBar : BaseComponent
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id, Using = "header-menu")]
        private IWebElement headerMenu;

        [FindsBy(How = How.CssSelector, Using = "a[ui-sref='account']")]
        private IWebElement accountRef;

        [FindsBy(How = How.Id, Using = "hdr-dashboard")]
        private IWebElement hdrDashboard;

        [FindsBy(How = How.Id, Using = "hdr-grants")]
        private IWebElement hdrGrants;

        [FindsBy(How = How.Id, Using = "hdr-transactions")]
        private IWebElement hdrTransactions;

        [FindsBy(How = How.Id, Using = "hdr-shares")]
        private IWebElement hdrShares;

        [FindsBy(How = How.Id, Using = "hdr-espp")]
        private IWebElement hdrEspp;

        [FindsBy(How = How.Id, Using = "hdr-documents")]
        private IWebElement hdrDocuments;

        [FindsBy(How = How.CssSelector, Using = "a[ng-click='crtHeaderCtrl.logout()']")]
        IWebElement logout;

        [FindsBy(How = How.CssSelector, Using = "a[ng-click='crtHeaderCtrl.redirectNg7()']")]
        IWebElement newPortal;

#pragma warning restore 649
        #endregion

        private readonly IWebDriver driver;

        public PortalNavBar(IWebDriver driver)
            : base(driver)
        {
            this.driver = driver;
        }

        public string HeaderMenuText => headerMenu.Value();

        public string AccountText => accountRef.Value();

        public Account Account()
        {
            accountRef.Click();
            return new Account(driver, null).Load();
        }

        public void Dashboard()
        {
            hdrDashboard.Click();
            throw new NotImplementedException();
        }

        public PortfolioPage Portfolio()
        {
            hdrGrants.Click();
            return new PortfolioPage(driver, null).Load();
        }

        public PortalTransactions Transactions()
        {
            hdrTransactions.Click();
            return new PortalTransactions(driver, null).Load();
        }

        public SharesIssued Shares()
        {
            hdrShares.Click();
            return new SharesIssued(driver, null).Load();
        }

        public EsppPage Espp()
        {
            hdrEspp.Click();
            return new EsppPage(driver, null).Load();
        }

        public DocumentsPage Documents()
        {
            hdrDocuments.Click();
            return new DocumentsPage(driver, null).Load();
        }

        public bool DashboardDisplayed => hdrDashboard.IsDisplayed();
        public bool PortfolioDisplayed => hdrGrants.IsDisplayed();
        public bool TransactionsDisplayed => hdrTransactions.IsDisplayed();
        public bool SharesDisplayed => hdrShares.IsDisplayed();
        public bool EsppDisplayed => hdrEspp.IsDisplayed();
        public bool DocumentsDisplayed => hdrDocuments.IsDisplayed();

        public void ClickLogout()
        {
            logout.Click();
        }

        public LoginPage Logout()
        {
            ClickLogout();
            return new LoginPage(driver).Load();
        }
    }
}
