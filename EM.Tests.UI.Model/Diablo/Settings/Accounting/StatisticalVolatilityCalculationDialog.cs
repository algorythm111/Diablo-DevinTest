using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Data;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class StatisticalVolatilityCalculationDialog : Modal<StatisticalVolatilityCalculationDialog>
    {
        private readonly ILoadableComponent parentPage;

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "body div[role='dialog']")]
        private IWebElement modalBackground;

        [FindsBy(How = How.CssSelector, Using = ".modal-backdrop")]
        private IWebElement modalBackdrop;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='calculationForm']")]
        private IWebElement calculationForm;

        [FindsBy(How = How.CssSelector, Using = "#yearsBefore[ng-model='ctrl.values.lookbackPeriodType']")]
        private IWebElement yearsBeforeAsOfDateRadioButton;

        [FindsBy(How = How.CssSelector, Using = "#yearsBeforeAsofDate[ng-model='ctrl.values.yearsBeforeAsOfDate']")]
        private IWebElement yearsBeforeAsOfDateInput;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.calculate()']")]
        private IWebElement calculateButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='calculationForm'] input#svr")]
        private IWebElement statisticalVolatility;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='calculationForm'] input#pricesConsidered")]
        private IWebElement pricesConsidered;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='calculationForm'] input#averagePrice")]
        private IWebElement averagePrice;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='calculationForm'] input#dateRange")]
        private IWebElement dateRangeFrom;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='calculationForm'] input#toDateRange")]
        private IWebElement dateRangeTo;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.UseCalculatedValue()']")]
        private IWebElement useCalculatedValueButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.downloadPricingDetails()']")]
        private IWebElement downloadPricingButton;

#pragma warning restore 649
        #endregion

        public string StatisticalVolatility => statisticalVolatility.Value();
        public string NumberOfPricesConsidered => pricesConsidered.Value();
        public string AveragePrice => averagePrice.Value();
        public string DateRangeFrom => dateRangeFrom.Value();
        public string DateRangeTo => dateRangeTo.Value();

        public StatisticalVolatilityCalculationDialog(IWebDriver driver, ILoadableComponent parentPage) : 
            base(driver, 15)
        {
            this.parentPage = parentPage;
        }

        public StatisticalVolatilityCalculationDialog SetYearsBeforeAsOfDate(string value)
        {
            yearsBeforeAsOfDateRadioButton.Click();
            yearsBeforeAsOfDateInput.Set(value);
            return this;
        }

        public StatisticalVolatilityCalculationDialog Calculate()
        {
            calculateButton.Click();
            // Wait until the Statistical Volatility field is populated.
            new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d => statisticalVolatility.Value().Trim() != "");
            return this;
        }

        public void UseCalculatedValue()
        {
            useCalculatedValueButton.Click();
            // Wait until the dialog is closed.
            new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d => !modalBackground.IsDisplayed() && !modalBackdrop.IsDisplayed());
            WaitForClose();
        }

        public DataTable DownloadPricingDetails()
        {
            string file = WebDriverDownloader.GetInstance(driver).InvokeDownload(() => downloadPricingButton.Click());
            return DiabloHelper.CsvToDataTable(file);
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (!calculationForm.IsDisplayed())
            {
                UnableToLoadMessage = "[StatisticalVolatilityCalculationDialog] calculationForm is not visible";
                return false;
            }
            return base.EvaluateLoadedStatus();
        }
    }
}
