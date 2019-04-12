using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Portal
{
    public class PortalTransactions : BaseEmPage<PortalTransactions>
    {
        private static readonly string FRAGMENT = "/transactions";
        private readonly ILoadableComponent parentPage;

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "div.txt-page-title")]
        private IWebElement pageTitle;

        [FindsBy(How = How.CssSelector, Using = "[st-table='transExerListCtrl.displayedCollections.listingData'] > tbody > tr")]
        private IList<IWebElement> transactions;

        [FindsBy(How = How.CssSelector, Using = "a[tooltip='This Exercise is Pending Payment.  Click here for payment instructions!'")]
        private IList<IWebElement> payInfoButtons;

#pragma warning restore 649
        #endregion

        public PortalTransactions(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PortalHelper.PortalPath);
            this.FragmentEqual(FRAGMENT);

            if (pageTitle.Text != "Transactions")
            {
                UnableToLoadMessage = "[Portal TransactionPage] Title not loaded";
                return false;
            }
            if (PortalHelper.IsPortalSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[Portal TransactionPage] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.OpenPortal(FRAGMENT);
            }
        }

        public List<IWebElement> PayInfoButtons => payInfoButtons.Where(x => x.Displayed == true).ToList();


        public IReadOnlyList<Transaction> Transactions =>
            transactions.Select(e => new Transaction(driver, e)).ToList().AsReadOnly();

        public class Transaction : BaseComponent
        {
            #region Elements
#pragma warning disable 649
            [FindsBy(How = How.CssSelector, Using = "td:nth-child(1)")]
            private IWebElement transType;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(2)")]
            private IWebElement transDate;

            [FindsBy(How = How.CssSelector, Using = "[ui-sref=\"grant-details({grantid:ex.grantid,awardtype:'o'})\"]")]
            private IWebElement grantNumber;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(4)")]
            private IWebElement transSequence;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(6)")]
            private IWebElement clientTrans;

            // ---
            [FindsBy(How = How.XPath, Using = ".//*[contains(@ui-sref, 'exercise-payment({')]")]
            private IWebElement payInfo;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(8)")]
            private IWebElement transacted;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(9)")]
            private IWebElement soldSwapped;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(10)")]
            private IWebElement price;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(11)")]
            private IWebElement fmv;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(12)")]
            private IWebElement paymentType;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(13)")]
            private IWebElement status;

#pragma warning restore 649
            #endregion

            private readonly IWebDriver driver;

            public Transaction(IWebDriver driver, IWebElement container)
                : base(container)
            {
                this.driver = driver;
            }

            public string TransType => transType.Value();
            public string TransDate => transDate.Value();
            public string GrantNumber => grantNumber.Value();
            public string TransSequenceNum => transSequence.Value();
            public string ClientTransNum => clientTrans.Value();
            public ExerciseDetails PayInfo()
            {
                payInfo.Click();
                return new ExerciseDetails(driver).Load();
            }

            public string Transacted => transacted.Value();
            public string SoldSwapped => soldSwapped.Value();
            public string Price => price.Value();
            public string FMV => fmv.Value();
            public string PaymentType => paymentType.Value();
            public string Status => status.Value();

        }
    }
}
