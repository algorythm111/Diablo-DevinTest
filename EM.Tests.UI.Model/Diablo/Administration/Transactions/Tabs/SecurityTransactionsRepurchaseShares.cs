using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class SecurityTransactionsRepurchaseShares : BaseEmPage<SecurityTransactionsRepurchaseShares>
    {
        private const string PATH = "/em/Administration/Transactions/Index";
        private const string FRAGMENT = "/Transactions/SecurityTransactions/RepurchaseShares";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement repurchaseDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-value='transaction.registeredOwner.displayName']")]
        private IWebElement displayName;

        [FindsBy(How = How.CssSelector, Using = "[ng-value='transaction.registeredOwner.equityHolderCode']")]
        private IWebElement equityHolderCode;

        [FindsBy(How = How.CssSelector, Using = "[ng-value='transaction.certificateNumber']")]
        private IWebElement certificateNumber;

        [FindsBy(How = How.CssSelector, Using = "[ng-value='transaction.sharesIssued']")]
        private IWebElement sharesIssued;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='transaction.sharesToRepurchase']")]
        private IWebElement sharesToRepurchase;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='transaction.repurchasePrice']")]
        private IWebElement repurchasePrice;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public SecurityTransactionsRepurchaseShares(IWebDriver driver)
            : this(driver, null) { }

        public SecurityTransactionsRepurchaseShares(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(repurchaseDate);
            EnsureSpinnerInactive();
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        public string PurchaseDate => repurchaseDate.Value();
        public string Name => displayName.Value();
        public string ParticipantId => equityHolderCode.Value();
        public string CertificateNumber => certificateNumber.Value();
        public string ExistingShares => sharesIssued.Value();
        public string SharesToRepurchase => sharesToRepurchase.Value();
        public string RepurchasePrice => repurchasePrice.Value();

        public SecurityTransactionsRepurchaseShares EnterPurchaseDate(string value)
        {
            repurchaseDate.Set(value);
            return this;
        }

        public SecurityTransactionsRepurchaseShares EnterPurchaseDate(DateTime value)
        {
            return EnterPurchaseDate(DiabloHelper.Date(value));
        }

        public SecurityTransactionsRepurchaseShares EnterSharesToRepurchase(string value)
        {
            sharesToRepurchase.Set(value);
            return this;
        }

        public SecurityTransactionsRepurchaseShares EnterSharesToRepurchase(decimal value)
        {
            return EnterSharesToRepurchase(value.ToString());
        }

        public SecurityTransactionsRepurchaseShares EnterRepurchasePrice(string value)
        {
            repurchasePrice.Set(value);
            return this;
        }

        public SecurityTransactionsRepurchaseShares EnterRepurchasePrice(decimal value)
        {
            return EnterRepurchasePrice(value.ToString());
        }
    }
}
