using EM.BusinessLogic.Securities;
using EM.Entities.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Settings.Accounting.ValuationAssumptions;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Accounting
{
    public class PeerGroupVolatilityTests : BaseDiabloTest
    {
        [Test]
        [Priority(1)]
        public void AddPeerGroupProfile_TC27657()
        {
            var ticker = PublicSecurityCode.Disney.TickerSymbol;
            var page = ValuationAssumptions.Reload().ExpandAll();

            page.PeerGroupProfileGrid.FilterBy("Ticker", ticker);
            if (page.PeerGroupProfileGrid.SelectAllWhereEquals("Ticker", ticker) > 0)
            {
                page.DeleteSelectedTickersAndConfirm();
            }

            page.EnterTickerSymbol(ticker);
            page.SelectStockExchange("-- Find Best Exchange --");
            page.AddPeerGroupProfileTicker();
        }

        [Test]
        [Priority(2)]
        public void AddPeerGroupProfile_TC41761()
        {
            var ticker = PublicSecurityCode.Google.TickerSymbol;
            var exchange = StockExchangeName.NASDAQ;
            var page = ValuationAssumptions.Reload().ExpandAll();

            page.PeerGroupProfileGrid.FilterBy("Ticker", ticker);
            if (page.PeerGroupProfileGrid.SelectAllWhereEquals("Ticker", ticker) > 0)
            {
                page.DeleteSelectedTickersAndConfirm();
            }

            page.EnterTickerSymbol(ticker);
            page.SelectStockExchange(exchange);
            page.AddPeerGroupProfileTicker();

            var rowIndex = page.PeerGroupProfileGrid.IndexOf(r => r[PeerGroupProfileGridColumn.Ticker] == ticker);
            Assert.That(page.PeerGroupProfileGrid.GetRow(rowIndex)[PeerGroupProfileGridColumn.StockExchange] == exchange);

            page.Reload().ExpandAll();
            rowIndex = page.PeerGroupProfileGrid.IndexOf(r => r[PeerGroupProfileGridColumn.Ticker] == ticker);
            Assert.That(page.PeerGroupProfileGrid.GetRow(rowIndex)[PeerGroupProfileGridColumn.StockExchange] == exchange);
        }

        [Test]
        [Priority(1)]
        public void ExpectErrorWhenAddingPeerGroupProfileWithEmptyTicker_TC27657()
        {
            var page = ValuationAssumptions.Reload().ExpandAll();
            var alert = page.AddPeerGroupProfileTickerExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("There are fields missing required for save. See the field(s) indicated below."));
            alert.Close();
        }

        [Test]
        public void EditPeerGroupProfile()
        {
            var ticker = PublicSecurityCode.Disney.TickerSymbol;

            // Load the page
            ValuationAssumptions.Reload().ExpandAll();

            // Select all existing tickers (all the rows except the "Total" one) and delete them
            ValuationAssumptions.PeerGroupProfileGrid.FilterReset();
            if (ValuationAssumptions.PeerGroupProfileGrid.Count > 1)
            {
                for (int row = 0; row < ValuationAssumptions.PeerGroupProfileGrid.Count - 1; ++row)
                    ValuationAssumptions.PeerGroupProfileGrid.SelectRow(row);
                ValuationAssumptions.DeleteSelectedTickersAndConfirm();
            }

            // Add a new ticker
            ValuationAssumptions.EnterTickerSymbol(ticker);
            ValuationAssumptions.SelectStockExchange("-- Find Best Exchange --");
            ValuationAssumptions.AddPeerGroupProfileTicker();
            Assert.That(ValuationAssumptions.PeerGroupProfileGrid.Count, Is.EqualTo(2));

            // Set the weighting percent for the newly added ticker to 100%
            ValuationAssumptions.SetPeerGroupProfileWeightingPercent(0, 100);

            // Wait for the alert and reload the page
            new Alert(Driver).ExpectingSuccess().Load();
            ValuationAssumptions.Reload();
            ValuationAssumptions.PeerGroupProfileGrid.LogRowData();

            // Check that the weighting percent for the ticker is still 100%
            ValuationAssumptions.PeerGroupProfileGrid.FilterReset(PeerGroupProfileGridColumn.Ticker, ticker);
            var weightingPercent = ValuationAssumptions.GetPeerGroupProfileWeightingPercent(0);
            Assert.That(weightingPercent, Is.EqualTo(100));
        }

        [ExcludeBrowser(Browser.Firefox)]
        [Test] // Unstable
        [Priority(1)]
        public void CalculatingPeerGroupVolatility_TC31067()
        {
            DateTime asOfDate = new DateTime(2017, 10, 1);
            const decimal durationYears = 7.6m;
            const string frequency = "Daily";

            // Ensure the peer group profile is valid.
            ResetPeerGroupProfile();

            // Load the Valuation Assumptions page.
            ValuationAssumptions.Load().ExpandAll();

            // Delete all peer group volatility rates that match the one about to be added.
            var rowIndices = GetPeerGroupVolatilityRateRowIndices(asOfDate, durationYears, frequency);
            if (rowIndices.Any())
            {
                rowIndices.ForEach(i => ValuationAssumptions.PeerGroupVolatilityRateGrid.SelectRow(i));
                ValuationAssumptions.DeleteSelectedPeerGroupVolatility();
            }

            // Add a new peer group volatility rate.
            ValuationAssumptions.EnterPeerGroupVolatilityAsOfDate(asOfDate);
            ValuationAssumptions.EnterPeerGroupVolatilityLookbackYears(durationYears);
            ValuationAssumptions.SelectPeerGroupVolatilityFrequency(frequency);
            ValuationAssumptions.AddPeerGroupVolatility();

            // Find the added row in the grid and read the calculated volatility.
            var row = GetPeerGroupVolatilityRateRows(asOfDate, durationYears, frequency).First();
            string weightedAverageVolatility = row.Field<string>(PeerGroupVolatilityRateGridColumn.WeightedAverageVolatility);

            // Open the Peer Group Volatility modal dialog by clicking on the added row.
            var rowIndex = GetPeerGroupVolatilityRateRowIndices(asOfDate, durationYears, frequency).First();
            PeerGroupVolatilityModal dialog = ValuationAssumptions.OpenPeerGroupVolatilityRateCalculation(rowIndex);
            dialog.Load();
            // Verify that the volatility in the dialog is equal to the volatility in the grid.
            Assert.That(dialog.WeightedVolatility, Is.EqualTo(weightedAverageVolatility));
            // Download prices for subsequent comparisons.
            DataTable downloadedPrices = dialog.DownloadPrices();
            dialog.Close();

            // Add another peer group volatility rate with the same parameters.
            ValuationAssumptions.EnterPeerGroupVolatilityAsOfDate(asOfDate);
            ValuationAssumptions.EnterPeerGroupVolatilityLookbackYears(durationYears);
            ValuationAssumptions.SelectPeerGroupVolatilityFrequency(frequency);
            ValuationAssumptions.AddPeerGroupVolatility();

            // Verify that the calculated volatilities in the added rows are equal.
            var rows = GetPeerGroupVolatilityRateRows(asOfDate, durationYears, frequency);

            //Assert.All(rows, r => Assert.AreEqual(weightedAverageVolatility, row.Field<string>(PeerGroupVolatilityRateGridColumn.WeightedAverageVolatility)));
            foreach (var rr in rows)
            {
                Assert.That(rr.Field<string>(PeerGroupVolatilityRateGridColumn.WeightedAverageVolatility), Is.EqualTo(weightedAverageVolatility));
            }

            // Open a dialog for each of the added rows.
            rowIndices = GetPeerGroupVolatilityRateRowIndices(asOfDate, durationYears, frequency);
            foreach (int index in rowIndices)
            {
                dialog = ValuationAssumptions.OpenPeerGroupVolatilityRateCalculation(index);
                dialog.Load();
                // Verify that the volatility in the dialog is equal to the initially calculated volatility.
                Assert.That(dialog.WeightedVolatility, Is.EqualTo(weightedAverageVolatility));
                DataTable newDownloadedPrices = dialog.DownloadPrices();
                // Verify that the prices are the same as those downloaded after the first row was added.
                var tablesAreEqual = newDownloadedPrices.AsEnumerable()
                    .Zip(downloadedPrices.AsEnumerable(), (row1, row2) => row1.ItemArray.SequenceEqual(row2.ItemArray))
                    .All(x => x);
                Assert.True(tablesAreEqual);
                dialog.Close();
            }

            // Delete all added rows.
            rowIndices = GetPeerGroupVolatilityRateRowIndices(asOfDate, durationYears, frequency);
            rowIndices.ForEach(i => ValuationAssumptions.PeerGroupVolatilityRateGrid.SelectRow(i));
            ValuationAssumptions.DeleteSelectedPeerGroupVolatility();
        }

        private IEnumerable<int> GetPeerGroupVolatilityRateRowIndices(DateTime asOfDate, decimal durationYears, string frequency)
        {
            var gridData = ValuationAssumptions.PeerGroupVolatilityRateGrid.GetData();
            return gridData.AsEnumerable()
                .Select((Row, Index) => new { Row, Index })
                .Where(item => DiabloHelper.ParseDate(item.Row.Field<string>(PeerGroupVolatilityRateGridColumn.CalculationEndDate)) == asOfDate)
                .Where(item => decimal.Parse(item.Row.Field<string>(PeerGroupVolatilityRateGridColumn.DurationYears)) == durationYears)
                .Where(item => item.Row.Field<string>(PeerGroupVolatilityRateGridColumn.Frequency) == frequency)
                .Select(item => item.Index);
        }

        private IEnumerable<DataRow> GetPeerGroupVolatilityRateRows(DateTime asOfDate, decimal durationYears, string frequency)
        {
            var gridData = ValuationAssumptions.PeerGroupVolatilityRateGrid.GetData();
            return gridData.AsEnumerable()
                .Where(r => DiabloHelper.ParseDate(r.Field<string>(PeerGroupVolatilityRateGridColumn.CalculationEndDate)) == asOfDate)
                .Where(r => decimal.Parse(r.Field<string>(PeerGroupVolatilityRateGridColumn.DurationYears)) == durationYears)
                .Where(r => r.Field<string>(PeerGroupVolatilityRateGridColumn.Frequency) == frequency);
        }

        /// <summary>
        /// In order to add a peer group volatility rate, the weighting percents in the peer group profile must add up to 100.
        /// This method deletes all existing peer companies and adds a single company with weighting percent equal to 100.
        /// </summary>
        private void ResetPeerGroupProfile()
        {
            log.Debug($"[{GetType().Name}.ResetPeerGroupProfile()] Start");

            var peerGroupProfileList = ApiClient.GetPeerGroupProfile();
            foreach (var peerGroupProfile in peerGroupProfileList)
                ApiClient.DeletePeerGroupProfileTicker(peerGroupProfile.PeerGroupCalcTicker.PeerGroupTickerId).CheckSuccess();

            ApiClient.AddProfileTicker("find", "NOK").CheckSuccess();
            var peerGroupProfileId = ApiClient.GetPeerGroupProfile().Single().Id;
            ApiClient.UpdatePeerGroupProfile(peerGroupProfileId, 100).CheckSuccess();

            ValuationAssumptions.Reload().ExpandAll();

            ValuationAssumptions.PeerGroupProfileGrid.LogRowData();
            log.Debug($"[{GetType().Name}.ResetPeerGroupProfile()] End");
        }
    }
}
