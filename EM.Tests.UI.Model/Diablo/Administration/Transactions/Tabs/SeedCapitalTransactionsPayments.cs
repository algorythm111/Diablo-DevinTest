using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class SeedCapitalTransactionsPayments : BaseEmPage<SeedCapitalTransactionsPayments>
    {
        private const string PATH = "/EM/Administration/Transactions/SeedCapital";
        private const string FRAGMENT = "/Payments";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;
        public UiGrid Grid { get; }
        public IList<Row> Rows => Grid.GetRows((h, e) => new Row(h, e));
        public SeedCapitalTransactionsPaymentsActions Actions;

        public SeedCapitalTransactionsPayments(IWebDriver driver)
            : this(driver, null) { }

        public SeedCapitalTransactionsPayments(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
            Actions = new SeedCapitalTransactionsPaymentsActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(gridContainer);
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

        public static class Column
        {
            public static readonly string Name = "NAME";
            public static readonly string ParticipantId = "PARTICIPANT ID";
            public static readonly string SeedCapitalId = "SEED CAPITAL ID";
            public static readonly string PaymentDate = "PAYMENT DATE";
            public static readonly string PaymentAmount = "PAYMENT AMOUNT";
            public static readonly string InterestStartDate = "INTEREST START DATE";
            public static readonly string TotalConversionAmount = "TOTAL CONVERSION AMOUNT";
            public static readonly string InterestPaidInCash = "INTEREST PAID IN CASH";
        }

        public class Row : UiGrid.UiGridRow
        {
            public string Name => Cell("NAME").AsString;
            public string ParticipantId => Cell("PARTICIPANT ID").AsString;
            public string SeedCapitalId => Cell("SEED CAPITAL ID").AsString;
            public DateTime? PaymentDate => Cell("PAYMENT DATE").AsDate;
            public decimal? PaymentAmount => Cell("PAYMENT AMOUNT").AsDecimal;
            public DateTime? InterestStartDate => Cell("INTEREST START DATE").AsDate;
            public decimal? TotalConversionAmount => Cell("TOTAL CONVERSION AMOUNT").AsDecimal;
            public decimal? InterestPaidInCash => Cell("INTEREST PAID IN CASH").AsDecimal;

            public Row(IEnumerable<string> headers, IWebElement element)
                : base(headers, element) { }
        }
    }
}
