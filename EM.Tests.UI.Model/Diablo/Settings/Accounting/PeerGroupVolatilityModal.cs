using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.PageObjects;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class PeerGroupVolatilityModal : Modal<PeerGroupVolatilityModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-if='!ctrl.runningReport']")]
        IWebElement printSummary;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.getPrices()']")]
        IWebElement downloadPrices;

        [FindsBy(How = How.Id)]
        IWebElement weightedVolatility;

        [FindsBy(How = How.CssSelector, Using = "[ng-repeat='ticker in ctrl.pgv.peerGroupTickers']")]
        IList<IWebElement> itemElements;

#pragma warning restore 649
        #endregion

        public string WeightedVolatility => weightedVolatility.Value();

        public PeerGroupVolatilityModal(IWebDriver driver)
            : base(driver)
        {
        }

        public ReportsLauncher PrintSummary()
        {
            return ReportsLauncher.Launch(driver, () => printSummary.Click());
        }

        public DataTable DownloadPrices()
        {
            string file = WebDriverDownloader.GetInstance(driver).InvokeDownload(() => downloadPrices.Click());
            return DiabloHelper.CsvWithoutHeaderToDataTable(file, "TickerSymbol", "TickerName", "TickerPrice", "PriceDate");
        }

        public void Close()
        {
            new Actions(driver).SendKeys(Keys.Escape).Perform();
            WaitForClose();
        }

        public List<Item> Items => itemElements.Select(e => new Item(e)).ToList();

        public class Item : BaseEmComponent<Item>
        {
            #region Elements
#pragma warning disable 649, 169
            [FindsBy(How = How.CssSelector, Using = "#number[ng-value*='$index']")]
            private IWebElement number;
            [FindsBy(How = How.CssSelector, Using = "#tickerSymbol[ng-model='ticker.tickerSymbol']")]
            private IWebElement tickerSymbol;
            [FindsBy(How = How.CssSelector, Using = "#tickerName[ng-model='ticker.tickerName']")]
            private IWebElement tickerName;
            [FindsBy(How = How.CssSelector, Using = "#percent[ng-model='ticker.tickerWeightingPercent']")]
            private IWebElement percent;
            [FindsBy(How = How.CssSelector, Using = "#firstDatePrice[ng-model='ticker.priceDate']")]
            private IWebElement firstDatePrice;
            [FindsBy(How = How.CssSelector, Using = "#fullVolatility[ng-model='ticker.periodVolatility']")]
            private IWebElement fullVolatility;
            [FindsBy(How = How.CssSelector, Using = "#weightedVolatility[ng-value*='ticker.tickerWeightingPercent']")]
            private IWebElement weightedVolatility;
#pragma warning restore 649, 169
            #endregion

            public int Number => int.Parse(number.Value());
            public string TickerSymbol => tickerSymbol.Value();
            public string TickerName => tickerName.Value();
            public decimal Percent => GetDecimal(percent);
            public decimal FirstDatePrice => GetDecimal(firstDatePrice);
            public decimal FullVolatility => GetDecimal(fullVolatility);
            public decimal WeightedVolatility => GetDecimal(weightedVolatility);

            public Item(IWebElement element)
                : base(element)
            {
            }
        }
    }
}
