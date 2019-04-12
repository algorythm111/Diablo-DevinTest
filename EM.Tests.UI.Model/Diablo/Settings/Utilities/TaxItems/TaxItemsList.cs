using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems
{
    public class TaxItemsList : BaseEmPage<TaxItemsList>
    {
        private const string PATH = "/em/Settings/Utilities/Index";
        private const string FRAGMENT = "/TaxItems";

        public static class Column
        {
            public static readonly string TaxItemName = "TAX ITEM NAME";
            public static readonly string TaxItemCode = "TAX ITEM CODE";
            public static readonly string Country = "Country";
            public static readonly string State = "STATE/PROVINCE";
            public static readonly string District = "DISTRICT/REGION";
            public static readonly string City = "CITY";
            public static readonly string ApplyTo = "APPLY TO";
            public static readonly string EffectiveDate = "EFFECTIVE DATE";
            public static readonly string RateAmount = "RATE/AMOUNT";
            public static readonly string WithholdingLimit = "WITHHOLDING LIMIT";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement uiGridContainer;

#pragma warning restore 649
        #endregion

        private ILoadableComponent parentPage;

        public UiGrid Grid { get; private set; }

        public TaxItemsList(IWebDriver driver)
            : this(driver, null) { }

        public TaxItemsList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, uiGridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (!driver.CurrentPathEqualsTo(PATH))
            {
                UnableToLoadMessage = "[TaxItemsList] Path does not match";
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "[TaxItemsList] Invalid fragment";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[TaxItemsList] Spinner is displayed";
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
            Grid.Load();
        }

        public TaxItemDetail Open(string value)
        {
            FilterByTaxName(value);
            Grid.ClickRowWhere(Column.TaxItemName, value);
            return new TaxItemDetail(driver).Load();
        }

        public TaxItemsList FilterByTaxName(string value)
        {
            Grid.FilterReset(Column.TaxItemName, value);
            return this;
        }
    }
}
