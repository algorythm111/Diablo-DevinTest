using System;
using System.Collections.Generic;
using System.Globalization;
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
    public class SeedCapitalTransactionsCreatePayments : BaseEmPage<SeedCapitalTransactionsCreatePayments>
    {
        private const string PATH = "/EM/Administration/Transactions/SeedCapital";
        private const string FRAGMENT = "/NewPayments";


        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.CssSelector, Using = "[ng-form='newPaymentsForm'] #paymentDate[ng-model='vm.dateModel']")]
        private IWebElement paymentDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newPaymentsForm'] [ng-click='payments.onViewRecordsClick()']")]
        private IWebElement onViewRecordsClick;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newPaymentsForm'] [ng-click='payments.onResetClick()']")]
        private IWebElement onResetClick;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newPaymentsForm'] #payCurrentInterestAccrued[name='paymentOptions'][ng-model='payments.model.paymentOptions']")]
        private IWebElement payCurrentInterestAccrued;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newPaymentsForm'] #payPartialInterest[name='paymentOptions'][ng-model='payments.model.paymentOptions']")]
        private IWebElement payPartialInterest;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newPaymentsForm'] #partialInterestFixedAmount[ng-model='payments.model.partialInterestFixedAmount']")]
        private IWebElement partialInterestFixedAmount;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newPaymentsForm'] #partialInterestPercentageAmount[ng-model='payments.model.partialInterestPercentageAmount']")]
        private IWebElement partialInterestPercentageAmount;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='newPaymentsForm']")]
        private IWebElement formnewPaymentsForm;
        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement gridContainer;
        [FindsBy(How = How.CssSelector, Using = "actions-dropdown button[ng-click='vm.actions[0].action()']")]
        private IWebElement submitPayments;

#pragma warning restore 649, 169
        #endregion

        #region Accessors

        public DateTime PaymentDate => GetDate(paymentDate);
        public SeedCapitalTransactionsCreatePayments EnterPaymentDate(DateTime value) => EnterDate(paymentDate, value);
        public CheckboxElement PayCurrentInterestAccrued => new CheckboxElement(payCurrentInterestAccrued);
        public CheckboxElement PayPartialInterest => new CheckboxElement(payPartialInterest); public decimal PartialInterestFixedAmount => GetDecimal(partialInterestFixedAmount);
        public SeedCapitalTransactionsCreatePayments EnterPartialInterestFixedAmount(decimal value) => EnterDecimal(partialInterestFixedAmount, value);
        public decimal PartialInterestPercentageAmount => GetDecimal(partialInterestPercentageAmount);
        public SeedCapitalTransactionsCreatePayments EnterPartialInterestPercentageAmount(decimal value) => EnterDecimal(partialInterestPercentageAmount, value);

        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public IList<Row> Rows => Grid.GetRows((h, e) => new Row(h, e));

        public SeedCapitalTransactionsCreatePayments(IWebDriver driver)
            : this(driver, null) { }

        public SeedCapitalTransactionsCreatePayments(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(onViewRecordsClick);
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

        public SeedCapitalTransactionsCreatePayments ViewRecords()
        {
            onViewRecordsClick.Click();
            throw new NotImplementedException();
        }

        public SeedCapitalTransactionsCreatePayments Reset()
        {
            onResetClick.Click();
            throw new NotImplementedException();
        }

        public SeedCapitalTransactionsPayments SubmitPayments()
        {
            submitPayments.Click();
            return new SeedCapitalTransactionsPayments(driver, parentPage).Load();
        }

        public static class Column
        {
            public static readonly string Name = "NAME";
            public static readonly string ParticipantId = "PARTICIPANT ID";
            public static readonly string SeedCapitalId = "SEED CAPITAL ID";
            public static readonly string PrincipalIssued = "PRINCIPAL ISSUED";
            public static readonly string IssueDate = "ISSUE DATE";
            public static readonly string IssueStatus = "ISSUE STATUS";
            public static readonly string SecurityHolderCategory = "SECURITY HOLDER CATEGORY";
            public static readonly string InterestAccrued = "INTEREST ACCRUED";
            public static readonly string InterestStartDate = "INTEREST START DATE";
            public static readonly string InterestPaidInCash = "INTEREST PAID IN CASH";
            public static readonly string SecurityName = "SECURITY NAME";
            public static readonly string ConversionSecurity = "CONVERSION SECURITY";
            public static readonly string InterestRate = "INTEREST RATE";
            public static readonly string TotalConversionAmount = "TOTAL CONVERSION AMOUNT";
            public static readonly string FractionalSharePayoutType = "FRACTIONAL SHARE PAYOUT TYPE";
            public static readonly string EstimatedConversionShares = "ESTIMATED CONVERSION SHARES";
            public static readonly string WarrantCoverage = "WARRANT COVERAGE";
            public static readonly string WarrantCoveragePercent = "WARRANT COVERAGE %";
            public static readonly string EventInterestOverride = "EVENT INTEREST OVERRIDE";
            public static readonly string TotalSharesConverted = "TOTAL SHARES CONVERTED";
            public static readonly string CalculatedConversionShares = "CALCULATED CONVERSION SHARES";
            public static readonly string InterestConverted = "INTEREST CONVERTED";
            public static readonly string ConversionResidual = "CONVERSION RESIDUAL";
            public static readonly string EventDate = "EVENT DATE";
            public static readonly string PricePerShare = "PRICE PER SHARE";
        }

        public class Row : UiGrid.UiGridRow
        {
            public string Name => Cell("NAME").AsString;
            public string ParticipantId => Cell("PARTICIPANT ID").AsString;
            public string SeedCapitalId => Cell("SEED CAPITAL ID").AsString;
            public decimal? PrincipalIssued => Cell("PRINCIPAL ISSUED").AsDecimal;
            public DateTime? IssueDate => Cell("ISSUE DATE").AsDate;
            public string IssueStatus => Cell("ISSUE STATUS").AsString;
            public string SecurityHolderCategory => Cell("SECURITY HOLDER CATEGORY").AsString;
            public decimal? InterestAccrued => Cell("INTEREST ACCRUED").AsDecimal;
            public DateTime? InterestStartDate => Cell("INTEREST START DATE").AsDate;
            public decimal? InterestPaidInCash => Cell("INTEREST PAID IN CASH").AsDecimal;
            public string SecurityName => Cell("SECURITY NAME").AsString;
            public string ConversionSecurity => Cell("CONVERSION SECURITY").AsString;
            public decimal InterestRate => decimal.Parse(Cell("INTEREST RATE").AsString.TrimEnd('%'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
            public decimal? TotalConversionAmount => Cell("TOTAL CONVERSION AMOUNT").AsDecimal;
            public string FractionalSharePayoutType => Cell("FRACTIONAL SHARE PAYOUT TYPE").AsString;
            public decimal? EstimatedConversionShares => Cell("ESTIMATED CONVERSION SHARES").AsDecimal;
            public string WarrantCoverage => Cell("WARRANT COVERAGE").AsString;
            public string WarrantCoveragePercent => Cell("WARRANT COVERAGE %").AsString;
            public string EventInterestOverride => Cell("EVENT INTEREST OVERRIDE").AsString;
            public decimal? TotalSharesConverted => Cell("TOTAL SHARES CONVERTED").AsDecimal;
            public decimal? CalculatedConversionShares => Cell("CALCULATED CONVERSION SHARES").AsDecimal;
            public decimal? InterestConverted => Cell("INTEREST CONVERTED").AsDecimal;
            public decimal? ConversionResidual => Cell("CONVERSION RESIDUAL").AsDecimal;
            public DateTime? EventDate => Cell("EVENT DATE").AsDate;
            public decimal? PricePerShare => Cell("PRICE PER SHARE").AsDecimal;

            public Row(IEnumerable<string> headers, IWebElement element)
                : base(headers, element) { }
        }
    }
}
