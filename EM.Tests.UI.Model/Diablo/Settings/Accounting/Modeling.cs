using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class Modeling : SlowLoadableComponentEx<Modeling>
    {
        const string PATH = "/em/Settings/Accounting/Index";
        const string FRAGMENT = "/Modeling";

        readonly ILoadableComponent parentPage;

        public Modeling(IWebDriver driver, ILineWriter output) : this(driver, output, null) { }

        public Modeling(IWebDriver driver, ILineWriter output, ILoadableComponent parentPage) :
            base(driver, output, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            PageFactory.InitElements(driver, this);
        }

        protected override bool EvaluateLoadedStatus()
        {
            output.WriteLine("Current URL: " + driver.Url);

            if (!driver.CurrentPathEqualsTo(PATH))
            {
                UnableToLoadMessage = "[Modeling] Invalid path";
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "[Modeling] Invalid fragment";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[Modeling] Spinner is displayed";
                return false;
            }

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

#pragma warning disable 649
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.viewReport()']")]
        IWebElement processCalculation;
#pragma warning restore 649
        public Modeling ProcessCalculationClick() // This click returns new window. Please fix when will work with it
        {
            processCalculation.ClickOnceReady();
            return this;
        }
        /*
         * Fair Value - top part of fields
         */
#pragma warning disable 649
        [FindsBy(How = How.Id)]
        IWebElement dateRange;
        [FindsBy(How = How.Id)]
        IWebElement exercisePrice;
        [FindsBy(How = How.Id)]
        IWebElement volatilityRate;
        [FindsBy(How = How.Id)]
        IWebElement marketPrice;
        [FindsBy(How = How.Id)]
        IWebElement dividendRate;
        [FindsBy(How = How.Id)]
        IWebElement fairValueShare;
        [FindsBy(How = How.Id)]
        IWebElement pricingTerm;
        [FindsBy(How = How.Id)]
        IWebElement riskFreeRate;
        [FindsBy(How = How.CssSelector, Using = "#computedFairValue[value='C']")]
        IWebElement computedFairValue;
        [FindsBy(How = How.CssSelector, Using = "#computedFairValue[value='M']")]
        IWebElement enterFairValue;
#pragma warning restore 649
        public bool ComputedFairValue
        {
            get { return computedFairValue.Selected; }
            set { if (value) new RadioButton(computedFairValue).Select(); }
        }
        public bool EnterFairValue
        {
            get { return enterFairValue.Selected; }
            set { if (value) new RadioButton(enterFairValue).Select(); }
        }
        public string MonthlyQuarterlyYearly
        {
            get { return new SelectElement(dateRange).SelectedOption.Value(); }
            set { new SelectElement(dateRange).SelectByText(value); }
        }
        public string RiskFreeRate
        {
            get { return riskFreeRate.Value(); }
            set { riskFreeRate.ClearAndSendKey(value); }
        }
        public string PricingTerm
        {
            get { return pricingTerm.Value(); }
            set { pricingTerm.ClearAndSendKey(value); }
        }
        public string FairValueShare
        {
            get { return fairValueShare.Value(); }
            set { fairValueShare.ClearAndSendKey(value); }
        }
        public string DividendRate
        {
            get { return dividendRate.Value(); }
            set { dividendRate.ClearAndSendKey(value); }
        }
        public string MarketPrice
        {
            get { return marketPrice.Value(); }
            set { marketPrice.ClearAndSendKey(value); }
        }
        public string VolatilityRate
        {
            get { return volatilityRate.Value(); }
            set { volatilityRate.ClearAndSendKey(value); }
        }
        public string ExercisePrice
        {
            get { return exercisePrice.Value(); }
            set { exercisePrice.ClearAndSendKey(value); }
        }
        /*
         * Expense Params
         */
#pragma warning disable 649
        [FindsBy(How = How.Id)]
        IWebElement compounded;
        [FindsBy(How = How.Id)]
        IWebElement hyperbolic;
        [FindsBy(How = How.Id)]
        IWebElement forfeitureRate;
        [FindsBy(How = How.Id)]
        IWebElement forfeitureRate1;
        [FindsBy(How = How.Id)]
        IWebElement grantDate;
        [FindsBy(How = How.Id)]
        IWebElement effectiveDate;
        [FindsBy(How = How.Id)]
        IWebElement effectiveDate1;
        [FindsBy(How = How.Id)]
        IWebElement sharesGranted;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addTranche()']")]
        IWebElement addTranche;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addTranche()']")]
        IList<IWebElement> tranches;
#pragma warning restore 649

        public bool Compounded
        {
            get { return compounded.Selected; }
            set { if (value) new RadioButton(compounded).Select(); }
        }
        public bool Hyperbolic
        {
            get { return hyperbolic.Selected; }
            set { if (value) new RadioButton(hyperbolic).Select(); }
        }
        public string ForfeitureRate1
        {
            get { return forfeitureRate.Value(); }
            set { forfeitureRate.ClearAndSendKey(value); }
        }
        public string ForfeitureRate2
        {
            get { return forfeitureRate1.Value(); }
            set { forfeitureRate1.ClearAndSendKey(value); }
        }
        public string EffectiveDate1
        {
            get { return effectiveDate.Value(); }
            set { effectiveDate.ClearAndSendKey(value); }
        }
        public string EffectiveDate2
        {
            get { return effectiveDate1.Value(); }
            set { effectiveDate1.ClearAndSendKey(value); }
        }
        public string GrantDate
        {
            get { return grantDate.Value(); }
            set { grantDate.ClearAndSendKey(value); }
        }
        public string SharesGranted
        {
            get { return sharesGranted.Value(); }
            set { sharesGranted.ClearAndSendKey(value); }
        }

        public Modeling AddTrancheClick()
        {
            addTranche.ClickOnceReady();
            return this;
        }

        /*
         * Work with tranches
         */
        public List<Tranche> Tranches => tranches.Select(e => new Tranche(e, driver, output)).ToList();

        public class Tranche
        {
            IWebDriver driver;
            IWebElement container;
            ILineWriter output;

#pragma warning disable 649
            [FindsBy(How = How.CssSelector, Using = "[ng-model='tranche.sharesVested']")]
            IWebElement sharesVested;
            [FindsBy(How = How.Id)]
            IWebElement dateVested;
            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteTranche($index)']")]
            IWebElement deleteTranche;
#pragma warning restore 649

            public Tranche(IWebElement container, IWebDriver driver, ILineWriter output)
            {
                PageFactory.InitElements(container, this);
                this.container = container;
                this.driver = driver;
                this.output = output;
            }

            public string SharesVested
            {
                get { return sharesVested.Value(); }
                set { sharesVested.ClearAndSendKey(value); }
            }

            public string DateVested
            {
                get { return dateVested.Value(); }
                set { dateVested.ClearAndSendKey(value); }
            }

            public void DeleteClick()
            {
                deleteTranche.ClickOnceReady();
            }

            public bool DeleteClickEnabled()
            {
                return deleteTranche.IsEnabled();
            }
        }
    }
}
