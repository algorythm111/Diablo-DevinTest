using EM.Tests.UI.Model.Diablo.Settings.Securities;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using static EM.Tests.UI.Model.Diablo.Settings.Securities.SecuritiesList;

namespace EM.Tests.UI.Settings.Securities
{
    /// <summary>
    /// Tests for Security List, Filter, Security Details, prices 
    /// and other tests related to securities that don't create 
    /// or delete data throuh UI and do not access DataBase.
    /// </summary>
    public class SecurityPages : BaseDiabloTest
    {
        [TestCase(18477, false)]
        [TestCase(18478, true)]
        [Priority(4)]
        public void NewSecurityNoAbleToSaveEmpty(int TC, bool saveAndExit)
        {
            NewSecurity.Reload();
            var alert = saveAndExit ?
                SecurityDetailsActions.SaveAndExitExpectingError() :
                SecurityDetailsActions.SaveExpectingError();

            Assert.That(alert.MessageText,
                Is.EqualTo("A Ticker Symbol is required when Security Name is not present."));
            Assert.That(NewSecurity.TickerSymbolFlagged, Is.True);
            Assert.That(NewSecurity.OriginalPriceFlagged, Is.True);
        }

        [Test]
        [Priority(4)]
        public void NewSecurityActionEnabled_TC18472()
        {
            SecuritiesList.Load();
            SecuritiesListActions.Load();
            Assert.True(SecuritiesListActions.NewSecurityEnabled);
        }

        [Test]
        [Priority(4)]
        public void NewSecurityActionEnabledAfterSelectingSecurities_TC18473()
        {
            SecuritiesList.Load();
            SecuritiesList.Grid.SelectAll();
            SecuritiesListActions.Load();
            Assert.True(SecuritiesListActions.NewSecurityEnabled);
        }

        [Test]
        [Priority(4)]
        public void FilterBySecurityName_TC18474()
        {
            var name = TestData.SecurityName.OptionShares;

            SecuritiesList.Load();
            SecuritiesList.Grid.FilterBy(Column.SecurityName, new[] { name }, true);
            var lastSecurityName = SecuritiesList.Grid.GetRow(0)[Column.SecurityName];
            Assert.That(lastSecurityName, Is.EqualTo(name));
        }

        [Test]
        [Priority(4)]
        public void NewSecurityConvertibleDebt_TC18475()
        {
            var page = NewSecurity.Load();
            page.SelectSecurityType(SecurityTypes.ConvertibleDebt);

            Assert.False(page.SeriesClassEnabled);
            Assert.True(page.TickerSymbolEnabled);
            Assert.True(page.StockExchangeEnabled);
            Assert.True(page.SecurityNameEnabled);
            Assert.True(page.NextCertificateNumberEnabled);
            Assert.True(page.DateCreatedEnabled);
            Assert.True(page.ClientSecurityIdEnabled);
            Assert.True(page.OriginalPriceEnabled);
            Assert.True(page.CertificatePrefixEnabled);
            Assert.False(page.ParValueEnabled);
            Assert.True(page.IncludeInBrokerInterfaceEnabled);
            Assert.True(page.GeneratedStockCertificateLinkEnabled);
            Assert.True(page.DefaultMarketPriceCloseEnabled);
            Assert.True(page.DefaultMarketPriceAverageEnabled);
            Assert.False(page.IdNumberEnabled);
            Assert.True(page.ConversionPriceEnabled);
            Assert.False(page.CurrentAuthorizedSharesEnabled);
            Assert.True(page.ConversionSecurityEnabled);
            Assert.False(page.TreasurySharesEnabled);
            Assert.True(page.ConversionSharesEnabled);
            Assert.False(page.TotalOutstandingSharesEnabled);
            Assert.True(page.AdditionalConversionCostPerShareEnabled);
            Assert.False(page.VotingRightsSelected);
            Assert.False(page.CurrentDividendRateEnabled);
            Assert.True(page.PrincipalSumEnabled);
            Assert.False(page.CurrentDividendAmountEnabled);
            Assert.True(page.InterestRateEnabled);
            Assert.True(page.TermInMonthsEnabled);
        }
        [Test]
        [Priority(4)]
        public void NewSecurityPreferredStockConvertible_TC18475()
        {
            var page = NewSecurity.Load();
            page.SelectSecurityType(SecurityTypes.PreferredStockConvertible);

            Assert.True(page.SeriesClassEnabled);
            Assert.True(page.TickerSymbolEnabled);
            Assert.True(page.StockExchangeEnabled);
            Assert.True(page.SecurityNameEnabled);
            Assert.True(page.NextCertificateNumberEnabled);
            Assert.True(page.DateCreatedEnabled);
            Assert.True(page.ClientSecurityIdEnabled);
            Assert.True(page.OriginalPriceEnabled);
            Assert.True(page.CertificatePrefixEnabled);
            Assert.True(page.ParValueEnabled);
            Assert.True(page.IncludeInBrokerInterfaceEnabled);
            Assert.True(page.GeneratedStockCertificateLinkEnabled);
            Assert.True(page.DefaultMarketPriceCloseEnabled);
            Assert.True(page.DefaultMarketPriceAverageEnabled);
            Assert.False(page.IdNumberEnabled);
            Assert.True(page.ConversionPriceEnabled);
            Assert.False(page.CurrentAuthorizedSharesEnabled);
            Assert.True(page.ConversionSecurityEnabled);
            Assert.False(page.TreasurySharesEnabled);
            Assert.True(page.ConversionSharesEnabled);
            Assert.False(page.TotalOutstandingSharesEnabled);
            Assert.True(page.AdditionalConversionCostPerShareEnabled);
            Assert.False(page.VotingRightsSelected);
            Assert.False(page.CurrentDividendRateEnabled);
            Assert.False(page.PrincipalSumEnabled);
            Assert.False(page.CurrentDividendAmountEnabled);
            Assert.False(page.InterestRateEnabled);
            Assert.False(page.TermInMonthsEnabled);
        }

        [Test]
        [Priority(4)]
        public void NewSecurityPreferredStockNonconvertible_TC18475()
        {
            var page = NewSecurity.Load();
            page.SelectSecurityType(SecurityTypes.PreferredStockNonconvertible);

            Assert.True(page.SeriesClassEnabled);
            Assert.True(page.TickerSymbolEnabled);
            Assert.True(page.StockExchangeEnabled);
            Assert.True(page.SecurityNameEnabled);
            Assert.True(page.NextCertificateNumberEnabled);
            Assert.True(page.DateCreatedEnabled);
            Assert.True(page.ClientSecurityIdEnabled);
            Assert.True(page.OriginalPriceEnabled);
            Assert.True(page.CertificatePrefixEnabled);
            Assert.True(page.ParValueEnabled);
            Assert.True(page.IncludeInBrokerInterfaceEnabled);
            Assert.True(page.GeneratedStockCertificateLinkEnabled);
            Assert.True(page.DefaultMarketPriceCloseEnabled);
            Assert.True(page.DefaultMarketPriceAverageEnabled);
            Assert.False(page.IdNumberEnabled);
            Assert.False(page.ConversionPriceEnabled);
            Assert.False(page.CurrentAuthorizedSharesEnabled);
            Assert.False(page.ConversionSecurityEnabled);
            Assert.False(page.TreasurySharesEnabled);
            Assert.False(page.ConversionSharesEnabled);
            Assert.False(page.TotalOutstandingSharesEnabled);
            Assert.False(page.AdditionalConversionCostPerShareEnabled);
            Assert.False(page.VotingRightsSelected);
            Assert.False(page.CurrentDividendRateEnabled);
            Assert.False(page.PrincipalSumEnabled);
            Assert.False(page.CurrentDividendAmountEnabled);
            Assert.False(page.InterestRateEnabled);
            Assert.False(page.TermInMonthsEnabled);
        }

        [Test]
        [Priority(4)]
        public void NewSecurityCommonStock_TC18475()
        {
            var page = NewSecurity.Load();
            page.SelectSecurityType(SecurityTypes.CommonStock);

            Assert.True(page.SeriesClassEnabled);
            Assert.True(page.TickerSymbolEnabled);
            Assert.True(page.StockExchangeEnabled);
            Assert.True(page.SecurityNameEnabled);
            Assert.True(page.NextCertificateNumberEnabled);
            Assert.True(page.DateCreatedEnabled);
            Assert.True(page.ClientSecurityIdEnabled);
            Assert.True(page.OriginalPriceEnabled);
            Assert.True(page.CertificatePrefixEnabled);
            Assert.True(page.ParValueEnabled);
            Assert.True(page.IncludeInBrokerInterfaceEnabled);
            Assert.True(page.GeneratedStockCertificateLinkEnabled);
            Assert.True(page.DefaultMarketPriceCloseEnabled);
            Assert.True(page.DefaultMarketPriceAverageEnabled);
            Assert.False(page.IdNumberEnabled);
            Assert.False(page.ConversionPriceEnabled);
            Assert.False(page.CurrentAuthorizedSharesEnabled);
            Assert.False(page.ConversionSecurityEnabled);
            Assert.False(page.TreasurySharesEnabled);
            Assert.False(page.ConversionSharesEnabled);
            Assert.False(page.TotalOutstandingSharesEnabled);
            Assert.False(page.AdditionalConversionCostPerShareEnabled);
            Assert.False(page.VotingRightsSelected);
            Assert.False(page.CurrentDividendRateEnabled);
            Assert.False(page.PrincipalSumEnabled);
            Assert.False(page.CurrentDividendAmountEnabled);
            Assert.False(page.InterestRateEnabled);
            Assert.False(page.TermInMonthsEnabled);
        }

        [Test]
        [Priority(4)]
        public void NewSecurityNavigateTabs_18079()
        {
            NewSecurity.Load();
            SecurityDetailsTabBar.OpenPrices();
            SecurityDetailsTabBar.OpenAuthorizedShares();
            SecurityDetailsTabBar.OpenSplits();
            SecurityDetailsTabBar.OpenBlackoutPeriods();
            SecurityDetailsTabBar.OpenGeneral();
        }

        [Test]
        [Priority(2)]
        public void FilteringSecurities_TC18062()
        {
            SecuritiesList.Load();
            var ids = SecuritiesList.Grid.GetColumn(SecuritiesColumns.IdNumber);
            var names = SecuritiesList.Grid.GetColumn(SecuritiesColumns.SecurityName);
            var tickers = SecuritiesList.Grid.GetColumn(SecuritiesColumns.TickerSymbol);
            Assert.That(ids, Is.Not.Empty);
            Assert.That(names, Is.Not.Empty);
            Assert.That(tickers, Is.Not.Empty);
            string id = ids[ids.Count / 2];
            string name = names[ids.Count / 2];
            string ticker = tickers.Where(x => !string.IsNullOrEmpty(x)).DefaultIfEmpty("STWD").First();
            SecuritiesList.Grid.FilterReset();
            SecuritiesList.Grid.FilterBySendingKeys(SecuritiesColumns.IdNumber, id);
            Assert.True(SecuritiesList.Grid.Count > 0);
            SecuritiesList.Grid.FilterReset();
            SecuritiesList.Grid.FilterBySendingKeys(SecuritiesColumns.SecurityName, name);
            Assert.True(SecuritiesList.Grid.Count > 0);
            SecuritiesList.Grid.FilterReset();
            SecuritiesList.Grid.FilterBySendingKeys(SecuritiesColumns.TickerSymbol, ticker);
            Assert.True(SecuritiesList.Grid.Count > 0);
        }

        [Test]
        [Priority(2)]
        public void FilteringSecurityPrices_TC18069()
        {
            SecuritiesList.Load();
            SecuritiesList.Open(TestData.SecurityName.OptionShares);
            var pricesPage = SecurityDetailsTabBar.OpenPrices();

            pricesPage.Grid.FilterReset();
            pricesPage.Grid.FilterBySendingKeys(UI.Model.Diablo.Settings.Securities.Tabs.SecurityDetailsPrices.Column.Date, new string[] { "1/1/2015", "1/1/2017" });
            Assert.True(pricesPage.Grid.Count > 0);

            pricesPage.Grid.FilterReset();
            var highPrices = pricesPage.Grid.GetColumn(UI.Model.Diablo.Settings.Securities.Tabs.SecurityDetailsPrices.Column.HighPrice);
            Assert.That(highPrices, Is.Not.Empty);
            string highPrice = decimal.Parse(highPrices[highPrices.Count / 2]).ToString("G0");

            pricesPage.Grid.FilterBySendingKeys(UI.Model.Diablo.Settings.Securities.Tabs.SecurityDetailsPrices.Column.HighPrice, highPrice);
            Assert.True(pricesPage.Grid.Count > 0);

            pricesPage.Grid.FilterReset();
            var averagePrices = pricesPage.Grid.GetColumn(UI.Model.Diablo.Settings.Securities.Tabs.SecurityDetailsPrices.Column.AveragePrice);
            Assert.That(averagePrices, Is.Not.Empty);
            string averagePrice = decimal.Parse(averagePrices[averagePrices.Count / 2]).ToString("G0");

            pricesPage.Grid.FilterBySendingKeys(UI.Model.Diablo.Settings.Securities.Tabs.SecurityDetailsPrices.Column.AveragePrice, averagePrice);
            Assert.True(pricesPage.Grid.Count > 0);
        }

        [Test]
        [Priority(4)]
        public void ExportSecurities_TC18061()
        {
            SecuritiesList.Load();
            SecuritiesList.Grid.FilterReset();
            SecuritiesList.Grid.DeselectAll();
            int rowCount = Math.Min(5, SecuritiesList.Grid.Count);
            for (int rowIndex = 0; rowIndex < rowCount; ++rowIndex)
            {
                SecuritiesList.Grid.SelectRow(rowIndex);
            }
            var gridData = SecuritiesList.Grid.GetData();
            var exportedData = SecuritiesListActions.ExportSelected();
            Assert.That(exportedData.Rows.Count, Is.EqualTo(rowCount));
            for (int rowIndex = 0; rowIndex < rowCount; ++rowIndex)
            {
                var gridRow = gridData.Rows[rowIndex];
                var exportedRow = exportedData.Rows[rowIndex];
                Assert.AreEqual(gridRow[SecuritiesList.Column.SecurityName], exportedRow[SecuritiesList.Column.SecurityName]);
                Assert.AreEqual(gridRow[SecuritiesList.Column.TickerSymbol], exportedRow[SecuritiesList.Column.TickerSymbol]);
                Assert.AreEqual(decimal.Parse((string)gridRow[SecuritiesList.Column.OutstandingShares]), decimal.Parse((string)exportedRow[SecuritiesList.Column.OutstandingShares]));
            }
        }

        [Test]
        [Priority(4)]
        public void OpenSecurityDetailsAndNavigateThroughAllTabsPage_TC18476()
        {
            var name = TestData.SecurityName.OptionShares;

            SecuritiesList.Load();
            var page = SecuritiesList.Open(name);
            Assert.True(SecurityDetailsTabBar.GeneralDisplayed);
            Assert.True(SecurityDetailsTabBar.PricesDisplayed);
            Assert.True(SecurityDetailsTabBar.AuthorizedSharesDisplayed);
            Assert.True(SecurityDetailsTabBar.SplitsDisplayed);
            Assert.True(SecurityDetailsTabBar.BlackoutPeriodsDisplayed);
            Assert.True(page.SecurityTypeDisplayed);

            var prices = SecurityDetailsTabBar.OpenPrices();
            Assert.True(prices.PriceDateFilterDisplayed);

            var authorizedShares = SecurityDetailsTabBar.OpenAuthorizedShares();
            Assert.True(authorizedShares.AddNewButtonDisplayed);

            var splits = SecurityDetailsTabBar.OpenSplits();
            Assert.True(splits.RequestNewButtonDisplayed);

            var blackoutPeriods = SecurityDetailsTabBar.OpenBlackoutPeriods();
            Assert.True(blackoutPeriods.PeriodNameDisplayed);
        }

        [Test]
        [Priority(2)]
        public void OpenNewSecurityPage_TC20562()
        {
            SecuritiesList.Load();
            SecuritiesListActions.NewSecurity();
        }

        [Test]
        // [ActiveBug("Bug 27282: UX - Prices when sorting Date and using a range display shows duplicate values (1 test)")] -- fixed in 16.8
        [Priority(2)]
        public void PricesWhenSortingDateAndUsingRangeDisplayShowsDuplicateValues_TC27283()
        {
            var page = new UI.Model.Diablo.Settings.Securities.Tabs.SecurityDetailsPrices(Driver, output, TestData.SecurityId.OptionShares, SecuredPage);
            var column = "Date";

            var Grid = page.Load().Grid;
            var date = Grid.GetRow(0)[column];
            Grid.FilterBy(column, date, date);
            Assert.AreEqual(1, Grid.Count);
        }

        [Test]
        [Priority(1)]
        public void SecurityTreasurySharesIsNotNegative_TC28360()
        {
            var page = new SecurityDetailsGeneral(Driver, output, TestData.SecurityId.OptionShares, SecuredPage);
            page.Load();

            Assert.True(page.CurrentAuthorizedSharesAsInt >= 0, "CurrentAuthorizedShares >= 0");
            Assert.True(page.TreasurySharesAsInt >= 0, "TreasuryShares >= 0");
            Assert.True(page.TotalOutstandingSharesAsDecimal >= 0, "TotalOutstandingShares >= 0");
            Assert.True(page.ConversionSharesAsInt >= 0, "ConversionShares >= 0");
        }
    }
}
