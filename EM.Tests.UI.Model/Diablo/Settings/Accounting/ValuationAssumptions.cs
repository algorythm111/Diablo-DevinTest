using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.Extensions;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class ValuationAssumptions : BaseEmPage<ValuationAssumptions>
    {
        private const string PATH = "/em/Settings/Accounting/Index";
        private const string FRAGMENT = "/ValuationAssumptions";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.toggleAll()']")]
        private IWebElement toggleAll;

        [FindsBy(How = How.ClassName, Using = "in-add")]
        [FindsBy(How = How.ClassName, Using = "in-add-active")]
        [FindsBy(How = How.ClassName, Using = "in-remove")]
        [FindsBy(How = How.ClassName, Using = "in-remove-active")]
        private IWebElement inAddRemoveActive;


        // Expected Term
        [FindsBy(How = How.Id)]
        private IWebElement experienceGroup;

        [FindsBy(How = How.Id)]
        private IWebElement expectedTermAsOfDate;

        [FindsBy(How = How.Id)]
        private IWebElement vestingPeriods;

        [FindsBy(How = How.Id)]
        private IWebElement expectedTerm;

        [FindsBy(How = How.Id)]
        private IWebElement daysAfterVest;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.createExpectedTerm()']")]
        private IWebElement createExpectedTerm;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.expectedTermForm'] [ng-click='ctrl.deleteSelected()']")]
        private IWebElement deleteSelectedExpectedTerm;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.expectedTermForm'] .ui-grid-contents-wrapper")]
        private IWebElement expectedTermGrid;


        // Dividend Yield


        [FindsBy(How = How.CssSelector, Using = "[date-model='ctrl.dividendRate.asOfDate'] #asOfDate")]
        private IWebElement dividendRateAsOfDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.dividendRate.securityId']")]
        private IWebElement dividendRateSecurity;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.dividendRate.rate']")]
        private IWebElement dividendRate;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.createDividendRate()']")]
        private IWebElement createDividendRate;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.dividendRatesForm'] [ng-click='ctrl.deleteSelected()']")]
        private IWebElement deleteSelectedDividendRate;


        // Volatility Rates
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.createVolatilityRate()']")]
        private IWebElement createVolatilityRate;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.volatilityRateForm'] [ng-click='ctrl.deleteSelected()']")]
        private IWebElement deleteSelectedVolatilityRate;

        [FindsBy(How = How.Id, Using = "effectiveDate")]
        private IWebElement volatilityRateEffectiveDate;

        [FindsBy(How = How.Id, Using = "expectedTermYears")]
        private IWebElement volatilityRateExpectedTerm;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.volatilityRate.rate']")]
        private IWebElement volatilityRatePercentage;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.volatilityRate.securityId']")]
        private IWebElement volatilityRateSecurity;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.volatilityRate.statisticalVolatilityRate']")]
        private IWebElement volatilityStatisticalPercentage;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.openCalculationModal()']")]
        private IWebElement volatilityOpenCalculationButton;

        [FindsBy(How = How.CssSelector, Using = "[selected='ctrl.selectedVolatilities'] .ui-grid-contents-wrapper")]
        private IWebElement volatilityRateGrid;


        // Peer Group Profile
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.peerGroupProfile.stockExchange']")]
        private IWebElement stockExchange;
        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.peerGroupProfile.tickerSymbol']")]
        private IWebElement tickerSymbol;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addPeerGroupProfileTicker()']")]
        private IWebElement addPeerGroupProfileTicker;
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteSelectedTickers()']")]
        private IWebElement deleteSelectedTickers;

        [FindsBy(How = How.CssSelector, Using = "accounting-list[options='ctrl.peerGroupProfileGridOptions'] .ui-grid-contents-wrapper")]
        private IWebElement peerGroupProfileGrid;


        // Peer Group Volatility Rate
        [FindsBy(How = How.Id, Using = "peerGroupVolatility.asOfDate")]
        private IWebElement pgvAsOfDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.peerGroupVolatility.lookbackYears']")]
        private IWebElement pgvLookbackYears;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.peerGroupVolatility.frequency']")]
        private IWebElement pgvFrequency;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addPeerGroupVolatility()']")]
        private IWebElement pgvAddButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.peerGroupVolatilityForm'] [ng-click='ctrl.deleteSelectedVolCalculations()']")]
        private IWebElement pgvDeleteButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.peerGroupVolatilityForm'] .ui-grid-contents-wrapper")]
        private IWebElement pgvGrid;

        // Panels
        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.expectedTermForm']")]
        private IWebElement expectedTermForm;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.dividendRatesForm']")]
        private IWebElement dividendRatesForm;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.volatilityRateForm']")]
        private IWebElement volatilityRateForm;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.peerGroupProfileForm']")]
        private IWebElement peerGroupProfileForm;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.peerGroupVolatilityForm']")]
        private IWebElement peerGroupVolatilityForm;

#pragma warning restore 649
        #endregion

        public UiGrid VolatilityRateGrid { get; }
        public UiGrid PeerGroupProfileGrid { get; }
        public UiGrid ExpectedTermGrid { get; }
        public UiGrid PeerGroupVolatilityRateGrid { get; }

        public string VolatilityStatisticalPercentage => volatilityStatisticalPercentage.Value();

        private readonly ILoadableComponent parentPage;

        public ValuationAssumptions(IWebDriver driver) : this(driver, null) { }

        public ValuationAssumptions(IWebDriver driver, ILoadableComponent parentPage) :
            base(driver)
        {
            this.parentPage = parentPage;

            VolatilityRateGrid = new UiGrid(driver, volatilityRateGrid);
            PeerGroupProfileGrid = new UiGrid(driver, peerGroupProfileGrid);
            ExpectedTermGrid = new UiGrid(driver, expectedTermGrid);
            PeerGroupVolatilityRateGrid = new UiGrid(driver, pgvGrid);
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(toggleAll);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ValuationAssumptions] Spinner is displayed";
                return false;
            }

            if (inAddRemoveActive.IsDisplayed())
            {
                UnableToLoadMessage = "[ValuationAssumptions] inAddRemoveActive is displayed";
                return false;
            }

            driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(30));

            if (!AreAccountingOptionsObjectsLoaded())
            {
                UnableToLoadMessage = "[ValuationAssumptions] accountingOptions objects are not loaded";
                return false;
            }

            System.Threading.Thread.Sleep(2000);

            // Dismiss the "Interactive Reporting Down" modal dialog.
            //driver.DismissPendoMessages();

            return true;
        }

        private bool AreAccountingOptionsObjectsLoaded()
        {
            var script = @"
                try {
                    var scopeExpectedTerm = $('.card[is-open=""ctrl.expectedTermSection.open""] [ng-controller]').scope();
                    var scopeDividend = $('.card[is-open=""ctrl.dividendSection.open""] [ng-controller]').scope();
                    var scopeVolatilities = $('.card[is-open=""ctrl.volatilitiesSection.open""] [ng-controller]').scope();
                    
                    scopeExpectedTerm.$apply();
                    scopeDividend.$apply();
                    scopeVolatilities.$apply();

                    var areAllControlsInitialized = 
                        scopeExpectedTerm.ctrl.isInitialized &&
                        scopeDividend.ctrl.isInitialized &&
                        scopeVolatilities.ctrl.isInitialized &&
                        'securities' in scopeExpectedTerm.ctrl.accountingOptions &&
                        'securities' in scopeDividend.ctrl.accountingOptions &&
                        'securities' in scopeVolatilities.ctrl.accountingOptions;

                    var userProfile = JSON.parse(localStorage.getItem('ngStorage-userProfileLocal'));

                    if(userProfile.enablePGV) {
                        var scopePeerGroup = $('.card[is-open=""ctrl.peerGroupProfile.open""] [ng-controller]').scope();
                        var scopePvg = $('.card[is-open=""ctrl.pgvSection.open""] [ng-controller]').scope();

                        scopePeerGroup.$apply();
                        scopePvg.$apply();

                        areAllControlsInitialized = areAllControlsInitialized &&
                            scopePeerGroup.ctrl.isInitialized &&
                            scopePvg.ctrl.isInitialized &&
                            'securities' in scopePeerGroup.ctrl.accountingOptions &&
                            'securities' in scopePvg.ctrl.accountingOptions;
                    }

                    return areAllControlsInitialized;
                }
	            catch(e) {
                    return false;
	            }
            ";

            return driver.ExecuteJavaScript<bool>(script);
        }

        public ValuationAssumptions ToggleAll()
        {
            driver.ScrollToTop(); // added Apr 2, 2018
            toggleAll.Click();
            new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d => EvaluateLoadedStatus());
            return this;
        }

        public ValuationAssumptions ExpandAll()
        {
            if (toggleAll.Text.Equals("Expand All"))
            {
                ToggleAll();
            }
            return this;
        }

        public ValuationAssumptions EnterExpectedTerm(string value)
        {
            expectedTerm.Set(value);
            return this;
        }

        public ValuationAssumptions EnterExpectedTerm(decimal value)
        {
            return EnterExpectedTerm(value.ToString());
        }

        public ValuationAssumptions AddNewExpectedTerm()
        {
            createExpectedTerm.Click();
            new Alert(driver).ExpectingSuccess().Load();

            return new ValuationAssumptions(driver).Load();
        }

        public ValuationAssumptions AddNewExpectedTerm(string experienceGroup, DateTime asOfDate, string vestingPeriods, decimal? expectedTermYears, decimal? daysAfterVest)
        {
            SelectExperienceGroup(experienceGroup);
            EnterExpectedTermAsOfDate(DiabloHelper.Date(asOfDate));
            SelectVestingPeriods(vestingPeriods);
            if (expectedTermYears != null)
                EnterExpectedTerm(expectedTermYears.Value);
            if (daysAfterVest != null)
                EnterDaysAfterVest(daysAfterVest.Value);

            return AddNewExpectedTerm();
        }

        public ValuationAssumptions EnterDaysAfterVest(string value)
        {
            daysAfterVest.Set(value);
            return this;
        }

        public ValuationAssumptions EnterDaysAfterVest(decimal value)
        {
            return EnterDaysAfterVest(value.ToString());
        }

        public ValuationAssumptions SelectVestingPeriods(string value)
        {
            vestingPeriods.Set(value);
            return this;
        }

        public ValuationAssumptions EnterExpectedTermAsOfDate(string value)
        {
            expectedTermAsOfDate.ScrollToCenter();
            expectedTermAsOfDate.Set(value);
            expectedTermAsOfDate.SendKeys(Keys.Tab);
            expectedTermAsOfDate.ScrollToCenter();
            return this;
        }

        public ValuationAssumptions SelectExperienceGroup(string value)
        {
            experienceGroup.Set(value);
            return this;
        }


        public bool AddNewExpectedTermDisplayed => createExpectedTerm.IsDisplayed();
        public bool DeleteSelectedExpectedTermDisplayed => deleteSelectedExpectedTerm.IsDisplayed();
        public bool AddNewDividendYieldDisplayed => createDividendRate.IsDisplayed();
        public bool DeleteSelectedDividendYieldDisplayed => deleteSelectedDividendRate.IsDisplayed();
        public bool AddNewVolatilityRateDisplayed => createVolatilityRate.IsDisplayed();
        public bool DeleteSelectedVolatilityRateDisplayed => deleteSelectedVolatilityRate.IsDisplayed();
        public bool AddPeerGroupProfileTickerDisplayed => addPeerGroupProfileTicker.IsDisplayed();
        public bool DeleteSelectedTickersDisplayed => deleteSelectedTickers.IsDisplayed();
        public bool CalculateAddPeerGroupVolatilityDisplayed => pgvAddButton.IsDisplayed();
        public bool DeleteSelectedPeerGroupVolatilityDisplayed => pgvDeleteButton.IsDisplayed();

        public bool ExpectedTermFormDisplayed => expectedTermForm.IsDisplayed();
        public bool DividendRatesFormDisplayed => dividendRatesForm.IsDisplayed();
        public bool VolatilityRateFormDisplayed => volatilityRateForm.IsDisplayed();
        public bool PeerGroupProfileFormDisplayed => peerGroupProfileForm.IsDisplayed();
        public bool PeerGroupVolatilityFormDisplayed => peerGroupVolatilityForm.IsDisplayed();

        public string Ticker { get { return tickerSymbol.Value(); } set { tickerSymbol.Set(value); } }

        public ValuationAssumptions EnterTickerSymbol(string value)
        {
            tickerSymbol.Set(value);

            new WebDriverWait(driver, TimeSpan.FromSeconds(15))
                .Until(d => new SelectElement(stockExchange).Options.Count > 0);

            return this;
        }

        public ValuationAssumptions SelectStockExchange(string value)
        {
            stockExchange.Set(value);
            return this;
        }

        public void ClickAddNewExpectedTerm()
        {
            createExpectedTerm.Click();
        }

        public void ClickDeleteSelectedExpectedTerm()
        {
            deleteSelectedExpectedTerm.Click();
        }

        public ConfirmDialog DeleteSelectedExpectedTerm()
        {
            ClickDeleteSelectedExpectedTerm();
            return new ConfirmDialog(driver).Load();
        }

        public ValuationAssumptions DeleteSelectedExpectedTermAndConfirm()
        {
            DeleteSelectedExpectedTerm().Ok();
            return new ValuationAssumptions(driver).Load();
        }

        public ValuationAssumptions EnterDividendYieldEffectiveDate(string value)
        {
            // Bug 36173
            dividendRateAsOfDate.ScrollToCenter();
            dividendRateAsOfDate.Set(value);
            dividendRateAsOfDate.SendKeys(Keys.Tab);
            dividendRateAsOfDate.ScrollToCenter();
            return this;
        }

        public ValuationAssumptions EnterDividendYieldEffectiveDate(DateTime value)
        {
            return EnterDividendYieldEffectiveDate(DiabloHelper.Date(value));
        }

        public void SelectDividendYieldSecurity(string value)
        {
            dividendRateSecurity.Set(value);
        }

        public void EnterDividendYieldRate(decimal value)
        {
            dividendRate.Set(value.ToString());
        }

        public void AddNewDividendYield()
        {
            createDividendRate.Click();
            new Alert(driver).ExpectingSuccess().Load().Close();
            driver.WaitForDiabloSpinner();
        }

        public void DeleteSelectedDividendYield()
        {
            deleteSelectedDividendRate.Click();
        }

        public void AddNewVolatilityRate()
        {
            createVolatilityRate.Click();
            new Alert(driver).ExpectingSuccess().Load().Close();
            driver.WaitForDiabloSpinner();
        }

        public void ClickDeleteSelectedVolatilityRate()
        {
            deleteSelectedVolatilityRate.Click();
        }

        public void DeleteSelectedVolatilityRate()
        {
            deleteSelectedVolatilityRate.Click();
            new ConfirmDialog(driver).Load().Ok();
        }

        public ValuationAssumptions EnterVolatilityRateEffectiveDate(string value)
        {
            // Bug 36173
            volatilityRateEffectiveDate.ScrollToCenter();
            volatilityRateEffectiveDate.Set(value);
            volatilityRateEffectiveDate.SendKeys(Keys.Tab);
            volatilityRateEffectiveDate.ScrollToCenter();
            return this;
        }

        public ValuationAssumptions EnterVolatilityRateEffectiveDate(DateTime value)
        {
            return EnterVolatilityRateEffectiveDate(DiabloHelper.Date(value));
        }

        public ValuationAssumptions EnterVolatilityRateExpectedTerm(string value)
        {
            volatilityRateExpectedTerm.Set(value);
            return this;
        }

        public ValuationAssumptions EnterVolatilityRatePercentage(string value)
        {
            volatilityRatePercentage.Set(value);
            return this;
        }

        public ValuationAssumptions EnterVolatilityRateSecurity(string value)
        {
            volatilityRateSecurity.Set(value);
            return this;
        }

        public StatisticalVolatilityCalculationDialog OpenVolatilityCalculation()
        {
            volatilityOpenCalculationButton.Click();
            StatisticalVolatilityCalculationDialog dialog = new StatisticalVolatilityCalculationDialog(driver, this);
            return dialog.Load();
        }

        public void ClickAddPeerGroupProfileTicker()
        {
            addPeerGroupProfileTicker.Click();
        }

        public ValuationAssumptions AddPeerGroupProfileTicker()
        {
            addPeerGroupProfileTicker.Click();
            Alert.WaitSpinning(driver);
            new Alert(driver).ExpectingSuccess().Load();
            driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(15));
            driver.WaitForDiabloSpinner();
            return this;
        }

        public ValuationAssumptions AddPeerGroupProfileTicker(string ticker, string exchange)
        {
            EnterTickerSymbol(ticker);
            SelectStockExchange(exchange);
            return AddPeerGroupProfileTicker();
        }

        public ValuationAssumptions AddPeerGroupProfileTickerAndSetWeightingPercent(string ticker, string exchange, decimal weightingPercent)
        {
            EnterTickerSymbol(ticker);
            SelectStockExchange(exchange);
            AddPeerGroupProfileTicker();
            int rowIndex = PeerGroupProfileGrid.IndexOf(row => row[PeerGroupProfileGridColumn.Ticker] == ticker
                /*&& row[PeerGroupProfileGridColumn.StockExchange] == exchange*/);
            SetPeerGroupProfileWeightingPercent(rowIndex, weightingPercent);
            return this;
        }

        public Alert AddPeerGroupProfileTickerExpectingError()
        {
            addPeerGroupProfileTicker.Click();
            return new Alert(driver).ExpectingError().Load();
        }

        public void ClickDeleteSelectedTickers()
        {
            deleteSelectedTickers.Click();
        }

        public ConfirmDialog DeleteSelectedTickers()
        {
            ClickDeleteSelectedTickers();
            return new ConfirmDialog(driver).Load();
        }

        public ValuationAssumptions DeleteSelectedTickersAndConfirm()
        {
            DeleteSelectedTickers().Ok();
            // new Alert(driver).ExpectingSucccess().Load();
            driver.WaitForDiabloSpinner();
            driver.WaitForPendingRequestsAndDigestCycle();
            return this;
        }

        public decimal GetPeerGroupProfileWeightingPercent(int index)
        {
            int columnIndex = PeerGroupProfileGrid.ColumnIndex(PeerGroupProfileGridColumn.WeightingPercent);
            return decimal.Parse(PeerGroupProfileGrid.GetEditableGridCellValue(index, columnIndex));
        }

        public ValuationAssumptions SetPeerGroupProfileWeightingPercent(int index, decimal value)
        {
            PeerGroupProfileGrid.ClickRow(index);
            new PeerGroupProfileModal(driver).Load().EnterTickerWeightingPercent(value).Save();
            PeerGroupProfileGrid.LogRowData();
            driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(15));
            PeerGroupProfileGrid.LogRowData();
            return this;
        }

        public ValuationAssumptions EnterPeerGroupVolatilityAsOfDate(string value)
        {
            // Bug 36173
            pgvAsOfDate.ScrollToCenter();
            pgvAsOfDate.Set(value);
            pgvAsOfDate.SendKeys(Keys.Tab);
            pgvAsOfDate.ScrollToCenter();
            return this;
        }

        public ValuationAssumptions EnterPeerGroupVolatilityAsOfDate(DateTime value)
        {
            return EnterPeerGroupVolatilityAsOfDate(DiabloHelper.Date(value));
        }

        public ValuationAssumptions EnterPeerGroupVolatilityLookbackYears(string value)
        {
            pgvLookbackYears.Set(value);
            return this;
        }

        public ValuationAssumptions EnterPeerGroupVolatilityLookbackYears(decimal value)
        {
            return EnterPeerGroupVolatilityLookbackYears(value.ToString());
        }

        public ValuationAssumptions SelectPeerGroupVolatilityFrequency(string value)
        {
            pgvFrequency.Set(value);
            return this;
        }

        public void ClickCalculateAddPeerGroupVolatility()
        {
            pgvAddButton.Click();
        }

        public void AddPeerGroupVolatility()
        {
            ClickCalculateAddPeerGroupVolatility();
            driver.WaitForDiabloSpinner();
            new Alert(driver).ExpectingSuccess().Load();
            driver.WaitForPendingRequestsAndDigestCycle(TimeSpan.FromSeconds(30));
        }

        public void ClickDeleteSelectedPeerGroupVolatility()
        {
            pgvDeleteButton.Click();
        }

        public void DeleteSelectedPeerGroupVolatility()
        {
            ClickDeleteSelectedPeerGroupVolatility();
            new ConfirmDialog(driver).Load().Ok();
            new WebDriverWait(driver, TimeSpan.FromSeconds(10))
            {
                Message = "DeleteSelectedPeerGroupVolatility: alert is spinning"
            }.Until(d => !new Alert(d).IsSpinning);
        }

        public PeerGroupVolatilityModal OpenPeerGroupVolatilityRateCalculation(int index)
        {
            PeerGroupVolatilityRateGrid.Load().ClickRow(index);
            return new PeerGroupVolatilityModal(driver).Load();
        }

        public static class PeerGroupVolatilityRateGridColumn
        {
            public static readonly string CalculationStartDate = "Calculation Start Date";
            public static readonly string CalculationEndDate = "Calculation End Date";
            public static readonly string DurationYears = "Duration Years";
            public static readonly string Frequency = "Frequency";
            public static readonly string WeightedAverageVolatility = "Weighted Average Volatility";
        }

        public static class PeerGroupProfileGridColumn
        {
            public static readonly string Number = "Number";
            public static readonly string Ticker = "Ticker";
            public static readonly string CompanyName = "Company Name";
            public static readonly string StockExchange = "Stock Exchange";
            public static readonly string WeightingPercent = "Weighting Percent";
        }

        public static class ExpectedTermGridColumn
        {
            public static readonly string ExperienceGroup = "Experience Group";
            public static readonly string VestingPeriod = "Vesting Period";
            public static readonly string ExpectedTerm = "Expected Term";
            public static readonly string DaysAfterVest = "Days After Vest";
            public static readonly string EffectiveDate = "Effective Date";
        }
    }
}
