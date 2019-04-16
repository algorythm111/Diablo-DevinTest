using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Settings.Accounting
{
    public class PeerGroupProfileModal : Modal<PeerGroupProfileModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-form='updatePeerGroupProfileForm'] #ticker[name='ticker'][ng-value='ctrl.pgp.tickerSymbol']")]
        private IWebElement ticker;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='updatePeerGroupProfileForm'] [ng-value='ctrl.pgp.companyName']")]
        private IWebElement companyName;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='updatePeerGroupProfileForm'] #stockExchange[name='stockExchange'][ng-value='ctrl.pgp.stockExchange']")]
        private IWebElement stockExchange;

        [FindsBy(How = How.CssSelector, Using = "[ng-form='updatePeerGroupProfileForm'] #tickerWeightingPercent[name='tickerWeightingPercent'][ng-model='ctrl.pgp.tickerWeightingPercent']")]
        private IWebElement tickerWeightingPercent;

#pragma warning restore 649
        #endregion

        public string Ticker => ticker.Value();
        public PeerGroupProfileModal EnterTicker(string value) => EnterValue(ticker, value);
        public string CompanyName => companyName.Value();
        public PeerGroupProfileModal EnterCompanyName(string value) => EnterValue(companyName, value);
        public string StockExchange => stockExchange.Value();
        public PeerGroupProfileModal EnterStockExchange(string value) => EnterValue(stockExchange, value);
        public decimal TickerWeightingPercent => GetDecimal(tickerWeightingPercent);
        public PeerGroupProfileModal EnterTickerWeightingPercent(decimal value) => EnterDecimal(tickerWeightingPercent, value);

        public PeerGroupProfileModal(IWebDriver driver)
            : base(driver)
        {
        }

        public void Save()
        {
            ClickSaveAndClose();
        }
    }
}
