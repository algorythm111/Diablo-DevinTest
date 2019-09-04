using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class EsppValuationAssumptions : BaseEmPage<EsppValuationAssumptions>
    {
        private const string PATH = "/em/Settings/Accounting/Index";
        private const string FRAGMENT = "/ValuationAssumptions";

        public static class VolatilityRateGridColumn
        {
            public static readonly string EffectiveDate = "Effective Date";
            public static readonly string Security = "Security";
            public static readonly string Plan = "Plan";
            public static readonly string OfferingPeriod = "Offering Period";
            public static readonly string PurchasePeriod = "Purchase Period";
            public static readonly string VolatilityRate = "Volatility Rate";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.toggleAll()']")]
        private IWebElement toggleAll;

        [FindsBy(How = How.CssSelector, Using = "[selected='ctrl.selectedEsppVolatilities'] .ui-grid-contents-wrapper")]
        private IWebElement volatilityRateGrid;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.volatilityRateForm'] #volatilityDate[ng-model='vm.dateModel']")]
        private IWebElement volatilityDate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.volatilityRateForm'] #esppSecurityList[name='name'][ng-model='ctrl.volatilityRate.securityId']")]
        private IWebElement volatilitySecurityList;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.volatilityRateForm'] #esppPlanList[name='name'][ng-model='ctrl.volatilityRate.esppPlanId']")]
        private IWebElement volatilityPlanList;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.volatilityRateForm'] #esppOfferingPeriodList[name='name'][ng-model='ctrl.volatilityRate.offeringPeriodId']")]
        private IWebElement volatilityOfferingPeriodList;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.volatilityRateForm'] #esppPurchasePeriodList[name='name'][ng-model='ctrl.volatilityRate.purchasePeriodId']")]
        private IWebElement volatilityPurchasePeriodList;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.volatilityRateForm'] #volatilityRate[name='volatilityRate'][ng-model='ctrl.volatilityRate.volatilityRate']")]
        private IWebElement volatilityRate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.volatilityRateForm'] [ng-click='ctrl.createVolatilityRate()']")]
        private IWebElement createVolatilityRate;
        [FindsBy(How = How.CssSelector, Using = "[ng-form='forms.volatilityRateForm'] [ng-click='ctrl.deleteSelected()']")]
        private IWebElement deleteSelectedVolatilityRates;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid VolatilityRateGrid { get; }

        public DateTime VolatilityDate => GetDate(volatilityDate);
        public EsppValuationAssumptions EnterVolatilityDate(DateTime value) => EnterDate(volatilityDate, value);
        public string VolatilitySecurity => volatilitySecurityList.Value();
        public EsppValuationAssumptions SelectVolatilitySecurity(string value)
        {
            EnterValue(volatilitySecurityList, value);
            driver.WaitForDiabloSpinner();
            return this;
        }
        public string VolatilityPlan => volatilityPlanList.Value();
        public EsppValuationAssumptions SelectVolatilityPlan(string value)
        {
            EnterValue(volatilityPlanList, value);
            driver.WaitForDiabloSpinner();
            return this;
        }
        public string VolatilityOfferingPeriod => volatilityOfferingPeriodList.Value();
        public EsppValuationAssumptions SelectVolatilityOfferingPeriodByNumber(string number)
        {
            var enrollmentPeriodSelect = new SelectElement(volatilityOfferingPeriodList);
            var itemText = enrollmentPeriodSelect.Options.Select(x => x.Text).First(x => x.StartsWith(number + " ("));
            volatilityOfferingPeriodList.Set(itemText);
            driver.WaitForDiabloSpinner();
            return this;
        }
        public EsppValuationAssumptions SelectVolatilityOfferingPeriodById(int id)
        {
            volatilityOfferingPeriodList.SetValue(id.ToString());
            driver.WaitForDiabloSpinner();
            return this;
        }
        public string VolatilityPurchasePeriod => volatilityPurchasePeriodList.Value();
        public EsppValuationAssumptions SelectVolatilityPurchasePeriod(string value)
        {
            EnterValue(volatilityPurchasePeriodList, value);
            driver.WaitForDiabloSpinner();
            return this;
        }
        public decimal VolatilityRate => GetDecimal(volatilityRate);
        public EsppValuationAssumptions EnterVolatilityRate(decimal value) => EnterDecimal(volatilityRate, value);

        public IReadOnlyList<string> VolatilitySecurities => volatilitySecurityList.Values();
        public IReadOnlyList<string> VolatilityPlans => volatilityPlanList.Values();
        public IReadOnlyList<string> VolatilityOfferingPeriods => volatilityOfferingPeriodList.Values();
        public IReadOnlyList<string> VolatilityPurchasePeriods => volatilityPurchasePeriodList.Values();

        public IList<VolatilityRateRow> VolatilityRateRows => VolatilityRateGrid.GetRows((h, e) => new VolatilityRateRow(h, e));

        public EsppValuationAssumptions(IWebDriver driver)
            : this(driver, null) { }

        public EsppValuationAssumptions(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;

            VolatilityRateGrid = new UiGrid(driver, volatilityRateGrid);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[EsppValuationAssumptions] Spinner is displayed";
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
            VolatilityRateGrid.Load();
        }

        public EsppValuationAssumptions ToggleAll()
        {
            driver.ScrollToTop();
            toggleAll.Click();
            new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d => EvaluateLoadedStatus());
            return this;
        }

        public EsppValuationAssumptions ExpandAll()
        {
            if (toggleAll.Text.Equals("Expand All"))
            {
                ToggleAll();
            }
            return this;
        }

        public Alert AddNewVolatilityRate()
        {
            Alert.CloseAll(driver);
            createVolatilityRate.Click();

            Alert.WaitSpinning(driver);
            return new Alert(driver).ExpectingSuccess().Load();
        }


        public void ClickDeleteSelectedVolatilityRates()
        {
            deleteSelectedVolatilityRates.Click();
        }

        public Alert DeleteSelectedVolatilityRatesAndConfirm()
        {
            Alert.CloseAll(driver);
            ClickDeleteSelectedVolatilityRates();

            new ConfirmDialog(driver).Load().Ok();
            return new Alert(driver).ExpectingSuccess().Load();
        }

        public class VolatilityRateRow : UiGrid.UiGridRow
        {
            public DateTime? EffectiveDate => Cell("Effective Date").AsDate;
            public string Security => Cell("Security").AsString;
            public string Plan => Cell("Plan").AsString;
            public string OfferingPeriod => Cell("Offering Period").AsString;
            public string PurchasePeriod => Cell("Purchase Period").AsString;
            public decimal? VolatilityRate => Cell("Volatility Rate").AsDecimal;

            public VolatilityRateRow(IEnumerable<string> headers, IWebElement element)
                : base(headers, element) { }
        }
    }
}
