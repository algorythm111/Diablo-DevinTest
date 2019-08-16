using System;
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

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteSelected()']")]
        private IWebElement deleteSelected;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid VolatilityRateGrid { get; }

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

        public void ClickDeleteSelectedVolatilityRates()
        {
            deleteSelected.Click();
        }

        public Alert DeleteSelectedVolatilityRatesAndConfirm()
        {
            Alert.CloseAll(driver);
            ClickDeleteSelectedVolatilityRates();

            new ConfirmDialog(driver).Load().Ok();
            return new Alert(driver).ExpectingSuccess().Load();
        }
    }
}
