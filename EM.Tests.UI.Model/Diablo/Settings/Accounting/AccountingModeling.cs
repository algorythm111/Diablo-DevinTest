using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class AccountingModeling : BaseEmPage<AccountingModeling>
    {
        private const string PATH = "/em/Settings/Accounting/Index";
        private const string FRAGMENT = "/Modeling";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.viewReport()']")]
        private IWebElement processCalculation;

        // Fair Value
        [FindsBy(How = How.Id)]
        private IWebElement dateRange;

        [FindsBy(How = How.Id)]
        private IWebElement exercisePrice;

        [FindsBy(How = How.Id)]
        private IWebElement volatilityRate;

        [FindsBy(How = How.Id)]
        private IWebElement marketPrice;

        [FindsBy(How = How.Id)]
        private IWebElement dividendRate;

        [FindsBy(How = How.Id)]
        private IWebElement fairValueShare;

        [FindsBy(How = How.Id)]
        private IWebElement pricingTerm;

        [FindsBy(How = How.Id)]
        private IWebElement riskFreeRate;

        [FindsBy(How = How.CssSelector, Using = "#computedFairValue[value='C']")]
        private IWebElement computedFairValue;

        [FindsBy(How = How.CssSelector, Using = "#computedFairValue[value='M']")]
        private IWebElement enterFairValue;

        // Expense Parameters
        [FindsBy(How = How.Id)]
        private IWebElement compounded;

        [FindsBy(How = How.Id)]
        private IWebElement hyperbolic;

        [FindsBy(How = How.Id)]
        private IWebElement forfeitureRate;

        [FindsBy(How = How.Id)]
        private IWebElement forfeitureRate1;

        [FindsBy(How = How.Id)]
        private IWebElement grantDate;

        [FindsBy(How = How.Id)]
        private IWebElement effectiveDate;

        [FindsBy(How = How.Id)]
        private IWebElement effectiveDate1;

        [FindsBy(How = How.Id)]
        private IWebElement sharesGranted;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addTranche()']")]
        private IWebElement addTranche;

        [FindsBy(How = How.CssSelector, Using = "[ng-repeat='tranche in ctrl.expenseModel.vestingScheduleTranches']")]
        private IList<IWebElement> tranches;

#pragma warning restore 649
        #endregion


        private readonly ILoadableComponent parentPage;

        public AccountingModeling(IWebDriver driver) : this(driver, null) { }

        public AccountingModeling(IWebDriver driver, ILoadableComponent parentPage) :
            base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(dateRange);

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

        public string DateRange => dateRange.Value();
        public string FairValueShare => fairValueShare.Value();
        public string ExercisePrice => exercisePrice.Value();
        public string MarketPrice => marketPrice.Value();
        public string PricingTerm => pricingTerm.Value();
        public string VolatilityRate => volatilityRate.Value();
        public string DividendRate => dividendRate.Value();
        public string RiskFreeRate => riskFreeRate.Value();
        private string ComputedFairValue => computedFairValue.Value();
        private string EnterFairValue => enterFairValue.Value();

        // Expense Parameters
        private string Compounded => compounded.Value();
        private string Hyperbolic => hyperbolic.Value();
        public string GrantDate => grantDate.Value();
        public string SharesGranted => sharesGranted.Value();
        public string ForfeitureRate => forfeitureRate.Value();
        public string EffectiveDate => effectiveDate.Value();
        public string ForfeitureRate1 => forfeitureRate1.Value();
        public string EffectiveDate1 => effectiveDate1.Value();

        private void ClickProcessCalculation()
        {
            processCalculation.ScrollToCenter().Click();
        }

        public ReportsLauncher ProcessCalculation()
        {
            return ReportsLauncher.Launch(driver, ClickProcessCalculation);
        }

        // Fair Value
        public AccountingModeling SelectDateRange(string value)
        {
            dateRange.Set(value);
            return this;
        }

        public AccountingModeling EnterExercisePrice(string value)
        {
            exercisePrice.Set(value);
            return this;
        }

        public AccountingModeling EnterMarketPrice(string value)
        {
            marketPrice.Set(value);
            return this;
        }

        public AccountingModeling EnterPricingTerm(string value)
        {
            pricingTerm.Set(value);
            return this;
        }

        public AccountingModeling EnterVolatilityRate(string value)
        {
            volatilityRate.Set(value);
            return this;
        }

        public AccountingModeling EnterDividendRate(string value)
        {
            dividendRate.Set(value);
            return this;
        }

        public AccountingModeling EnterRiskFreeRate(string value)
        {
            riskFreeRate.Set(value);
            return this;
        }

        // Expense Parameters
        public AccountingModeling EnterGrantDate(string value)
        {
            grantDate.Set(value);
            return this;
        }

        public AccountingModeling EnterSharesGranted(string value)
        {
            sharesGranted.Set(value);
            return this;
        }

        public AccountingModeling EnterSharesGranted(decimal value)
        {
            return EnterSharesGranted(value.ToString());
        }

        public AccountingModeling EnterForfeitureRate(string value)
        {
            forfeitureRate.Set(value);
            return this;
        }

        public AccountingModeling EnterEffectiveDate(string value)
        {
            effectiveDate.Set(value);
            return this;
        }
        public AccountingModeling EnterForfeitureRate1(string value)
        {
            forfeitureRate1.Set(value);
            return this;
        }

        public AccountingModeling EnterEffectiveDat1e(string value)
        {
            effectiveDate1.Set(value);
            return this;
        }

        // Vesting Tranches

        public Tranche AddTranche()
        {
            var tranchesCount = Tranches.Count;
            addTranche.Click();
            new WebDriverWait(driver, TimeSpan.FromSeconds(5)).Until(d => Tranches.Count == tranchesCount + 1);
            return Tranches.Last();
        }

        public AccountingModeling AddTranche(decimal sharesVested, DateTime dateVested)
        {
            AddTranche().EnterSharesVested(sharesVested).EnterDateVested(dateVested);
            return this;
        }

        public IReadOnlyList<Tranche> Tranches => tranches.Select(e => new Tranche(e, driver)).ToList().AsReadOnly();

        public class Tranche : BaseComponent
        {
            private readonly IWebDriver driver;
            private readonly IWebElement container;

            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.CssSelector, Using = "[ng-model='tranche.sharesVested']")]
            private IWebElement sharesVested;

            [FindsBy(How = How.Id)]
            private IWebElement dateVested;

            [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteTranche($index)']")]
            private IWebElement deleteTranche;

#pragma warning restore 649
            #endregion

            public Tranche(IWebElement container, IWebDriver driver)
                : base(container)
            {
                this.container = container;
                this.driver = driver;
            }

            public string SharesVested => sharesVested.Value();
            public string DateVested => dateVested.Value();
            public bool DeleteClickEnabled => deleteTranche.IsEnabled();

            public Tranche EnterSharesVested(string value)
            {
                sharesVested.Set(value);
                return this;
            }

            public Tranche EnterSharesVested(decimal value)
            {
                return EnterSharesVested(value.ToString());
            }

            public Tranche EnterDateVested(string value)
            {
                dateVested.Set(value);
                return this;
            }

            public Tranche EnterDateVested(DateTime value)
            {
                return EnterDateVested(DiabloHelper.Date(value));
            }

            private void ClickDeleteTranche()
            {
                deleteTranche.Click();
            }
        }
    }
}
