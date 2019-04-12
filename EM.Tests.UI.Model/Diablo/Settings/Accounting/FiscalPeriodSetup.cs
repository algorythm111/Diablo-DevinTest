using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class FiscalPeriodSetup : BaseEmPage<FiscalPeriodSetup>
    {
        private const string PATH = "/em/Settings/Accounting/Index";
        private const string FRAGMENT = "/FiscalPeriodSetup";

        public static class Column
        {
            public const string Code = "FISCAL PERIOD CODE";
            public const string StartDate = "FISCAL PERIOD START DATE";
            public const string EndDate = "FISCAL PERIOD END DATE";
            public const string Period = "PERIOD";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-form='fiscalPeriodForm']")]
        private IWebElement fiscalPeriodForm;

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement gridContainer;

        [FindsBy(How = How.Id)]
        private IWebElement period;

        [FindsBy(How = How.Id)]
        private IWebElement endDate;

        [FindsBy(How = How.Id)]
        private IWebElement startDate;

        [FindsBy(How = How.Id)]
        private IWebElement fiscalPeriodCode;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.createFiscalPeriod()']")]
        private IWebElement addNew;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteFiscalPeriod(ctrl.selectedPeriods)']")]
        private IWebElement deleteSelected;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public FiscalPeriodSetup(IWebDriver driver) : this(driver, null) { }

        public FiscalPeriodSetup(IWebDriver driver, ILoadableComponent parentPage) :
            base(driver)
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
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
            this.ElementDisplayed(gridContainer);

            // not visible for readonly roles
            //this.ElementDisplayed(fiscalPeriodCode);

            this.ElementAttached(fiscalPeriodForm);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[FiscalPeriodSetup] spinner is displayed";
                return false;
            }

            return true;
        }

        public bool DeleteSelectedEnabled => deleteSelected.Enabled;

        public void ClickAddNew() // TODO make private
        {
            addNew.Click();
        }

        public void ClickDeleteSelected()
        {
            deleteSelected.Click();
        }

        public ConfirmDialog DeleteSelected()
        {
            if (!DeleteSelectedEnabled)
            {
                throw new InvalidOperationException("DeleteSelected is not Enabled");
            }

            ClickDeleteSelected();
            return new ConfirmDialog(driver).Load();
        }

        public FiscalPeriodSetup DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            Alert.WaitSpinning(driver);
            return new FiscalPeriodSetup(driver).Load();
        }

        public FiscalPeriodSetup EnterFiscalPeriodCode(string value)
        {
            fiscalPeriodCode.Set(value);
            return this;
        }

        public FiscalPeriodSetup EnterStartDate(string value)
        {
            // Bug 36173
            startDate.ScrollToCenter();
            startDate.Set(value);
            startDate.SendKeys(Keys.Tab);
            startDate.ScrollToCenter();
            return this;
        }

        public FiscalPeriodSetup EnterStartDate(DateTime value)
        {
            return EnterStartDate(DiabloHelper.Date(value));
        }

        public FiscalPeriodSetup EnterEndDate(string value)
        {
            // Bug 36173
            endDate.ScrollToCenter();
            endDate.Set(value);
            endDate.SendKeys(Keys.Tab);
            endDate.ScrollToCenter();
            return this;
        }

        public FiscalPeriodSetup EnterEndDate(DateTime value)
        {
            return EnterEndDate(DiabloHelper.Date(value));
        }

        public FiscalPeriodSetup SelectPeriod(string value)
        {
            period.Set(value);
            return this;
        }

        public FiscalPeriodSetup SelectPeriod(FiscalPeriodFrequency value)
        {
            return SelectPeriod(value.GetDescription());
        }

        public FiscalPeriodSetup AddNew()
        {
            ClickAddNew();
            driver.WaitForDiabloSpinner();
            new Alert(driver).ExpectingSucccess().Load();
            return new FiscalPeriodSetup(driver, null).Load();
        }

        public FiscalPeriodSetup AddNew(string code, DateTime start, DateTime end, FiscalPeriodFrequency period)
        {
            EnterFiscalPeriodCode(code);
            EnterStartDate(start);
            EnterEndDate(end);
            SelectPeriod(period);
            return AddNew();
        }

        public FiscalPeriodSetup AddNew(FiscalPeriod fiscalPeriod)
        {
            return AddNew(fiscalPeriod.FiscalPeriodCode, fiscalPeriod.StartDate, fiscalPeriod.EndDate, fiscalPeriod.FiscalPeriodFrequency);
        }

        public FiscalPeriodSetup FilterByCode(string code)
        {
            Grid.FilterReset(Column.Code, code);
            return this;
        }

        public FiscalPeriodSetup SelectByCode(string code)
        {
            Grid.SelectAllWhere(Column.Code, code);
            return this;
        }
    }
}
