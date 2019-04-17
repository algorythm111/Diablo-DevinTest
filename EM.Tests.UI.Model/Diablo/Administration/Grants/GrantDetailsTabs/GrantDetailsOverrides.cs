using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class GrantDetailsOverrides : BaseEmPage<GrantDetailsOverrides>
    {
        private static readonly string PATH = "/em/Administration/Grants/Detail/{type}/{id}";
        private static readonly string PATH_REGEXP = "/em/Administration/Grants/Detail/[A-Z]{3,5}/[\\d]+";
        private static readonly string FRAGMENT = "/Overrides";

        #region Elements

#pragma warning disable 649

        // Grant Detail

        [FindsBy(How = How.Id)]
        private IWebElement participant;

        [FindsBy(How = How.Id)]
        private IWebElement equityHolderCode;

        [FindsBy(How = How.Id)]
        private IWebElement grantNumber;

        [FindsBy(How = How.Id)]
        private IWebElement grantDate;

        [FindsBy(How = How.Name)]
        private IWebElement sharesGranted;

        [FindsBy(How = How.Id)]
        private IWebElement vestingStartDate;

        // Expense Overrides

        [FindsBy(How = How.Id)]
        private IWebElement expenseAsOfDate;

        [FindsBy(How = How.Id)]
        private IWebElement ceExpenseToDate;

        [FindsBy(How = How.Id)]
        private IWebElement expenseToDate;

        [FindsBy(How = How.Id)]
        private IWebElement vestedExpense;

        [FindsBy(How = How.Id)]
        private IWebElement addExpenseButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteExpenseOverride()']")]
        private IWebElement deleteSelectedExpence;

        [FindsBy(How = How.CssSelector, Using = "[options='ctrl.expenseGridOptions'] > div")]
        private IWebElement expenseOverridesGrid;


        [FindsBy(How = How.Id)]
        private IWebElement fvoOptionAsOfDate;
        [FindsBy(How = How.Id)]
        private IWebElement fvoOptionFairValue;
        [FindsBy(How = How.Id)]
        private IWebElement fvoOptionVolatilityRate;
        [FindsBy(How = How.Id)]
        private IWebElement fvoOptionPricingTerm;
        [FindsBy(How = How.Id)]
        private IWebElement fvoOptionMPatGrant;
        [FindsBy(How = How.Id)]
        private IWebElement fvoOptionRFRate;
        [FindsBy(How = How.Id)]
        private IWebElement fvoOptionDividendRate;
        [FindsBy(How = How.Id)]
        private IWebElement trancheEndDate;
        [FindsBy(How = How.Id)]
        private IWebElement addOptionFairValueOverride;
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteOptionFVO()']")]
        private IWebElement deleteSelectedFairValues;
        [FindsBy(How = How.CssSelector, Using = "[options='ctrl.optionFVOGridOptions'] > div")]
        private IWebElement fairValuesOverridesGrid;

        [FindsBy(How = How.Id)]
        private IWebElement fvoAwardAsOfDate;
        [FindsBy(How = How.Id)]
        private IWebElement fvoAwardFairValue;
        [FindsBy(How = How.Id)]
        private IWebElement fvoAwardFairMarketValue;
        [FindsBy(How = How.Id)]
        private IWebElement fvoAwardPurchasePrice;
        [FindsBy(How = How.Id)]
        private IWebElement fvoAwardTrancheDate;
        [FindsBy(How = How.Id)]
        private IWebElement addAwardFairValueOverride;
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteRSFairValue()']")]
        private IWebElement deleteSelectedAwardFairValues;
        [FindsBy(How = How.CssSelector, Using = "[options='ctrl.RSFairValueGridOptions'] > div")]
        private IWebElement fairAwardValuesOverridesGrid;

        [FindsBy(How = How.Id)]
        private IWebElement frAsOfDate;
        [FindsBy(How = How.Id)]
        private IWebElement frForfPercent;
        [FindsBy(How = How.Id)]
        private IWebElement addForfRate;
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteForfRate()']")]
        private IWebElement deleteSelectedForfeitureRates;
        [FindsBy(How = How.CssSelector, Using = "[options='ctrl.forfeitureGridOptions'] > div")]
        private IWebElement forfeitureRateOverridesGrid;

        [FindsBy(How = How.Id)]
        private IWebElement spoAsOfDate;
        [FindsBy(How = How.Id)]
        private IWebElement spoBegin;
        [FindsBy(How = How.Id)]
        private IWebElement spoEnd;
        [FindsBy(How = How.Id)]
        private IWebElement recogStraightline;
        [FindsBy(How = How.Id)]
        private IWebElement addSPOButton;
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteServicePeriod()']")]
        private IWebElement deleteServicePeriods;
        [FindsBy(How = How.CssSelector, Using = "[options='ctrl.servicePeriodOptions'] > div")]
        private IWebElement servicePeriodGridOverridesGrid;

#pragma warning restore 649
        #endregion

        public UiGrid ExpenseGrid { get; private set; }
        public UiGrid FairValuesGrid { get; private set; }
        public UiGrid FairAwardValuesGrid { get; private set; }
        public UiGrid ForfeitureRateGrid { get; private set; }
        public UiGrid ServicePeriodGrid { get; private set; }

        private string type;
        private string id;
        private ILoadableComponent parentPage;

        public GrantDetailsOverrides(IWebDriver driver)
            : this(driver, null, null, null) { }

        public GrantDetailsOverrides(IWebDriver driver, AwardType type, int id, ILoadableComponent parentPage)
            : this(driver, type.GetDescription(), id.ToString(), parentPage) { }

        public GrantDetailsOverrides(IWebDriver driver, string type, string id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.type = type;
            this.id = id;
            this.parentPage = parentPage;

            ExpenseGrid = new UiGrid(driver, expenseOverridesGrid);
            FairValuesGrid = new UiGrid(driver, fairValuesOverridesGrid);
            FairAwardValuesGrid = new UiGrid(driver, fairAwardValuesOverridesGrid);
            ForfeitureRateGrid = new UiGrid(driver, forfeitureRateOverridesGrid);
            ServicePeriodGrid = new UiGrid(driver, servicePeriodGridOverridesGrid);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(participant);
            this.ElementDisplayed(equityHolderCode);
            this.ElementDisplayed(grantNumber);

            if (getPath() != null && !driver.CurrentPathEqualsTo(getPath()))
            {
                UnableToLoadMessage = "[GrantDetailsOverrides] invalid path";
                return false;
            }

            else if (!driver.CurrentPathMatches(PATH_REGEXP))
            {
                UnableToLoadMessage = "[GrantDetailsOverrides] path does not match regexp";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[GrantDetailsOverrides] spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && getPath() != null)
            {
                parentPage.Load();
                driver.Open(getPath(), FRAGMENT);
            }
            ExpenseGrid.Load();
        }

        private string getPath()
        {
            if (!string.IsNullOrEmpty(type) && !string.IsNullOrEmpty(id))
            {
                return PATH.Replace("{type}", type).Replace("{id}", id);
            }
            return null;
        }

        public string Name => participant.Value();
        public string ParticipantId => equityHolderCode.Value();
        public string GrantNumber => grantNumber.Value();
        public string GrantDate => grantDate.Value();
        public DateTime GrantDateAsDateTime => DiabloHelper.ParseDate(GrantDate);
        public string SharesGranted => sharesGranted.Value();
        public decimal SharesGrantedAsDecimal => GetDecimal(sharesGranted);
        public string VestingStartDate => vestingStartDate.Value();

        private GrantDetailsOverrides EnterExpenseAsOfDate(string value)
        {
            expenseAsOfDate.Set(value);
            return this;
        }

        private GrantDetailsOverrides EnterExpenseAsOfDate(DateTime value)
        {
            return EnterExpenseAsOfDate(DiabloHelper.Date(value));
        }

        private GrantDetailsOverrides EnterExpanseCeExpenseToDate(string value)
        {
            ceExpenseToDate.Set(value);
            return this;
        }

        private GrantDetailsOverrides EnterExpanseToDate(string value)
        {
            expenseToDate.Set(value);
            return this;
        }

        private GrantDetailsOverrides EnterExpanseVested(string value)
        {
            vestedExpense.Set(value);
            return this;
        }

        private GrantDetailsOverrides AddExpence()
        {
            addExpenseButton.Click();
            return this;
        }

        public GrantDetailsOverrides DeleteSelectedExpence()
        {
            deleteSelectedExpence.Click();
            return this;
        }

        // TODO Why ceExpence is mandatory parameter? It is possible to save expence override with only expence to date OR only vested expence
        public GrantDetailsOverrides AddExpence(DateTime date, decimal ceExpense, decimal? expenceToDate = null, decimal? vestedExpence = null)
        {
            EnterExpenseAsOfDate(DiabloHelper.Date(date));
            EnterExpanseCeExpenseToDate(ceExpense.ToString(DiabloHelper.CULTURE));
            if (expenceToDate != null) EnterExpanseToDate(((decimal)expenceToDate).ToString(DiabloHelper.CULTURE));
            if (vestedExpence != null) EnterExpanseVested(((decimal)vestedExpence).ToString(DiabloHelper.CULTURE));
            return AddExpence();
        }

        // Section Fair Value Overrides

        public GrantDetailsOverrides EnterRiskFreeRate(string value)
        {
            fvoOptionRFRate.Set(value);
            return this;
        }

        public GrantDetailsOverrides EnterRiskFreeRate(decimal value)
        {
            return EnterRiskFreeRate(value.ToString());
        }

        private GrantDetailsOverrides EnterMarketPriceAtGrant(string value)
        {
            fvoOptionMPatGrant.Set(value);
            return this;
        }

        private GrantDetailsOverrides EnterExpectedTerm(string value)
        {
            fvoOptionPricingTerm.Set(value);
            return this;
        }

        private GrantDetailsOverrides EnterVolatilityRate(string value)
        {
            fvoOptionVolatilityRate.Set(value);
            return this;
        }

        public GrantDetailsOverrides EnterFairValue(string value)
        {
            fvoOptionFairValue.Set(value);
            return this;
        }

        public GrantDetailsOverrides EnterFairValue(decimal value)
        {
            return EnterFairValue(value.ToString());
        }

        private GrantDetailsOverrides EnterDividendRate(string value)
        {
            fvoOptionDividendRate.Set(value);
            return this;
        }

        public GrantDetailsOverrides EnterTrancheDate(DateTime value)
        {
            trancheEndDate.Set(DiabloHelper.Date(value));
            return this;
        }

        public GrantDetailsOverrides EnterFairValueAsOfDate(string value)
        {
            fvoOptionAsOfDate.Set(value);
            return this;
        }

        public GrantDetailsOverrides EnterFairValueAsOfDate(DateTime value)
        {
            return EnterFairValueAsOfDate(DiabloHelper.Date(value));
        }

        public GrantDetailsOverrides AddFairValue()
        {
            addOptionFairValueOverride.Click();
            return this;
        }

        public GrantDetailsOverrides DeleteSelectedFairValue()
        {
            deleteSelectedFairValues.Click();
            return this;
        }

        // Works for ISO, NQSO, PNQ, SSAR, CSAR
        public GrantDetailsOverrides AddOptionFairValue(DateTime date, DateTime trancheDate, decimal dividendRate,
            decimal? fairvalue = null, decimal? volatilityRate = null, decimal? expectedTerm = null,
            decimal? marketPriceAtGrant = null, decimal? riskFreeInterestRate = null)
        {
            EnterFairValueAsOfDate(DiabloHelper.Date(date));
            EnterDividendRate(dividendRate.ToString(DiabloHelper.CULTURE));
            if (fairvalue != null) EnterFairValue(((decimal)fairvalue).ToString(DiabloHelper.CULTURE));
            if (volatilityRate != null) EnterVolatilityRate(((decimal)volatilityRate).ToString(DiabloHelper.CULTURE));
            if (expectedTerm != null) EnterExpectedTerm(((decimal)expectedTerm).ToString(DiabloHelper.CULTURE));
            if (marketPriceAtGrant != null) EnterMarketPriceAtGrant(((decimal)marketPriceAtGrant).ToString(DiabloHelper.CULTURE));
            if (riskFreeInterestRate != null) EnterRiskFreeRate(((decimal)riskFreeInterestRate).ToString(DiabloHelper.CULTURE));
            EnterTrancheDate(trancheDate);
            return AddFairValue();
        }

        // Fair Value for Awards

        private GrantDetailsOverrides EnterAwardFairValueAsOfDate(string value)
        {
            fvoAwardAsOfDate.Set(value);
            return this;
        }

        public GrantDetailsOverrides EnterAwardFairValueAsOfDate(DateTime value)
        {
            return EnterAwardFairValueAsOfDate(DiabloHelper.Date(value));
        }

        private GrantDetailsOverrides EnterAwardFairValueTrancheDate(string value)
        {
            fvoAwardTrancheDate.Set(value);
            return this;
        }

        private GrantDetailsOverrides EnterAwardFairValue(string value)
        {
            fvoAwardFairValue.Set(value);
            return this;
        }

        public GrantDetailsOverrides EnterAwardFairValue(decimal value)
        {
            return EnterAwardFairValue(value.ToString());
        }

        private GrantDetailsOverrides EnterMarketPrice(string value)
        {
            fvoAwardFairMarketValue.Set(value);
            return this;
        }

        private GrantDetailsOverrides EnterPurchasePrice(string value)
        {
            fvoAwardPurchasePrice.Set(value);
            return this;
        }

        public GrantDetailsOverrides AddAwardFairValue()
        {
            addAwardFairValueOverride.Click();
            return this;
        }

        public GrantDetailsOverrides DeleteSelectedAwardFairValue()
        {
            deleteSelectedAwardFairValues.Click();
            return this;
        }

        // Works for restricted and performance grants
        public GrantDetailsOverrides AddAwardFairValue(DateTime date, DateTime trancheDate, decimal fairValue, decimal? marketPrice = null, decimal? purchasePrice = null)
        {
            EnterAwardFairValueAsOfDate(DiabloHelper.Date(date));
            EnterAwardFairValueTrancheDate(DiabloHelper.Date(trancheDate));
            EnterAwardFairValue(fairValue.ToString(DiabloHelper.CULTURE));
            if (marketPrice != null) EnterMarketPrice(((decimal)marketPrice).ToString(DiabloHelper.CULTURE));
            if (purchasePrice != null) EnterPurchasePrice(((decimal)purchasePrice).ToString(DiabloHelper.CULTURE));
            return AddAwardFairValue();
        }

        // Section Forfeiture Rates Overrides

        private GrantDetailsOverrides EnterForfeiturePercentage(string value)
        {
            frForfPercent.Set(value);
            return this;
        }

        private GrantDetailsOverrides EnterForfeitureRateAsOfDate(string value)
        {
            frAsOfDate.Set(value);
            return this;
        }

        private GrantDetailsOverrides AddForfeitureRate()
        {
            addForfRate.Click();
            return this;
        }

        public GrantDetailsOverrides DeleteSelectedForfeitureRates()
        {
            deleteSelectedForfeitureRates.Click();
            return this;
        }

        public GrantDetailsOverrides AddForfeitureRate(DateTime date, decimal percentage)
        {
            EnterForfeitureRateAsOfDate(DiabloHelper.Date(date));
            EnterForfeiturePercentage(percentage.ToString(DiabloHelper.CULTURE));
            return AddForfeitureRate();
        }

        // Section Service Periods Overrides

        public GrantDetailsOverrides EnterServicePeriodAsOfDate(string value)
        {
            spoAsOfDate.Set(value);
            return this;
        }
        public GrantDetailsOverrides EnterServicePeriodAsOfDate(DateTime value) => EnterServicePeriodAsOfDate(DiabloHelper.Date(value));

        public GrantDetailsOverrides EnterServicePeriodStart(string value)
        {
            spoBegin.Set(value);
            return this;
        }
        public GrantDetailsOverrides EnterServicePeriodStart(DateTime value) => EnterServicePeriodStart(DiabloHelper.Date(value));
        public bool ServicePeriodStartEnabled => spoBegin.IsEnabled();

        public GrantDetailsOverrides EnterServicePeriodEnd(string value)
        {
            spoEnd.Set(value);
            return this;
        }
        public GrantDetailsOverrides EnterServicePeriodEnd(DateTime value) => EnterServicePeriodEnd(DiabloHelper.Date(value));

        public GrantDetailsOverrides CheckRecognize(bool recognize)
        {
            if (recognize)
                new CheckboxElement(recogStraightline).Select();
            else
                new CheckboxElement(recogStraightline).Deselect();
            return this;
        }

        public GrantDetailsOverrides AddServicePeriodOverride()
        {
            addSPOButton.Click();
            return this;
        }

        public GrantDetailsOverrides DeleteServicePeriods()
        {
            deleteServicePeriods.Click();
            return this;
        }

        public GrantDetailsOverrides AddServicePeriodOverride(DateTime asOfDate, DateTime? beginDate, DateTime endDate, bool recognize)
        {
            // Note! If recognize = true, beginDate field became cleared and disabled
            EnterServicePeriodAsOfDate(asOfDate);
            if (beginDate != null)
                EnterServicePeriodStart(beginDate.Value);
            EnterServicePeriodEnd(endDate);
            CheckRecognize(recognize);
            return AddServicePeriodOverride();
        }
    }
}
