using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Globalization;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class NewDividendPreview : BaseEmPage<NewDividendPreview>
    {
        const string PATH = "/EM/Administration/Transactions/Index";
        const string FRAGMENT = "/Transactions/NewDividend/Preview";

        public static class Column
        {
            public static readonly string Name = "Name";
            public static readonly string ParticipantId = "Participant ID";
            public static readonly string StockIncentivePlan = "Stock Incentive Plan";

            public static readonly string GrantType = "Grant Type";
            public static readonly string GrantDate = "Grant Date";
            public static readonly string GrantNumber = "Grant Number";

            public static readonly string CalculationPrice = "Calculation Price";
            public static readonly string SharesUnitsHeld = "Shares/Units Held";
            public static readonly string CashValue = "Cash Value";
            public static readonly string DivDeShares = "Div/DE Shares";
            public static readonly string SharesPaid = "Shares Paid";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement identifier;

        [FindsBy(How = How.Id)]
        IWebElement recordDate;

        [FindsBy(How = How.Id)]
        IWebElement paymentDate;

        [FindsBy(How = How.Id)]
        IWebElement security;

        [FindsBy(How = How.Id)]
        IWebElement cashOrStock;

        [FindsBy(How = How.Id)]
        IWebElement rate;

        [FindsBy(How = How.Id)]
        IWebElement cashPerShare;

        [FindsBy(How = How.Id)]
        IWebElement totalDivDetoBeProcesseed;

        [FindsBy(How = How.Id)]
        IWebElement totalSharesOrrUnitHeldCash;

        [FindsBy(How = How.Id)]
        IWebElement totalSharesOrrUnitHeldStock;

        [FindsBy(How = How.Id, Using = "totalSharesOrrUnitHeldCash")]
        [FindsBy(How = How.Id, Using = "totalSharesOrrUnitHeldStock")]
        IWebElement totalSharesUnitsHeld;

        [FindsBy(How = How.Id)]
        IWebElement totalCashValue;

        [FindsBy(How = How.Id)]
        IWebElement totalDivDeSharesOrUnits;


        // DEU
        [FindsBy(How = How.Id)]
        IWebElement grantType;

        [FindsBy(How = How.Id)]
        IWebElement stockIncentivePlan;

        [FindsBy(How = How.ClassName, Using = "ui-grid")]
        IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        public UiGrid Grid { get; }
        public NewDividendPreviewActions Actions { get; }

        public NewDividendPreview(IWebDriver driver)
            : base(driver)
        {
            Grid = new UiGrid(driver, gridContainer);
            Actions = new NewDividendPreviewActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(identifier);
            this.ElementDisplayed(gridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[NewDividendPreview] Spinner is displayed";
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
        public string Security => security.Value();
        public string CashOrStock => cashOrStock.Value();
        public DividendEquivalentType CashOrStockAsEnum => CashOrStock.GetValueFromDescription<DividendEquivalentType>();
        public string Rate => rate.Value();
        public decimal RateAsDecimal => decimal.Parse(Rate);
        public string CashPerShare => cashPerShare.Value();
        public string TotalDivDetoBeProcesseed => totalDivDetoBeProcesseed.Value();
        public int TotalDivDetoBeProcesseedAsInteger => int.Parse(TotalDivDetoBeProcesseed);
        public string TotalSharesOrrUnitHeldCash => totalSharesOrrUnitHeldCash.Value();
        public decimal TotalSharesOrrUnitHeldCashAsDecimal => decimal.Parse(TotalSharesOrrUnitHeldCash);

        public string TotalSharesOrrUnitHeldStock => totalSharesOrrUnitHeldStock.Value();
        public decimal TotalSharesOrrUnitHeldStockAsDecimal => decimal.Parse(TotalSharesOrrUnitHeldStock);

        public string TotalSharesUnitsHeld => totalSharesUnitsHeld.Value();
        public decimal TotalSharesUnitsHeldAsDecimal => decimal.Parse(TotalSharesUnitsHeld, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint);

        public string TotalCashValue => totalCashValue.Value();
        public decimal TotalCashValueAsDecimal => decimal.Parse(TotalCashValue);

        public string TotalDivDeSharesOrUnits => totalDivDeSharesOrUnits.Value();
        public decimal TotalDivDeSharesOrUnitsAsDecimal => decimal.Parse(TotalDivDeSharesOrUnits);

        public string StockIncentivePlan => stockIncentivePlan.Value();
        public string GrantType => grantType.Value();
        public decimal CashPerShareAsDecimal => decimal.Parse(CashPerShare);


        // Convenience methods

        public DividendsAndDeusSummary ProcessParticipant(string name)
        {
            Grid.FilterReset(Column.Name, name);
            Grid.SelectAllWhere(Column.Name, name);
            return new NewDividendPreviewActions(driver).ProcessSelected();
        }

        public DividendsAndDeusSummary ProcessAward(string awardNumber)
        {
            Grid.FilterReset(Column.GrantNumber, awardNumber);
            if (Grid.IsEmpty())
            {
                throw new AwardNotFoundException($"No awards to process. Award Number: {awardNumber}");
            }
            Grid.SelectAll();
            return new NewDividendPreviewActions(driver).ProcessSelected();
        }

        public DividendsAndDeusSummary ProcessAll()
        {
            Grid.FilterReset();
            Grid.SelectAll();
            return new NewDividendPreviewActions(driver).ProcessSelected();
        }
    }
}
