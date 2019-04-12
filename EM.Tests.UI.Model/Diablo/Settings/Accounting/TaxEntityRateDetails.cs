using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class TaxEntityRateDetails : Modal<TaxEntityRateDetails>
    {
        public static class Column
        {
            public static readonly string AsOfDate = "As Of Date";
            public static readonly string StatutoryTaxRate = "StatutoryTaxRate";
            public static readonly string TaxDeductionAllowed = "Tax Deduction Allowed";
            public static readonly string NolPosition = "NOL Position";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        IWebElement gridContainer;

        [FindsBy(How = How.Id)]
        IWebElement asOfDate;

        [FindsBy(How = How.Id)]
        IWebElement statutoryTaxRate;

        [FindsBy(How = How.Id)]
        IWebElement taxDeductionAllowed;

        [FindsBy(How = How.Id)]
        IWebElement NOLPosition;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.createTaxEntityRate()']")]
        IWebElement addNewButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteSelected()']")]
        IWebElement deleteSelectedButton;

#pragma warning restore 649
        #endregion

        public UiGrid Grid { get; }

        public TaxEntityRateDetails(IWebDriver driver) :
            base(driver, 30)
        {
            Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(gridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[TaxEntityRateDetails] Spinner is displayed";
                return false;
            }

            return base.EvaluateLoadedStatus();
        }

        // Grid and Filter
        public TaxEntityRateDetails FilterByAsOFDate(string date1, string date2)
        {
            Grid.FilterReset(Column.AsOfDate, date1, date2);
            return this;
        }

        public TaxEntityRateDetails FilterByStatutoryTaxRate(string value)
        {
            Grid.FilterReset(Column.StatutoryTaxRate, value);
            return this;
        }

        public TaxEntityRateDetails FilterByTaxDeductionAllowed(string value)
        {
            Grid.FilterReset(Column.TaxDeductionAllowed, value);
            return this;
        }

        public TaxEntityRateDetails FilterByNolPosition(string value)
        {
            Grid.FilterReset(Column.NolPosition, value);
            return this;
        }

        // Fill fields methods
        public TaxEntityRateDetails EnterAsOfDate(string value)
        {
            asOfDate.Set(value);
            return this;
        }

        public TaxEntityRateDetails EnterStatutoryTaxRate(string value)
        {
            statutoryTaxRate.Set(value);
            return this;
        }

        public TaxEntityRateDetails SelectTaxDeductionAllowed(string value)
        {
            taxDeductionAllowed.Set(value);
            return this;
        }

        public TaxEntityRateDetails SelectNolPosition(string value)
        {
            NOLPosition.Set(value);
            return this;
        }

        public TaxEntityRateDetails AddNew(DateTime date, decimal rate, bool deduction, bool nol)
        {
            EnterAsOfDate(DiabloHelper.Date(date));
            EnterStatutoryTaxRate(rate.ToString());
            SelectTaxDeductionAllowed(deduction ? "Yes" : "No");
            SelectNolPosition(nol ? "Yes" : "No");
            AddNewClick();
            return this;
        }

        public Alert AddNewClick()
        {
            addNewButton.Click();
            driver.WaitForDiabloSpinner();
            return new Alert(driver).ExpectingSucccess("Tax Entry Rate not saved").Load();
        }

        public Alert DeleteSelectedClick()
        {
            deleteSelectedButton.Click();
            return new Alert(driver).Load();
        }

        public bool DeleteSelectedEnabled => deleteSelectedButton.Enabled;
    }
}
