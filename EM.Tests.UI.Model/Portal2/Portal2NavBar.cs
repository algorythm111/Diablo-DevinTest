using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Login;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Portal2
{
    public class Portal2NavBar : BaseComponent
    {
        private static readonly Regex userIdRegex = new Regex(@"(?<=\(ID:)(.+)(?=\))", RegexOptions.Compiled | RegexOptions.Singleline);

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "#header-menu a")]
        private IWebElement userName;

        [FindsBy(How = How.CssSelector, Using = "#header-menu li ul li:nth-child(1)")]
        private IWebElement userNameAndEquityHolderCode;

        [FindsBy(How = How.CssSelector, Using = "#header-menu li ul li:nth-child(3) span")]
        [FindsBy(How = How.CssSelector, Using = "#header-menu li ul li:nth-child(3) a")]
        private IWebElement company;


        // CRS role only
        [FindsBy(How = How.XPath, Using = "//*[@id='header-menu']//a[contains(@href, 'loginrole.aspx') or contains(@href, '/roleSelection')]")]
        private IWebElement changeRole;

        [FindsBy(How = How.XPath, Using = "//*[@id='header-menu']//a[contains(@href, 'loginproxyequityholder.aspx') or contains(@href, '/proxyEquityholderSelection')]")]
        private IWebElement changeParticipant;

        [FindsBy(How = How.XPath, Using = "//*[@id='header-menu']//a[not(@href)]")]
        private IWebElement logout;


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

#pragma warning restore 649
        #endregion

        private readonly IWebDriver driver;

        public Portal2NavBar(IWebDriver driver)
            : base(driver)
        {
            this.driver = driver;
        }

        public string UserName => userName.Value();
        public string UserNameAndEquityHolderCode => userNameAndEquityHolderCode.Value();
        public string EquityHolderCode => userIdRegex.Match(UserNameAndEquityHolderCode).Value;
        public string CompanyName => company.Value();

        public bool ContactDisplayed => company.TagName == "a";
        public bool ChangeRoleDisplayed => changeRole.IsDisplayed();
        public bool ChangeParticipantDisplayed => changeParticipant.IsDisplayed();
        public bool DashboardDisplayed => hdrDashboard.IsDisplayed();
        public bool PortfolioDisplayed => hdrGrants.IsDisplayed();
        public bool TransactionsDisplayed => hdrTransactions.IsDisplayed();
        public bool SharesDisplayed => hdrShares.IsDisplayed();
        public bool EsppDisplayed => hdrEspp.IsDisplayed();
        public bool DocumentsDisplayed => hdrDocuments.IsDisplayed();

        public bool DashboardActive => IsActive(hdrDashboard);
        public bool PortfolioActive => IsActive(hdrGrants);
        public bool TransactionsActive => IsActive(hdrTransactions);
        public bool SharesActive => IsActive(hdrShares);
        public bool EsppActive => IsActive(hdrEspp);
        public bool DocumentsActive => IsActive(hdrDocuments);

        public Portal2Account Account()
        {
            userName.Click();
            return new Portal2Account(driver).Load();
        }

        public Portal2Contact Company()
        {
            company.Click();
            return new Portal2Contact(driver).Load();
        }

        public SignInProfile ChangeRole()
        {
            changeRole.Click();
            return new SignInProfile(driver).Load();
        }

        public SignInProfile ChangeParticipant()
        {
            changeParticipant.Click();
            return new SignInProfile(driver).Load();
        }

        public Portal2Dashboard Dashboard()
        {
            hdrDashboard.Click();
            return new Portal2Dashboard(driver).Load();
        }

        public Portal2Portfolio Portfolio()
        {
            hdrGrants.Click();
            return new Portal2Portfolio(driver).Load();
        }

        public Portal2Transactions Transactions()
        {
            hdrTransactions.Click();
            return new Portal2Transactions(driver).Load();
        }

        public Portal2Shares Shares()
        {
            hdrShares.Click();
            return new Portal2Shares(driver).Load();
        }

        public Portal2Espp Espp()
        {
            hdrEspp.Click();
            return new Portal2Espp(driver).Load();
        }

        public Portal2Documents Documents()
        {
            hdrDocuments.Click();
            return new Portal2Documents(driver, null).Load();
        }

        public LoginPage Logout()
        {
            logout.Click();
            return new LoginPage(driver).Load();
        }

        private static bool IsActive(IWebElement element)
        {
            return element.GetAttribute("class").Contains("active");
        }
    }
}
