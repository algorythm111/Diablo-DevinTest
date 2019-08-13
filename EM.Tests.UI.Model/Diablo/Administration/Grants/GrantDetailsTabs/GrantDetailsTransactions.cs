using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using EM.BusinessLogic.Taxes.Enums;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class GrantDetailsTransactions : BaseEmPage<GrantDetailsTransactions>
    {
        const string PATH = "/em/Administration/Grants/Detail/{type}/{id}";
        const string PATH_REGEXP = "/em/Administration/Grants/Detail/[A-Z]{3,5}/[\\d]+";
        const string FRAGMENT = "/Transactions";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[selectedrows='ctrl.selectedTaxableEvents'] .ui-grid-contents-wrapper")]
        IWebElement taxableEventsGrid;

        [FindsBy(How = How.CssSelector, Using = "[ng-controller='adminGrantsSecurityTransactionsController as ctrl'] .ui-grid-contents-wrapper")]
        IWebElement securityTransactionsGrid;

        [FindsBy(How = How.CssSelector, Using = "[ng-controller='adminGrantsDividendEquivalentsController as ctrl'] .ui-grid-contents-wrapper")]
        IWebElement dividendEquivalentsGrid;

        [FindsBy(How = How.CssSelector, Using = "[ng-controller='adminGrantsExercisesController as ctrl'] .ui-grid-contents-wrapper")]
        IWebElement exercisesGrid;

        [FindsBy(How = How.CssSelector, Using = "[ng-controller='adminGrantsTaxEventsController as ctrl'] [ng-click='ctrl.deleteTaxableEvents()']")]
        IWebElement deleteTaxableEvents;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='isoddForm'] [is-open='ctrl.isoddSection.open']")]
        IWebElement isoddSection;

        [FindsBy(How = How.Id)]
        IWebElement dispositionDate;

        [FindsBy(How = How.Id)]
        IWebElement marketPriceOnDispositionDate;

        [FindsBy(How = How.Id)]
        IWebElement sharesDisposed;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.newISODD.source']")]
        IWebElement dispositionSource;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addNewISODD()']")]
        IWebElement addNewDisqualifyingDisposition;

        [FindsBy(How = How.CssSelector, Using = "grant-list[savechanges='ctrl.saveChangedISODD'] .ui-grid-contents-wrapper")]
        IWebElement isoDisqualifyingDispositionsGrid;

#pragma warning restore 649
        #endregion

        readonly string type;
        readonly string id;
        readonly ILoadableComponent parentPage;

        public UiGrid TaxableEventsGrid { get; }
        public UiGrid SecurityTransactionsGrid { get; }
        public UiGrid DividendEquivalentsGrid { get; }
        public UiGrid ExercisesGrid { get; }
        public UiGrid IsoDisqualifyingDispositionsGrid { get; }

        public IList<TaxableEventsGridRow> TaxableEventsGridRows => TaxableEventsGrid.GetRows((h, e) => new TaxableEventsGridRow(h, e));
        public IList<SecurityTransactionsGridRow> SecurityTransactionsGridRows => SecurityTransactionsGrid.GetRows((h, e) => new SecurityTransactionsGridRow(h, e));
        public IList<DividendEquivalentsGridRow> DividendEquivalentsGridRows => DividendEquivalentsGrid.GetRows((h, e) => new DividendEquivalentsGridRow(h, e));
        public IList<ExercisesGridRow> ExercisesGridRows => ExercisesGrid.GetRows((h, e) => new ExercisesGridRow(h, e));
        public IList<IsoDisqualifyingDispositionsGridRow> IsoDisqualifyingDispositionsGridRows => IsoDisqualifyingDispositionsGrid.GetRows((h, e) => new IsoDisqualifyingDispositionsGridRow(h, e));

        public GrantDetailsTransactions(IWebDriver driver)
            : this(driver, null, null, null) { }

        public GrantDetailsTransactions(IWebDriver driver, AwardType type, int id, ILoadableComponent parentPage)
            : this(driver, type.GetDescription(), id.ToString(), parentPage) { }

        public GrantDetailsTransactions(IWebDriver driver, string type, string id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.type = type;
            this.id = id;
            this.parentPage = parentPage;

            TaxableEventsGrid = new UiGrid(driver, taxableEventsGrid);
            SecurityTransactionsGrid = new UiGrid(driver, securityTransactionsGrid);
            DividendEquivalentsGrid = new UiGrid(driver, dividendEquivalentsGrid);
            ExercisesGrid = new UiGrid(driver, exercisesGrid);
            IsoDisqualifyingDispositionsGrid = new UiGrid(driver, isoDisqualifyingDispositionsGrid);
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (GetPath() != null && !driver.CurrentPathEqualsTo(GetPath()))
            {
                UnableToLoadMessage = "[GrantDetailsTransactions] Invalid path";
                return false;
            }
            if (!driver.CurrentPathMatches(PATH_REGEXP))
            {
                UnableToLoadMessage = "[GrantDetailsTransactions] path does not match regexp";
                return false;
            }
            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "[GrantDetailsTransactions] Invalid fragment";
                return false;
            }
            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[GrantDetailsTransactions] Spinner is displayed";
                return false;
            }
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && GetPath() != null)
            {
                parentPage.Load();
                driver.Open(GetPath(), FRAGMENT);
            }
            // These grids are not visible for all award types. Cannot load them here
            // TaxableEventsGrid.Load();
            // SecurityTransactionsGrid.Load();
            // DividendEquivalentsGrid.Load();
        }

        public ConfirmDialog DeleteTaxableEvents()
        {
            deleteTaxableEvents.ScrollToCenter();
            deleteTaxableEvents.Click();
            return new ConfirmDialog(driver).Load();
        }

        public GrantDetailsTransactions DeleteTaxableEventsAndConfirm()
        {
            DeleteTaxableEvents().Ok();
            driver.WaitForDiabloSpinner();
            new Alert(driver).ExpectingSuccess().Load();
            return this;
        }

        public DividendEquivalentVestingScheduleModal OpenDividendEquivalentVestingSchedule(int index)
        {
            DividendEquivalentsGrid.ClickRow(index);
            return new DividendEquivalentVestingScheduleModal(driver).Load();
        }

        public void AddIsoDisqualifyingDisposition(DateTime date, decimal marketPrice, decimal shares, DispositionSource source)
        {
            isoddSection.ScrollIntoView();

            dispositionDate.Set(DiabloHelper.Date(date));
            marketPriceOnDispositionDate.Set(marketPrice.ToString());
            sharesDisposed.Set(shares.ToString());
            dispositionSource.Set(source.GetDescription());

            addNewDisqualifyingDisposition.Click();
            Alert.WaitSpinning(driver);
            driver.WaitForDiabloSpinner();
        }

        string GetPath()
        {
            if (!string.IsNullOrEmpty(type) && !string.IsNullOrEmpty(id))
            {
                return PATH.Replace("{type}", type).Replace("{id}", id);
            }
            return null;
        }

        public static class TaxableEventsGridColumn
        {
            public static readonly string EventType = "Event Type";
            public static readonly string ProcessedEventDate = "Processed Event Date";
            public static readonly string ScheduledDate = "Scheduled Date";
            public static readonly string AwardSharesTaxed = "Award Shares Taxed";
            public static readonly string DeSharesTaxed = "DE Shares Taxed";
            public static readonly string MarketValue = "Market Value";
            public static readonly string PurchasePrice = "Purchase Price";
            public static readonly string SharesWithheld = "Shares Withheld";
            public static readonly string TaxableGain = "Taxable Gain";
            public static readonly string Tax = "Tax";
            public static readonly string NetCashAmount = "Net Cash Amount";
        }

        public static class SecurityTransactionsGridColumn
        {
            public static readonly string IssueDate = "Issue Date";
            public static readonly string Type = "Type";
            public static readonly string CertificateNumber = "Certificate Number";
            public static readonly string SharesIssued = "Shares Issued";
            public static readonly string Status = "Status";
            public static readonly string SharePrice = "Share Price";
        }

        public static class DividendEquivalentsGridColumn
        {
            public static readonly string DividendEquivalentId = "Dividend Equivalent ID";
            public static readonly string RecordDate = "Record Date";
            public static readonly string PaymentDate = "Payment Date";
            public static readonly string PayoutType = "Payout Type";
            public static readonly string PaymentRate = "Payment Rate";
            public static readonly string UnvestedAwardSharesOnRecordDate = "Unvested Award Shares on Record Date";
            public static readonly string CashValue = "Cash Value";
            public static readonly string Fmv = "FMV";
            public static readonly string SharesAwarded = "Shares Awarded";
            public static readonly string DeSharesCancelled = "DE Shares Cancelled";
        }

        public static class ExercisesGridColumn
        {
            public static readonly string SequenceNumber = "Sequence Number";
            public static readonly string ExerciseDate = "Exercise Date";
            public static readonly string SharesExercised = "Shares Exercised";
            public static readonly string GrantPrice = "Grant Price";
            public static readonly string TaxableGain = "Taxable Gain";
            public static readonly string GrantPricePaymentMethod = "Grant Price Payment Method";
            public static readonly string TaxPaymentMethod = "Tax Payment Method";
            public static readonly string ShareElection = "Share Election";
            public static readonly string Status = "Status";
            public static readonly string DateTraded = "Date Traded";
        }

        public static class IsoDisqualifyingDispositionsGridColumn
        {
            public static readonly string DispositionNumber = "Disposition Number";
            public static readonly string ExerciseSequenceNumber = "Exercise Sequence Number";
            public static readonly string ClientDispositionNumber = "Client Disposition Number";
            public static readonly string ExerciseDate = "Exercise Date";
            public static readonly string FmvOnExerciseDate = "FMV on Exercise Date";
            public static readonly string DispositionDate = "Disposition Date";
            public static readonly string MarketPriceOnDispositionDate = "Market Price On Disposition Date";
            public static readonly string SharesDisposed = "Shares Disposed";
            public static readonly string Source = "Source";
            public static readonly string OrdinaryIncome = "Ordinary Income";
            public static readonly string TransactionAmount = "Transaction Amount";
        }

        public class TaxableEventsGridRow : UiGrid.UiGridRow
        {
            public TaxEventType EventType => Cell("Event Type").AsEnum<TaxEventType>();
            public DateTime? ProcessedEventDate => Cell("Processed Event Date").AsDate;
            public DateTime? ScheduledDate => Cell("Scheduled Date").AsDate;
            public decimal? AwardSharesTaxed => Cell("Award Shares Taxed").AsDecimal;
            public decimal? DeSharesTaxed => Cell("DE Shares Taxed").AsDecimal;
            public decimal? MarketValue => Cell("Market Value").AsDecimal;
            public decimal? PurchasePrice => Cell("Purchase Price").AsDecimal;
            public decimal? SharesWithheld => Cell("Shares Withheld").AsDecimal;
            public decimal? TaxableGain => Cell("Taxable Gain").AsDecimal;
            public decimal? Tax => Cell("Tax").AsDecimal;
            public decimal? NetCashAmount => Cell("Net Cash Amount").AsDecimal;

            public TaxableEventsGridRow(IEnumerable<string> headers, IWebElement element)
                : base(headers, element) { }
        }

        public class SecurityTransactionsGridRow : UiGrid.UiGridRow
        {
            public DateTime? IssueDate => Cell("Issue Date").AsDate;
            public IssueType Type => Cell("Type").AsEnum<IssueType>();
            public decimal? CertificateNumber => Cell("Certificate Number").AsDecimal;
            public decimal? SharesIssued => Cell("Shares Issued").AsDecimal;
            public IssueStatus Status => Cell("Status").AsEnum<IssueStatus>();
            public decimal? SharePrice => Cell("Share Price").AsDecimal;

            public SecurityTransactionsGridRow(IEnumerable<string> headers, IWebElement element)
                : base(headers, element) { }
        }

        public class DividendEquivalentsGridRow : UiGrid.UiGridRow
        {
            public decimal? DividendEquivalentId => Cell("Dividend Equivalent ID").AsDecimal;
            public DateTime? RecordDate => Cell("Record Date").AsDate;
            public DateTime? PaymentDate => Cell("Payment Date").AsDate;
            public DividendEquivalentType PayoutType => Cell("Payout Type").AsEnum<DividendEquivalentType>();
            public decimal? PaymentRate => Cell("Payment Rate").AsDecimal;
            public decimal? UnvestedAwardSharesOnRecordDate => Cell("Unvested Award Shares on Record Date").AsDecimal;
            public decimal? CashValue => Cell("Cash Value").AsDecimal;
            public decimal? Fmv => Cell("FMV").AsDecimal;
            public decimal? SharesAwarded => Cell("Shares Awarded").AsDecimal;
            public decimal? DeSharesCancelled => Cell("DE Shares Cancelled").AsDecimal;

            public DividendEquivalentsGridRow(IEnumerable<string> headers, IWebElement element)
                : base(headers, element) { }
        }

        public class ExercisesGridRow : UiGrid.UiGridRow
        {
            public string SequenceNumber => Cell("Sequence Number").AsString;
            public DateTime? ExerciseDate => Cell("Exercise Date").AsDate;
            public decimal? SharesExercised => Cell("Shares Exercised").AsDecimal;
            public decimal? GrantPrice => Cell("Grant Price").AsDecimal;
            public decimal? TaxableGain => Cell("Taxable Gain").AsDecimal;
            public AwardPaymentMethod GrantPricePaymentMethod => Cell("Grant Price Payment Method").AsEnum<AwardPaymentMethod>();
            public TaxPaymentMethod TaxPaymentMethod => Cell("Tax Payment Method").AsEnum<TaxPaymentMethod>();
            public ElectionMethod ShareElection => Cell("Share Election").AsEnum<ElectionMethod>();
            public ExerciseStatus Status => Cell("Status").AsEnum<ExerciseStatus>();
            public DateTime? DateTraded => Cell("Date Traded").AsDate;

            public ExercisesGridRow(IEnumerable<string> headers, IWebElement element)
                : base(headers, element) { }
        }

        public class IsoDisqualifyingDispositionsGridRow : UiGrid.UiGridRow
        {
            public decimal? DispositionNumber => Cell("Disposition Number").AsDecimal;
            public decimal? ExerciseSequenceNumber => Cell("Exercise Sequence Number").AsDecimal;
            public string ClientDispositionNumber => Cell("Client Disposition Number").AsString;
            public DateTime? ExerciseDate => Cell("Exercise Date").AsDate;
            public decimal? FmvOnExerciseDate => Cell("FMV on Exercise Date").AsDecimal;
            public DateTime? DispositionDate => Cell("Disposition Date").AsDate;
            public decimal? MarketPriceOnDispositionDate => Cell("Market Price On Disposition Date").AsDecimal;
            public decimal? SharesDisposed => Cell("Shares Disposed").AsDecimal;
            public DispositionSource Source => Cell("Source").AsEnum<DispositionSource>();
            public decimal? OrdinaryIncome => Cell("Ordinary Income").AsDecimal;
            public decimal? TransactionAmount => Cell("Transaction Amount").AsDecimal;

            public IsoDisqualifyingDispositionsGridRow(IEnumerable<string> headers, IWebElement element)
                : base(headers, element) { }
        }
    }
}
