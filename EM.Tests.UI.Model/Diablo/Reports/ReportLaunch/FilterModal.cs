using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.Reports.ReportLaunch
{
    public class FilterModal : BaseEmPage<FilterModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement actuate_dialog_SelectedFilterDialog_filterBy; // Filter By

        [FindsBy(How = How.Id)]
        private IWebElement actuate_dialog_SelectedFilterDialog_condition; // Condition

        [FindsBy(How = How.Id)]
        private IWebElement actuate_dialog_SelectedFilterDialog_value1InputDiv; // Value

        [FindsBy(How = How.Id)]
        private IWebElement actuate_dialog_SelectedFilterDialog_SelectValuesLink1; // Select Values

        [FindsBy(How = How.Id)]
        private IWebElement actuate_dialog_SelectedFilterDialog_recalculateTotalsDiv; // Recalculate Totals

        [FindsBy(How = How.Id)]
        private IWebElement actuate_dialog_SelectedFilterDialog_advancedFilterButton; // Advanced Filter

        [FindsBy(How = How.Id)]
        private IWebElement actuate_dialog_SelectedFilterDialog_filterClearLink; // Clear Filter

        // ---

        [FindsBy(How = How.CssSelector, Using = ".actuate-widget-tool.actuate-widget-tool-close")]
        private IWebElement xButton; // Close X

        [FindsBy(How = How.Id, Using = "actuate-window-header-text-id")]
        private IWebElement headerText;

        [FindsBy(How = How.CssSelector, Using = ".actuate-widget-btn.btn-primary")]
        private IWebElement okButton; //OK button

#pragma warning restore 649
        #endregion

        public FilterModal(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(10))
        {
        }

        protected override void ExecuteLoad()
        {
            // 
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(xButton);
            this.ElementDisplayed(headerText);
            this.ElementDisplayed(okButton);
            this.ElementDisplayed(actuate_dialog_SelectedFilterDialog_condition);
            return true;
        }

        public bool FilterByVisible => actuate_dialog_SelectedFilterDialog_filterBy.IsVisibleInViewport();
        public bool ConditionVisible => actuate_dialog_SelectedFilterDialog_condition.IsVisibleInViewport();
        public bool ValueVisible => actuate_dialog_SelectedFilterDialog_value1InputDiv.IsVisibleInViewport();
        public bool SelectValuesVisible => actuate_dialog_SelectedFilterDialog_SelectValuesLink1.IsVisibleInViewport();
        public bool RecalculateTotalsVisible => actuate_dialog_SelectedFilterDialog_recalculateTotalsDiv.IsVisibleInViewport();
        public bool AdvancedFilterVisible => actuate_dialog_SelectedFilterDialog_advancedFilterButton.IsVisibleInViewport();
        public bool ClearFilterVisible => actuate_dialog_SelectedFilterDialog_filterClearLink.IsVisibleInViewport();
        public bool XVisible => xButton.IsVisibleInViewport();
        public bool HeaderVisible => headerText.IsVisibleInViewport();
        public bool OkVisible => okButton.IsVisibleInViewport();

        public ReportsLoader X()
        {
            xButton.Click();
            return new ReportsLoader(driver, null).Load();
        }

        public ReportsLoader Ok()
        {
            okButton.Click();
            return new ReportsLoader(driver, null).Load();
        }
    }
}