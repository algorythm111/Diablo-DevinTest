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
    [Category(TestCategory.BamlAndNonBaml)]
    public class ValuationAssumptionsTests : BaseDiabloTest
    {
        [Test]
        [Priority(4)]
        public void ValuationAssumptionsAddNew_TC18135()
        {
            var expGroup = "--ALL--";
            var date = new DateTime(2016, 1, 1);
            var vestPeriod = "--ALL--";
            var expectedTerm = 7;
            // var daysAfterVest = 0; // TODO why field disabled?

            foreach (var id in ApiClient.GetExpectedLives().Select(el => el.Id))
                ApiClient.DeleteExpectedLife(id);

            var page = ValuationAssumptions.Reload().ExpandAll();
            page.AddNewExpectedTerm(expGroup, date, vestPeriod, expectedTerm, null);

            var n = page.ExpectedTermGrid.SelectAllWhere("Experience Group", expGroup);
            Assert.That(n, Is.EqualTo(1));
        }

        [TestCase("--ALL--", 1, null)]
        [TestCase("--ALL--", null, 3)]
        [TestCase("0.67", 5, null)]
        [Priority(2)]
        public void ValuationAssumptionsExpectedTermColumns_TC28851(string vestingPeriods, decimal? expectedTerm, decimal? daysAfterVest)
        {
            string experienceGroupName = GetNextName();
            DateTime asOfDate = new DateTime(2016, 1, 1);

            TestTemporaryEntities.CreateLookup(LookupCategory.ExperienceGroup, experienceGroupName, experienceGroupName);

            ValuationAssumptions.Reload().ExpandAll();
            ValuationAssumptions.AddNewExpectedTerm(experienceGroupName, asOfDate, vestingPeriods, expectedTerm, daysAfterVest);

            var row = ValuationAssumptions.ExpectedTermGrid.GetData().AsEnumerable().Single(r => r.StringField(ExpectedTermGridColumn.ExperienceGroup) == experienceGroupName);
            Assert.That(row.DateField(ExpectedTermGridColumn.EffectiveDate), Is.EqualTo(asOfDate));
            Assert.That(row.StringField(ExpectedTermGridColumn.VestingPeriod), Is.EqualTo(vestingPeriods));
            if (expectedTerm != null)
                Assert.That(row.DecimalField(ExpectedTermGridColumn.ExpectedTerm), Is.EqualTo(expectedTerm));
            else
                Assert.That(row.StringField(ExpectedTermGridColumn.ExpectedTerm), Is.Empty);
            if (daysAfterVest != null)
                Assert.That(row.DecimalField(ExpectedTermGridColumn.DaysAfterVest), Is.EqualTo(daysAfterVest));
            else
                Assert.That(row.StringField(ExpectedTermGridColumn.DaysAfterVest), Is.Empty);
        }

        [Test]
        [Priority(4)]
        public void ValuationAssumptionsDelete_TC18136()
        {
            var expGroup = "--ALL--";
            var date = new DateTime(2016, 1, 1);
            var vestPeriod = "--ALL--";
            var expectedTerm = 7;
            // var daysAfterVest = 0; // TODO why field disabled?

            foreach (var id in ApiClient.GetExpectedLives().Select(el => el.Id))
                ApiClient.DeleteExpectedLife(id);

            var page = ValuationAssumptions.Reload().ExpandAll();
            page.AddNewExpectedTerm(expGroup, date, vestPeriod, expectedTerm, null);

            var n = page.ExpectedTermGrid.SelectAllWhere("Experience Group", expGroup);
            Assert.That(n, Is.EqualTo(1));

            page.DeleteSelectedExpectedTermAndConfirm();
            n = page.ExpectedTermGrid.SelectAllWhere("Experience Group", expGroup);
            Assert.That(n, Is.EqualTo(0));
        }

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

        [Test]
        [Priority(1)]
        public void AddingMultipleVolatilityRates_TC31105()
        {
            // Create a separate security for this test in order to avoid interference 
            // with volatility rates created by other tests. The three volatility rates 
            // created here must be the only ones connected to the security.
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            FixtureTemporaryEntities.CreatePlan(plan);

            // Create a temporary equity holder in order to find the right row in the report by EquityHolderCode.
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // If the Valuation Assumptions page is already opened, the newly created security 
            // will not be present in the combo box. So the page needs to be reloaded.
            ValuationAssumptions.Reload().ExpandAll();
            ValuationAssumptions.EnterVolatilityRateEffectiveDate("1/1/2017");
            ValuationAssumptions.EnterVolatilityRateExpectedTerm("--ALL--");
            ValuationAssumptions.EnterVolatilityRatePercentage("80");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);
            ValuationAssumptions.AddNewVolatilityRate();

            ValuationAssumptions.EnterVolatilityRateEffectiveDate("2/1/2017");
            ValuationAssumptions.EnterVolatilityRateExpectedTerm("--ALL--");
            ValuationAssumptions.EnterVolatilityRatePercentage("85");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);
            ValuationAssumptions.AddNewVolatilityRate();

            ValuationAssumptions.EnterVolatilityRateEffectiveDate("3/1/2017");
            ValuationAssumptions.EnterVolatilityRateExpectedTerm("--ALL--");
            ValuationAssumptions.EnterVolatilityRatePercentage("90");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);
            ValuationAssumptions.AddNewVolatilityRate();

            var awardCreator = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = plan.PlanName,
                GrantDate = "3/1/2017"
            };
            awardCreator.CreateNqso();
            awardCreator.Activate();

            ReportsList.Load();
            var reportLaunchPage = ReportsList.Open("Option Grants - Fair Value - by Award Type");
            reportLaunchPage.SelectPeriod("Exact Dates");
            ReportsLauncher report = ReportLaunchActions.RunStandard();
            var participantColumn = report.GetColumn("Participant ID").ToList();
            var volatilityRateColumn = report.GetColumn("VolatilityRate");
            var rowIndex = participantColumn.IndexOf(equityHolder.EquityHolderCode);
            Assert.True(rowIndex >= 0);

            var volatilityRate = decimal.Parse(volatilityRateColumn[rowIndex]);
            Assert.That(volatilityRate, Is.EqualTo(90).Within(0.01));
        }

        [Test]
        [Priority(2)]
        public void AddingMultipleVolatilityRates_TC29261()
        {
            // Create a separate security for this test in order to avoid interference 
            // with volatility rates created by other tests. The two volatility rates 
            // created here must be the only ones connected to the security.
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            FixtureTemporaryEntities.CreatePlan(plan);

            // Create a temporary equity holder in order to find the right row in the report by EquityHolderCode.
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // If the Valuation Assumptions page is already opened, the newly created security 
            // will not be present in the combo box. So the page needs to be reloaded.
            ValuationAssumptions.Reload().ExpandAll();
            ValuationAssumptions.EnterVolatilityRateEffectiveDate("1/1/2010");
            ValuationAssumptions.EnterVolatilityRateExpectedTerm("--ALL--");
            ValuationAssumptions.EnterVolatilityRatePercentage("100");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);
            ValuationAssumptions.AddNewVolatilityRate();

            var awardCreator = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = plan.PlanName,
                GrantDate = "1/1/2017"
            };
            awardCreator.CreateNqso();
            awardCreator.Activate();

            ReportsList.Load();
            var reportLaunchPage = ReportsManager.Load(ReportsEnum.OptionGrantsFairValuebyAwardType);
            reportLaunchPage.SelectPeriod("Exact Dates");

            ReportsLauncher report = ReportLaunchActions.RunStandard();
            var participantColumn = report.GetColumn("Participant ID").ToList();
            var volatilityRateColumn = report.GetColumn("VolatilityRate");
            var rowIndex = participantColumn.IndexOf(equityHolder.EquityHolderCode);
            Assert.That(rowIndex, Is.AtLeast(0));
            var volatilityRate = decimal.Parse(volatilityRateColumn[rowIndex]);
            Assert.That(volatilityRate, Is.EqualTo(100).Within(0.01));
            report.Dispose();

            ValuationAssumptions.Load().ExpandAll();
            ValuationAssumptions.EnterVolatilityRateEffectiveDate("1/1/2015");
            ValuationAssumptions.EnterVolatilityRateExpectedTerm("--ALL--");
            ValuationAssumptions.EnterVolatilityRatePercentage("75");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);
            ValuationAssumptions.AddNewVolatilityRate();

            ReportsList.Load();
            reportLaunchPage = ReportsManager.Load(ReportsEnum.OptionGrantsFairValuebyAwardType);
            reportLaunchPage.SelectPeriod("Exact Dates");

            report = ReportLaunchActions.RunStandard();
            participantColumn = report.GetColumn("Participant ID").ToList();
            volatilityRateColumn = report.GetColumn("VolatilityRate");
            rowIndex = participantColumn.IndexOf(equityHolder.EquityHolderCode);
            Assert.That(rowIndex, Is.AtLeast(0));
            volatilityRate = decimal.Parse(volatilityRateColumn[rowIndex]);
            Assert.That(volatilityRate, Is.EqualTo(75).Within(0.01));
            report.Dispose();
        }

        [Test]
        [Priority(1)]
        public void VolatilityRatesOnSameDateButDifferentTerms_TC33961()
        {
            var today = DateTime.Today;
            var term1 = "0.08";
            var term2 = "0.67";

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            ValuationAssumptions.Reload().ExpandAll();
            ValuationAssumptions.EnterVolatilityRateEffectiveDate(today);
            ValuationAssumptions.EnterVolatilityRateExpectedTerm(term1);
            ValuationAssumptions.EnterVolatilityRatePercentage("2");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);
            ValuationAssumptions.AddNewVolatilityRate();
            ValuationAssumptions.EnterVolatilityRateEffectiveDate(today);
            ValuationAssumptions.EnterVolatilityRateExpectedTerm(term2);
            ValuationAssumptions.EnterVolatilityRatePercentage("3");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);
            ValuationAssumptions.AddNewVolatilityRate();
        }

        [ExcludeBrowser(Browser.Firefox)]
        [Test]
        [Priority(1)]
        public void CalculatingStatisticalVolatilityRate_TC30387()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            // The security must have at least three prices in the specified date range 
            // in order for the calculated statistical volatility not to be zero.
            security.MarketPrices.Add(new MarketPrice()
            {
                LowPrice = 1,
                AveragePrice = 2,
                ClosePrice = 2,
                DefaultPrice = 2,
                HighPrice = 5,
                PriceDate = new DateTime(2017, 1, 1)
            });
            security.MarketPrices.Add(new MarketPrice()
            {
                LowPrice = 8,
                AveragePrice = 17,
                ClosePrice = 17,
                DefaultPrice = 17,
                HighPrice = 20,
                PriceDate = new DateTime(2015, 1, 1)
            });
            security.MarketPrices.Add(new MarketPrice()
            {
                LowPrice = 3,
                AveragePrice = 5,
                ClosePrice = 5,
                DefaultPrice = 5,
                HighPrice = 10,
                PriceDate = new DateTime(2013, 1, 1)
            });
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            // If the Valuation Assumptions page is already opened, the newly created security 
            // will not be present in the combo box. So the page needs to be reloaded.
            ValuationAssumptions.Reload().ExpandAll();
            ValuationAssumptions.EnterVolatilityRateEffectiveDate("10/2/2017");
            ValuationAssumptions.EnterVolatilityRateExpectedTerm("--ALL--");
            ValuationAssumptions.EnterVolatilityRatePercentage("85");
            ValuationAssumptions.EnterVolatilityRateSecurity(security.SecurityName);

            StatisticalVolatilityCalculationDialog dialog = ValuationAssumptions.OpenVolatilityCalculation();
            dialog.SetYearsBeforeAsOfDate("6.0787");
            dialog.Calculate();
            Assert.That(dialog.StatisticalVolatility, Is.Not.EqualTo(""));
            var statisticalVolatility = decimal.Parse(dialog.StatisticalVolatility);
            Assert.That(statisticalVolatility, Is.Not.EqualTo(0));
            Assert.That(int.Parse(dialog.NumberOfPricesConsidered), Is.Not.EqualTo(0));
            Assert.That(decimal.Parse(dialog.AveragePrice), Is.Not.EqualTo(0));
            Assert.That(dialog.DateRangeFrom, Is.Not.EqualTo(""));
            Assert.That(dialog.DateRangeTo, Is.Not.EqualTo(""));

            var pricingCsv = dialog.DownloadPricingDetails();
            Assert.That(pricingCsv.Columns["PRICEDATE"], Is.Not.Null);
            Assert.That(pricingCsv.Columns["PRICE"], Is.Not.Null);
            Assert.That(pricingCsv.Rows.Count, Is.Not.EqualTo(0));

            dialog.UseCalculatedValue();
            Assert.That(decimal.Parse(ValuationAssumptions.VolatilityStatisticalPercentage), Is.EqualTo(statisticalVolatility));

            ValuationAssumptions.AddNewVolatilityRate();
            ValuationAssumptions.VolatilityRateGrid.FilterReset();
            ValuationAssumptions.VolatilityRateGrid.FilterBy("Security", security.SecurityName);
            var cellTexts = ValuationAssumptions.VolatilityRateGrid.GetColumn("Statistical Volatility Percentage");
            Assert.That(cellTexts, Has.Exactly(1).Items);
            Assert.That(decimal.Parse(cellTexts.Single()), Is.EqualTo(statisticalVolatility));

            ValuationAssumptions.VolatilityRateGrid.SelectAllWhereEquals("Security", security.SecurityName);
            ValuationAssumptions.DeleteSelectedVolatilityRate();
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
