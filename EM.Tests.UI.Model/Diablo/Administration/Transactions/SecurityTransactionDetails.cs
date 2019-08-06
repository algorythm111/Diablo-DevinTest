using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class SecurityTransactionDetails : BaseEmPage<SecurityTransactionDetails>
    {
        private readonly string PATH = "/em/Administration/Transactions/Index";
        private readonly string FRAGMENT_START = "/Transactions/SecurityTransactions/";
        private readonly string FRAGMENT_END = "/Details";

        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.CssSelector, Using = "[ui-sref='Transactions.SecurityTransactions']")]
        private IWebElement equityTransactions;

        [FindsBy(How = How.Id)]
        private IWebElement certificateNumber;

        [FindsBy(How = How.Id)]
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.securityTransaction.security.id']")]
        private IWebElement securityIssued;

        [FindsBy(How = How.Id)]
        private IWebElement sharePrice;

        [FindsBy(How = How.Id)]
        private IWebElement sharesIssued;

        [FindsBy(How = How.Id)]
        private IWebElement status;

        [FindsBy(How = How.Id)]
        private IWebElement sharesFromTreasury;

        [FindsBy(How = How.Id)]
        private IWebElement bustedTradeDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm'] date-picker-input #issueType[ng-model='vm.dateModel']")]
        private IWebElement issueDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm'] #issueType[ng-model='ctrl.securityTransaction.issueType']")]
        private IWebElement issueType;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm'] #treasuryStockCostBasis[ng-value='ctrl.securityTransaction.treasuryStockCostBasis']")]
        private IWebElement treasuryStockCostBasis;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm'] #comment[ng-model='ctrl.securityTransaction.comment']")]
        private IWebElement comment;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm'] #registeredOwner[ng-value='ctrl.securityTransaction.registeredOwner.displayName']")]
        private IWebElement registeredOwner;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm'] #taxIdOrSsn[ng-value='ctrl.securityTransaction.registeredOwner.taxId']")]
        private IWebElement taxIdOrSsn;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm'] #address1[ng-value='ctrl.securityTransaction.registeredOwner.residentialAddress.addressLine1']")]
        private IWebElement address1;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm'] #address2[ng-value='ctrl.securityTransaction.registeredOwner.addressLine2']")]
        private IWebElement address2;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm'] #address3[ng-value='ctrl.securityTransaction.registeredOwner.addressLine3']")]
        private IWebElement address3;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm'] #city[ng-value='ctrl.securityTransaction.registeredOwner.city']")]
        private IWebElement city;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm'] #state[ng-value='ctrl.securityTransaction.registeredOwner.state']")]
        private IWebElement state;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm'] #zipCode[ng-value='ctrl.securityTransaction.registeredOwner.postalCode']")]
        private IWebElement zipCode;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm'] #country[ng-value='ctrl.securityTransaction.registeredOwner.country']")]
        private IWebElement country;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm'] #phone[ng-value='ctrl.securityTransaction.registeredOwner.phone']")]
        private IWebElement phone;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm'] #ownerCategory[ng-value='ctrl.securityTransaction.registeredOwner.equityHolderInfo.securityHolderCategory']")]
        private IWebElement ownerCategory;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm'] #ownerGroup[ng-value='ctrl.securityTransaction.registeredOwner.equityHolderInfo.securityHolderGroup']")]
        private IWebElement ownerGroup;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='detailsForm']")]
        private IWebElement formdetailsForm;

#pragma warning restore 649, 169
        #endregion

        private readonly ILoadableComponent parentPage;
        private readonly string id;
        private readonly string fragment;

        public SecurityTransactionDetailsActions Actions { get; }

        public SecurityTransactionDetails(IWebDriver driver)
                : this(driver, null, null) { }

        public SecurityTransactionDetails(IWebDriver driver, ILoadableComponent parentPage, string id)
                : base(driver)
        {
            this.parentPage = parentPage;
            this.id = id;

            if (id != null) fragment = FRAGMENT_START + id + FRAGMENT_END;

            Actions = new SecurityTransactionDetailsActions(driver);
        }

        public SecurityTransactionDetails(IWebDriver driver, int id, ILoadableComponent parentPage)
            : this(driver, parentPage, id.ToString()) { }

        protected override bool EvaluateLoadedStatus()
        {
            if (!driver.CurrentPathEqualsTo(PATH))
            {
                UnableToLoadMessage = "[SecurityTransactionDetails] Invalid path";
                return false;
            }

            if (!driver.CurrentFragmentContains(FRAGMENT_START) || !driver.CurrentFragmentContains(FRAGMENT_END))
            {
                UnableToLoadMessage = "[SecurityTransactionDetails] Invalid fragment";
                return false;
            }

            if (id != null && !IdAsString.Equals(id))
            {
                UnableToLoadMessage = "[SecurityTransactionDetails] Invalid UrlId";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[SecurityTransactionDetails] Spinner is displayed";
                return false;
            }

            if (!certificateNumber.IsDisplayed())
            {
                UnableToLoadMessage = "[SecurityTransactionDetails] certificateNumber is not displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && fragment != null)
            {
                parentPage.Load();
                driver.Open(PATH, fragment);
            }
        }

        public string CertificateNumber => certificateNumber.Value();
        public string SecurityIssued => securityIssued.Value();

        public decimal SharePrice => decimal.Parse(sharePrice.Value());

        public decimal SharesIssued => decimal.Parse(sharesIssued.Value());

        public IssueStatus Status => status.Value().GetValueFromDescription<IssueStatus>();

        public DateTime? CancellationDate => string.IsNullOrEmpty(bustedTradeDate.Value()) ? (DateTime?)null : DiabloHelper.ParseDate(bustedTradeDate.Value());

        public string SharesFromTreasury => sharesFromTreasury.Value();
        public decimal SharesFromTreasuryAsDecimal => decimal.Parse(SharesFromTreasury);

        public DateTime IssueDate => GetDate(issueDate);
        public SecurityTransactionDetails EnterIssueDate(DateTime value) => EnterDate(issueDate, value);

        public IssueType IssueType => issueType.Value().GetValueFromDescription<IssueType>();

        public string RegisteredOwner => registeredOwner.Value();

        public EquityTransactionsList ToTransactions()
        {
            equityTransactions.Click();
            return new EquityTransactionsList(driver).Load();
        }

        public SecurityTransactionDetails EnterCertificateNumber(string value)
        {
            certificateNumber.Set(value);
            return this;
        }

        public SecurityTransactionDetails EnterSharePrice(string value)
        {
            sharePrice.Set(value);
            return this;
        }

        public SecurityTransactionDetails EnterSharePrice(decimal value)
        {
            return EnterSharePrice(value.ToString());
        }
    }
}
