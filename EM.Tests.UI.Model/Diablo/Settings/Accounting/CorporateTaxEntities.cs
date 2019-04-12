using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class CorporateTaxEntities : BaseEmPage<CorporateTaxEntities>
    {
        private const string PATH = "/em/Settings/Accounting/Index";
        private const string FRAGMENT = "/CorporateTaxEntities";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement gridContainer;

        [FindsBy(How = How.Id)]
        private IWebElement taxEntityCode;

        [FindsBy(How = How.Id)]
        private IWebElement taxEntityDescription;

        [FindsBy(How = How.XPath, Using = "//*[@id='corporateDefault']/..")]
        private IWebElement corporateDefault;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.createTaxEntity()']")]
        private IWebElement createTaxEntity;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteSelected()']")]
        private IWebElement deleteSelected;

#pragma warning restore 649
        #endregion

        public static class Column
        {
            public const string TaxEntityCode = "Tax Entity Code";
            public const string TaxEntityDescription = "Tax Entity Description";
            public const string CorporateDefault = "Corporate Default";
        }

        public UiGrid Grid { get; }

        readonly ILoadableComponent parentPage;

        public CorporateTaxEntities(IWebDriver driver)
            : this(driver, null) { }

        public CorporateTaxEntities(IWebDriver driver, ILoadableComponent parentPage) :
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
            Grid.Load();
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(gridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[CorporateTaxEntities] Spinner is displayed";
                return false;
            }

            if (DiabloHelper.HasPendingRequests(driver))
            {
                UnableToLoadMessage = "[CorporateTaxEntities] HasPendingRequests";
                return false;
            }

            return true;
        }

        public CheckboxElement CorporateDefault => new CheckboxElement(corporateDefault);

        public ConfirmDialog DeleteSelected()
        {
            deleteSelected.Click();
            return new ConfirmDialog(driver).Load();
        }

        public CorporateTaxEntities DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            new Alert(driver).ExpectingSucccess().Load();
            return new CorporateTaxEntities(driver).Load();
        }

        public CorporateTaxEntities EnterTaxEntityCode(string value)
        {
            taxEntityCode.Set(value);
            return this;
        }

        public CorporateTaxEntities EnterTaxEntityDescription(string value)
        {
            taxEntityDescription.Set(value);
            return this;
        }

        public CorporateTaxEntities SetCorporateDefault(bool value)
        {
            if (corporateDefault.Selected != value)
                new CheckboxElement(corporateDefault).Select();
            return this;
        }

        public Alert AddNewButtonClick()
        {
            ClickAddNew();
            driver.WaitForDiabloSpinner();
            return new Alert(driver).Load();
        }

        //TODO make private
        public void ClickAddNew()
        {
            createTaxEntity.Click();
        }

        public CorporateTaxEntities AddNew()
        {
            ClickAddNew();
            new Alert(driver).ExpectingSucccess().Load();
            return new CorporateTaxEntities(driver).Load();
        }

        public CorporateTaxEntities AddNew(string code, string desc, bool corpDefault = false)
        {
            EnterTaxEntityCode(code);
            EnterTaxEntityDescription(desc);
            SetCorporateDefault(corpDefault);
            return AddNew();
        }

        public Alert AddNewExpectingError()
        {
            ClickAddNew();
            return new Alert(driver).ExpectingError().Load();
        }

        public TaxEntityRateDetails OpenTaxRatesForRow(int index)
        {
            Grid.ClickOnButtonInGrid(3, index);
            return new TaxEntityRateDetails(driver).Load();
        }

        public CorporateTaxEntities FilterByCode(string code)
        {
            Grid.FilterReset(Column.TaxEntityCode, code);
            return this;
        }

        public CorporateTaxEntities SelectByCode(string code)
        {
            Grid.SelectAllWhere(Column.TaxEntityCode, code);
            return this;
        }
    }
}