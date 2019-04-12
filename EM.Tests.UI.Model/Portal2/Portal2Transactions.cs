using EM.BusinessLogic.Awards.Enums;
using EM.Entities.Helpers;
using EM.Tests.UI.Model.Components;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Portal2
{
    public class Portal2Transactions : Portal2BasePage<Portal2Transactions>
    {
        private static readonly string FRAGMENT = "/transactions";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "app-transactions")]
        private IWebElement apptransactions;

        [FindsBy(How = How.CssSelector, Using = "ngb-tabset")]
        private IWebElement tabset;

                [FindsBy(How = How.XPath, Using = "//app-order-list//table[.//th[@tablesortheader='ordsequenceno']]")]
        private IWebElement ordersTable;

        [FindsBy(How = How.XPath, Using = "//app-exercise-list//table[.//th[@tablesortheader='transactiontypecode']]")]
        private IWebElement transactionsTable;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public Portal2Transactions(IWebDriver driver) : this(driver, null) { }

        public Portal2Transactions(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            ElementDisplayed(apptransactions);

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                Open(FRAGMENT);
            }
        }

        public Tabset Tabset => new Tabset(tabset, driver);
        public Table<Order> Orders => new Table<Order>(ordersTable, driver);
        public Table<Transaction> Transactions => new Table<Transaction>(transactionsTable, driver);

        public class Order : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(1) > div > a")]
            private IWebElement ordsequenceno;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(2)")]
            private IWebElement orderdate;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(3)")]
            private IWebElement transactiontype;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(4) > a")]
            private IWebElement exercisesequenceno;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(5)")]
            private IWebElement grantnumber;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(6)")]
            private IWebElement granttype;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(7)")]
            private IWebElement grantdate;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(8)")]
            private IWebElement statusdesc;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(9)")]
            private IWebElement requestedsharequantity;

#pragma warning restore 649
            #endregion


            public Order(IWebElement container, IWebDriver driver)
                : base(container) { }

            public string OrderNoAsString => ordsequenceno.Value();
            public string OrderDateAsString => orderdate.Value();
            public string TransactionType => transactiontype.Value();
            public string ExerciseSequenceAsString => exercisesequenceno.Value();
            public string GrantNumber => grantnumber.Value();
            public string GrantType => granttype.Value();
            public string GrantDateAsString => grantdate.Value();
            public string OrderStatus => statusdesc.Value();
            public string SharesTransactedAsString => requestedsharequantity.Value();

            public int OrderNo => int.Parse(OrderNoAsString);
            public int? ExerciseSequence => string.IsNullOrWhiteSpace(ExerciseSequenceAsString) ? (int?)null : int.Parse(ExerciseSequenceAsString);
            public DateTime OrderDate => DateTime.Parse(OrderDateAsString);
            public DateTime? GrantDate => string.IsNullOrWhiteSpace(GrantDateAsString) ? (DateTime?)null : DateTime.Parse(GrantDateAsString);
            public decimal SharesTransacted => decimal.Parse(SharesTransactedAsString);
        }

        public class Transaction : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(1)")]
            private IWebElement transtypedisp;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(2)")]
            private IWebElement exercisedate;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(3) > a")]
            private IWebElement grantnumber;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(4) > a")]
            private IWebElement exercisesequenceno;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(5)")]
            private IWebElement clientsequenceno;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(6) > span > a")]
            private IWebElement action;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(7)")]
            private IWebElement sharesexercised;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(8)")]
            private IWebElement soldswap;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(9)")]
            private IWebElement price;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(10)")]
            private IWebElement fmv;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(11)")]
            private IWebElement grantpricepaymentmethod;

            [FindsBy(How = How.CssSelector, Using = "td:nth-child(12)")]
            private IWebElement status;

#pragma warning restore 649
            #endregion


            public Transaction(IWebElement container, IWebDriver driver)
                : base(container) { }

            public string TransactionType => transtypedisp.Value();
            public string TransactionDateAsString => exercisedate.Value();
            public string GrantNumber => grantnumber.Value();
            public string TransactionSequenceNumberAsString => exercisesequenceno.Value();
            public string ClientTransactionNo => clientsequenceno.Value();
            public string TransactedAsString => sharesexercised.Value();
            public string SoldSwapAsString => soldswap.Value();
            public string PriceAsString => price.Value();
            public string FmvAsString => fmv.Value();
            public string PaymentType => grantpricepaymentmethod.Value();
            public string Status => status.Value();

            public DateTime TransactionDate => DateTime.Parse(TransactionDateAsString);
            public decimal TransactionSequenceNumber => TransactionSequenceNumberAsString.ToDecimal();
            public decimal Transacted => decimal.Parse(TransactedAsString);
            public decimal SoldSwap => decimal.Parse(SoldSwapAsString);
            public decimal Price => decimal.Parse(PriceAsString, System.Globalization.NumberStyles.Currency);
            public decimal Fmv => decimal.Parse(FmvAsString, System.Globalization.NumberStyles.Currency);
            public AwardPaymentMethod AwardPaymentMethod => new AwardEnumTranslator().TranslateAwardPaymentMethod(PaymentType);

            public bool PayInfoDisplayed => action.IsDisplayed();
        }
    }
}