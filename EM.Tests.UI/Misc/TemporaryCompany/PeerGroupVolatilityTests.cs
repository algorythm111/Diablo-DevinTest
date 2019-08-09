using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.WebApi;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Misc.TemporaryCompany
{
    public class PeerGroupVolatilityTests : BaseDiabloTempCompanyTest
    {
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var companyEntity = Db.Database.BS__EMS_COMPANIES.Single(c => c.COMPANYID == CompanyId);
            companyEntity.PEERGROUPVOLATILITYENABLEDFLAG = "Y";
            Db.Database.SaveChanges();
        }

        [SetUp]
        public void SetUp()
        {
            foreach (var peerGroupProfile in ApiClient.GetPeerGroupProfile())
                ApiClient.DeletePeerGroupProfileTicker(peerGroupProfile.PeerGroupCalcTicker.PeerGroupTickerId).CheckSuccess();

            foreach (var peerGroupVolatility in ApiClient.GetPeerGroupVolatilityRates())
                ApiClient.DeletePeerGroupVolatility(peerGroupVolatility.Id);
        }

        [Test]
        public void PeerGroupVolatilityCalculationWithMultipleTickers_TC40373()
        {
            var tickers = new[]
            {
                "ROFO",
                "PNCOY",
                "AVID",
                "SHCAY",
                "PNCOF",
                "DB",
                "SNE",
                "TUNE",
                "YAMCF",
                "GPS"
            };
            var exchanges = new[]
            {
                "NASDAQ",
                "OTC Bulletin Board - Other OTC",
                "NASDAQ",
                "OTC Bulletin Board - Other OTC",
                "OTC Bulletin Board - Other OTC",
                "New York Stock Exchange",
                "New York Stock Exchange",
                "London Stock Exchange",
                "OTC Bulletin Board - Other OTC",
                "New York Stock Exchange"
            };
            var weights = new[] { 10, 10, 10, 10, 10, 10, 10, 10, 10, 10 };

            DashboardPage.Load();
            ValuationAssumptions.Load().ExpandAll();
            for (int index = 0; index < tickers.Count(); ++index)
            {
                try
                {
                    ValuationAssumptions.AddPeerGroupProfileTickerAndSetWeightingPercent(tickers[index], exchanges[index], weights[index]);
                }
                catch (LoadableComponentException)
                {
                    if (tickers[index] == "PNCOF")
                        Assert.Inconclusive("Bug 44695: PNCOF ticker fails validation in the Peer Group Profile");
                    else
                        throw;
                }
            }
            Assert.That(ValuationAssumptions.PeerGroupProfileGrid.Count, Is.EqualTo(tickers.Count() + 1));

            ValuationAssumptions.EnterPeerGroupVolatilityAsOfDate(DateTime.Today);
            ValuationAssumptions.EnterPeerGroupVolatilityLookbackYears(6.25m);
            ValuationAssumptions.SelectPeerGroupVolatilityFrequency("Daily");
            ValuationAssumptions.AddPeerGroupVolatility();
            Assert.That(ValuationAssumptions.PeerGroupVolatilityRateGrid.Count, Is.EqualTo(1));

            var volatilityCalculationModal = ValuationAssumptions.OpenPeerGroupVolatilityRateCalculation(0);
            Assert.That(volatilityCalculationModal.Items.Select(v => v.TickerSymbol), Is.EquivalentTo(tickers));
            Assert.That(volatilityCalculationModal.Items.Select(v => v.FullVolatility), Is.All.Positive);
        }

        [TestCase("ROFO", "NASDAQ")]
        [TestCase("PNCOY", "OTC Bulletin Board - Other OTC")]
        [TestCase("AVID", "NASDAQ")]
        [TestCase("SHCAY", "OTC Bulletin Board - Other OTC")]
        [TestCase("PNCOF", "OTC Bulletin Board - Other OTC")]
        [TestCase("DB", "New York Stock Exchange")]
        [TestCase("SNE", "New York Stock Exchange")]
        [TestCase("TUNE", "London Stock Exchange")]
        [TestCase("YAMCF", "OTC Bulletin Board - Other OTC")]
        [TestCase("GPS", "New York Stock Exchange")]
        public void DownloadingPricesForPeerGroupVolatility(string ticker, string exchange)
        {
            DashboardPage.Load();
            ValuationAssumptions.Load().ExpandAll();
            try
            {
                ValuationAssumptions.AddPeerGroupProfileTickerAndSetWeightingPercent(ticker, exchange, 100);
            }
            catch (LoadableComponentException)
            {
                if (ticker == "PNCOF")
                    Assert.Inconclusive("Bug 44695: PNCOF ticker fails validation in the Peer Group Profile");
                else
                    throw;
            }
            Assert.That(ValuationAssumptions.PeerGroupProfileGrid.Count, Is.EqualTo(2));

            ValuationAssumptions.EnterPeerGroupVolatilityAsOfDate(DateTime.Today);
            ValuationAssumptions.EnterPeerGroupVolatilityLookbackYears(6.25m);
            ValuationAssumptions.SelectPeerGroupVolatilityFrequency("Daily");
            ValuationAssumptions.AddPeerGroupVolatility();
            Assert.That(ValuationAssumptions.PeerGroupVolatilityRateGrid.Count, Is.EqualTo(1));

            var volatilityCalculationModal = ValuationAssumptions.OpenPeerGroupVolatilityRateCalculation(0);
            var rows = volatilityCalculationModal.DownloadPrices();
            var priceDates = rows.AsEnumerable().Select(r => r.DateField("PriceDate"));
            Assert.That(priceDates.Max(), Is.GreaterThan(DateTime.Today.AddMonths(-1)));
            volatilityCalculationModal.Close();
        }
    }
}
