using EM.BusinessLogic.Securities;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs
{
    public class SecurityDetailPrices : BaseEmPage<SecurityDetailPrices>
    {
        private const string PATH_START = "/em/Settings/Securities/Detail/";
        private const string FRAGMENT = "/Prices";

        public static class Column
        {
            public static readonly string Date = "Date";
            public static readonly string HighPrice = "High Price";
            public static readonly string LowPrice = "Low Price";
            public static readonly string AveragePrice = "Average Price";
            public static readonly string ClosePrice = "Close Price";
            public static readonly string SpecialPrice = "Special Price";
            public static readonly string DefaultPrice = "Default Price";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Name)]
        private IWebElement priceDate;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.marketPrice.highPrice']")]
        private IWebElement highPrice;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.marketPrice.lowPrice']")]
        private IWebElement lowPrice;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.marketPrice.closePrice']")]
        private IWebElement closePrice;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.marketPrice.specialPrice']")]
        private IWebElement specialPrice;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.addNewPrice()']")]
        private IWebElement addNew;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteSelected()']")]
        private IWebElement deleteSelected;

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        readonly int id;
        readonly ILoadableComponent parentPage;
        readonly string path;

        public UiGrid Grid { get; }

        public SecurityDetailPrices(IWebDriver driver)
            : this(driver, -1, null) { }

        public SecurityDetailPrices(IWebDriver driver, int id, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.id = id;
            this.parentPage = parentPage;

            this.path = id > 0 ? PATH_START + id : null;

            this.Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (id > 0) this.PathEqual(path);
            this.FragmentEqual(FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[SecurityPrices] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (id > 0 && parentPage != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
            Grid.Load();
        }

        public bool PriceDateFilterDisplayed => priceDate.IsDisplayed();
        public bool AddNewEnabled => addNew.Enabled;
        public bool DeleteSelectedEnabled => deleteSelected.Enabled;


        public SecurityDetailPrices EnterPriceDate(string value)
        {
            priceDate.Set(value);
            return this;
        }

        public SecurityDetailPrices EnterPriceDate(DateTime value)
        {
            return EnterPriceDate(DiabloHelper.Date(value));
        }

        public SecurityDetailPrices EnterHighPrice(string value)
        {
            highPrice.Set(value);
            return this;
        }

        public SecurityDetailPrices EnterHighPrice(decimal value)
        {
            return EnterHighPrice(value.ToString());
        }

        public SecurityDetailPrices EnterLowPrice(string value)
        {
            lowPrice.Set(value);
            return this;
        }

        public SecurityDetailPrices EnterLowPrice(decimal value)
        {
            return EnterLowPrice(value.ToString());
        }

        public SecurityDetailPrices EnterClosePrice(string value)
        {
            closePrice.Set(value);
            return this;
        }

        public SecurityDetailPrices EnterClosePrice(decimal value)
        {
            return EnterClosePrice(value.ToString());
        }

        public SecurityDetailPrices EnterSpecialPrice(string value)
        {
            specialPrice.Set(value);
            return this;
        }

        public SecurityDetailPrices EnterSpecialPrice(decimal value)
        {
            return EnterSpecialPrice(value.ToString());
        }

        public SecurityDetailPrices ClickAddNew()
        {
            addNew.ScrollToCenter().Click();
            Grid.Load();
            return this;
        }

        public SecurityDetailPrices AddNew()
        {
            ClickAddNew();
            new Alert(driver).ExpectingSucccess("New price not added").Load();
            return new SecurityDetailPrices(driver).Load();
        }

        public Alert AddNewExpectingError()
        {
            ClickAddNew();
            return new Alert(driver).ExpectingError().Load();
        }

        private void ClickDeleteSelected()
        {
            deleteSelected.Click();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickDeleteSelected();
            return new ConfirmDialog(driver).Load();
        }

        public Alert DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            DiabloHelper.WaitForUniversalSpinner(driver);
            return new Alert(driver).ExpectingSucccess("Price not deleted").Load();
        }

        public SecurityDetailPrices FilterByDate(DateTime from, DateTime to)
        {
            Grid.FilterReset(Column.Date, DiabloHelper.Date(from), DiabloHelper.Date(to));
            return this;
        }

        public SecurityDetailPrices FilterByHighPrice(string value)
        {
            Grid.FilterReset(Column.HighPrice, value);
            return this;
        }

        public SecurityDetailPrices FilterByLowPrice(string value)
        {
            Grid.FilterReset(Column.LowPrice, value);
            return this;
        }

        public SecurityDetailPrices FilterByAveragePrice(string value)
        {
            Grid.FilterReset(Column.AveragePrice, value);
            return this;
        }

        public SecurityDetailPrices FilterByClosePrice(string value)
        {
            Grid.FilterReset(Column.ClosePrice, value);
            return this;
        }

        public SecurityDetailPrices FilterBySpecialPrice(string value)
        {
            Grid.FilterReset(Column.SpecialPrice, value);
            return this;
        }

        public SecurityDetailPrices FilterByDefaultPrice(string value)
        {
            Grid.FilterReset(Column.DefaultPrice, value);
            return this;
        }

        public MarketPrice GetPrice(DateTime date)
        {
            var index = Grid.GetColumn(Column.Date).FindIndex(s => DiabloHelper.ParseDate(s).Equals(date));
            if (index < 0) return null;

            var row = Grid.GetRow(index);
            return new MarketPrice()
            {
                PriceDate = DiabloHelper.ParseDate(row[Column.Date]),
                HighPrice = decimal.Parse(row[Column.HighPrice]),
                LowPrice = decimal.Parse(row[Column.LowPrice]),
                ClosePrice = decimal.Parse(row[Column.ClosePrice]),
                SpecialPrice = decimal.Parse(row[Column.SpecialPrice]),
                AveragePrice = decimal.Parse(row[Column.AveragePrice]),
                DefaultPrice = decimal.Parse(row[Column.DefaultPrice]),
            };
        }

        public Alert DeletePrice(DateTime date)
        {
            var index = Grid.GetColumn(Column.Date).FindIndex(s => DiabloHelper.ParseDate(s).Equals(date));
            Grid.SelectRow(index);
            return DeleteSelectedAndConfirm();
        }

        // ---- Convenience methods ----

        /// <summary>
        /// Add new price
        /// </summary>
        /// <param name="date">DATE</param>
        /// <param name="highPrice">HIGH PRICE</param>
        /// <param name="lowPrice">LOW PRICE</param>
        /// <param name="closePrice">CLOSE PRICE</param>
        /// <param name="specialPrice">SPECIAL PRICE</param>
        /// <returns></returns>
        public SecurityDetailPrices Add(DateTime date, decimal highPrice, decimal lowPrice, decimal closePrice, decimal? specialPrice = null)
        {
            EnterPriceDate(date);
            EnterHighPrice(highPrice);
            EnterLowPrice(lowPrice);
            EnterClosePrice(closePrice);
            if (specialPrice != null) EnterSpecialPrice((decimal)specialPrice);
            return AddNew();
        }

        public SecurityDetailPrices Add(DateTime date, decimal price)
        {
            return Add(date, price, price, price, price);
        }
    }
}
