using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class SeedCapitalTransactionsList : BaseEmPage<SeedCapitalTransactionsList>
    {
        private const string PATH = "/em/Administration/Transactions/Index";
        private const string FRAGMENT = "/Transactions/SeedCapital";

        public static class Column
        {
            public static readonly string Id = "ID";
            public static readonly string Name = "NAME";
            public static readonly string ParticipantId = "PARTICIPANT ID";
            public static readonly string DebtId = "DEBT ID";
            public static readonly string PrincipalIssued = "PRINCIPAL ISSUED";
            public static readonly string IssueDate = "ISSUE DATE";
            public static readonly string InterestAccrued = "INTEREST ACCRUED";
            public static readonly string InterestStartDate = "INTEREST START DATE";
            public static readonly string CashResidual = "CASH RESIDUAL";
            public static readonly string InterestPaid = "INTEREST PAID";
            public static readonly string IssueStatus = "ISSUE STATUS";
            public static readonly string SecurityHolderCategory = "SECURITY HOLDER CATEGORY";
            public static readonly string DebtConverted = "DEBT CONVERTED";
            public static readonly string ConversionSecurity = "CONVERSION SECURITY";
            public static readonly string InterestRate = "INTEREST RATE";
            public static readonly string TotalConversionAmount = "TOTAL CONVERSION AMOUNT";
            public static readonly string FractionalSharePayoutType = "FRACTIONAL SHARE PAYOUT TYPE";
            public static readonly string EstimatedConversionShares = "ESTIMATED CONVERSION SHARES";
            public static readonly string SecurityName = "SECURITY NAME";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public SeedCapitalTransactionsListActions Actions;

        public SeedCapitalTransactionsList(IWebDriver driver)
            : this(driver, null) { }

        public SeedCapitalTransactionsList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;

            Grid = new UiGrid(driver, gridContainer);
            Actions = new SeedCapitalTransactionsListActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            FragmentEqual(FRAGMENT);
            ElementDisplayed(gridContainer);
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
            Grid.Load();
        }

        public SeedCapitalTransactionDetail Open(int index)
        {
            Grid.ClickRow(index);
            return new SeedCapitalTransactionDetail(driver).Load();
        }
    }
}
