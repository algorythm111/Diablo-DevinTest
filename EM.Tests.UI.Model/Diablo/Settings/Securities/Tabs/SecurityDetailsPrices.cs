using EM.DTO.Securities;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using FluentValidation;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using EM.BusinessLogic.Securities;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs
{
    public class SecurityDetailsPrices : SlowLoadableComponentEx<SecurityDetailsPrices>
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

        public SecurityDetailsPrices(IWebDriver driver, ILineWriter output)
            : this(driver, output, -1, null) { }

        public SecurityDetailsPrices(IWebDriver driver, ILineWriter output, int id, ILoadableComponent parentPage)
            : base(driver, output, TimeSpan.FromSeconds(30))
        {
            PageFactory.InitElements(driver, this);

            this.id = id;
            this.parentPage = parentPage;

            this.path = id > 0 ? PATH_START + id : null;

            this.Grid = new UiGrid(gridContainer, output);
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (id > 0) this.PathEqual(driver, path);
            this.FragmentEqual(driver, FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[SecurityPrices] Spinner is displayed";
                return false;
            }

            output.WriteLine("[SecurityPrices] Loaded!");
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


        public SecurityDetailsPrices EnterPriceDate(string value)
        {
            priceDate.Set(value);
            return this;
        }

        public SecurityDetailsPrices EnterPriceDate(DateTime value)
        {
            return EnterPriceDate(DiabloHelper.Date(value));
        }

        public SecurityDetailsPrices EnterHighPrice(string value)
        {
            highPrice.Set(value);
            return this;
        }

        public SecurityDetailsPrices EnterHighPrice(decimal value)
        {
            return EnterHighPrice(value.ToString());
        }

        public SecurityDetailsPrices EnterLowPrice(string value)
        {
            lowPrice.Set(value);
            return this;
        }

        public SecurityDetailsPrices EnterLowPrice(decimal value)
        {
            return EnterLowPrice(value.ToString());
        }

        public SecurityDetailsPrices EnterClosePrice(string value)
        {
            closePrice.Set(value);
            return this;
        }

        public SecurityDetailsPrices EnterClosePrice(decimal value)
        {
            return EnterClosePrice(value.ToString());
        }

        public SecurityDetailsPrices EnterSpecialPrice(string value)
        {
            specialPrice.Set(value);
            return this;
        }

        public SecurityDetailsPrices EnterSpecialPrice(decimal value)
        {
            return EnterSpecialPrice(value.ToString());
        }

        public SecurityDetailsPrices ClickAddNew()
        {
            addNew.Click();
            //driver.WaitForDiabloSpinner();
            Grid.Load();
            return this;
        }

        public SecurityDetailsPrices AddNew()
        {
            ClickAddNew();
            new Alert(driver, output).ExpectingSucccess("New price not added").Load();
            return new SecurityDetailsPrices(driver, output).Load();
        }

        public Alert AddNewExpectingError()
        {
            ClickAddNew();
            return new Alert(driver, output).ExpectingError().Load();
        }

        private void ClickDeleteSelected()
        {
            deleteSelected.Click();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickDeleteSelected();
            return new ConfirmDialog(driver, output).Load();
        }

        public Alert DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            DiabloHelper.WaitForUniversalSpinner(driver);
            return new Alert(driver, output).ExpectingSucccess("Price not deleted").Load();
        }

        public SecurityDetailsPrices FilterByDate(DateTime from, DateTime to)
        {
            Grid.FilterBy(Column.Date, DiabloHelper.Date(from), DiabloHelper.Date(to));
            return this;
        }

        public SecurityDetailsPrices FilterByHighPrice(string value)
        {
            Grid.FilterBy(Column.HighPrice, value);
            return this;
        }

        public SecurityDetailsPrices FilterByLowPrice(string value)
        {
            Grid.FilterBy(Column.LowPrice, value);
            return this;
        }

        public SecurityDetailsPrices FilterByAveragePrice(string value)
        {
            Grid.FilterBy(Column.AveragePrice, value);
            return this;
        }

        public SecurityDetailsPrices FilterByClosePrice(string value)
        {
            Grid.FilterBy(Column.ClosePrice, value);
            return this;
        }

        public SecurityDetailsPrices FilterBySpecialPrice(string value)
        {
            Grid.FilterBy(Column.SpecialPrice, value);
            return this;
        }

        public SecurityDetailsPrices FilterByDefaultPrice(string value)
        {
            Grid.FilterBy(Column.DefaultPrice, value);
            return this;
        }

        public MarketPriceDTO GetPrice(DateTime date)
        {
            var index = Grid.GetColumn(Column.Date).FindIndex(s => DiabloHelper.ParseDate(s).Equals(date));
            if (index < 0) return null;

            var row = Grid.GetRow(index);
            return new MarketPriceDTO()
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

        public MarketPrice GetPriceA(DateTime date)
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
        public SecurityDetailsPrices Add(string date, string highPrice, string lowPrice, string closePrice, string specialPrice)
        {
            EnterPriceDate(date);
            EnterHighPrice(highPrice);
            EnterLowPrice(lowPrice);
            EnterClosePrice(closePrice);
            EnterSpecialPrice(specialPrice);
            return AddNew();
        }

        /// <summary>
        /// Add new price
        /// </summary>
        /// <param name="date">DATE</param>
        /// <param name="highPrice">HIGH PRICE</param>
        /// <param name="lowPrice">LOW PRICE</param>
        /// <param name="closePrice">CLOSE PRICE</param>
        /// <param name="specialPrice">SPECIAL PRICE</param>
        /// <returns></returns>
        public SecurityDetailsPrices Add(DateTime date, decimal highPrice, decimal lowPrice, decimal closePrice, decimal? specialPrice = null)
        {
            EnterPriceDate(date);
            EnterHighPrice(highPrice);
            EnterLowPrice(lowPrice);
            EnterClosePrice(closePrice);
            if (specialPrice != null) EnterSpecialPrice((decimal)specialPrice);
            return AddNew();
        }

        public SecurityDetailsPrices Add(DateTime date, decimal price)
        {
            return Add(date, price, price, price, price);
        }

        public SecurityDetailsPrices Add(MarketPriceDTO price)
        {
            return Add(price.PriceDate, price.HighPrice, price.LowPrice, price.ClosePrice, price.SpecialPrice);
        }

        public SecurityDetailsPrices MappingData(SecurityDTO dto)
        {
            var price = dto.MarketPrices.FirstOrDefault();
            if (price != null)
            {
                /*
                priceDate.ClearAndSendKey(price.PriceDate.ToString(DiabloHelper.DATE_FORMAT));
                highPrice.ClearAndSendKey(price.HighPrice.ToString(CultureInfo.InvariantCulture));
                lowPrice.ClearAndSendKey(price.LowPrice.ToString(CultureInfo.InvariantCulture));
                closePrice.ClearAndSendKey(price.ClosePrice.ToString(CultureInfo.InvariantCulture));
                specialPrice.ClearAndSendKey(price.SpecialPrice.ToString(CultureInfo.InvariantCulture));
                */

                EnterPriceDate(DiabloHelper.Date(price.PriceDate));
                EnterHighPrice(price.HighPrice.ToString());
                EnterLowPrice(price.LowPrice.ToString());
                EnterClosePrice(price.ClosePrice.ToString());
                EnterSpecialPrice(price.SpecialPrice.ToString());
            }
            addNew.ClickOnceReady();
            return this;
        }

        public string PriceDate { get { return Grid.GetRow(0)[Column.Date]; } }

        public string HighPrice { get { return Convert.ToDecimal(Grid.GetRow(0)[Column.HighPrice]).ToString("G29"); } }

        public string LowPrice { get { return Convert.ToDecimal(Grid.GetRow(0)[Column.LowPrice]).ToString("G29"); } }

        public string ClosePrice { get { return Convert.ToDecimal(Grid.GetRow(0)[Column.ClosePrice]).ToString("G29"); } }
    }

    public class SecurityPricesValidator : AbstractValidator<SecurityDetailsPrices>
    {
        public SecurityPricesValidator(SecurityDTO dto)
        {
            var price = dto.MarketPrices.FirstOrDefault();
            if (price != null)
            {
                RuleFor(x => x.PriceDate).Equal(DiabloHelper.Date(price.PriceDate));
                RuleFor(x => x.HighPrice).Equal(price.HighPrice.ToString());
                RuleFor(x => x.LowPrice).Equal(price.LowPrice.ToString());
                RuleFor(x => x.ClosePrice).Equal(price.ClosePrice.ToString());
            }
        }
    }
}
