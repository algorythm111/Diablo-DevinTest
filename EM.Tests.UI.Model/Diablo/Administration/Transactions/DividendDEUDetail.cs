using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class DividendDEUDetail : BaseEmPage<DividendDEUDetail>
    {
        const string PATH = "/EM/Administration/Transactions/Index";

        public static class Column
        {
            public static readonly string SequenceNumber = "Sequence Number";
            public static readonly string Name = "Name";
            public static readonly string ParticipantId = "Participant ID";
            public static readonly string GrantType = "Grant Type";
            public static readonly string GrantDate = "Grant Date";
            public static readonly string GrantNumber = "Grant Number";
            public static readonly string SharesUnitsHeld = "Shares/Units Held";
            public static readonly string CashValue = "Cash Value";
            public static readonly string DivDeShares = "Div/DE Shares";
            public static readonly string VestedDeShares = "Vested DE Shares";
            public static readonly string UnvestedDeShares = "Unvested DE Shares";
            public static readonly string CancelledDeShares = "Cancelled DE Shares";
        }

        // TODO rework here, cab be
        // /Transactions/DE/Grant/ ...
        // /Transactions/DIV/Security/59639/Detail
        const string FRAGMENT_START = "/Transactions/D";
        const string FRAGMENT_END = "/Detail";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement identifier;

        [FindsBy(How = How.Id)]
        IWebElement stockIncentivePlan;

        [FindsBy(How = How.Id)]
        IWebElement recordDate;

        [FindsBy(How = How.Id)]
        IWebElement paymentDate;

        [FindsBy(How = How.Id)]
        IWebElement grantType;

        [FindsBy(How = How.Id)]
        IWebElement cashOrStock;

        [FindsBy(How = How.Id)]
        IWebElement rate;

        [FindsBy(How = How.Id)]
        IWebElement cashPerShare;

        [FindsBy(How = How.Id)]
        IWebElement calculationPrice;

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        public UiGrid Grid { get; }

        public DividendDEUDetail(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentContains(FRAGMENT_START);
            this.FragmentContains(FRAGMENT_END);
            this.ElementDisplayed(identifier);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[DividendDEUDetail] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            Grid.Load();
        }

        public string Identifier => identifier.Value();
        public string RecordDate => recordDate.Value();
        public DateTime RecordDateAsDateTime => DiabloHelper.ParseDate(RecordDate);
        public string PaymentDate => paymentDate.Value();
        public DateTime PaymentDateAsDateTime => DiabloHelper.ParseDate(PaymentDate);
        public string CashOrStock => cashOrStock.Value();
        public string Rate => rate.Value();
        public decimal RateAsDecimal => decimal.Parse(Rate);
        public string CashPerShare => cashPerShare.Value();
        public string CalculationPrice => calculationPrice.Value();
        public string StockIncentivePlan => stockIncentivePlan.Value();
        public string GrantType => grantType.Value();
        public decimal CashPerShareAsDecimal => decimal.Parse(CashPerShare);
    }
}
