using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Model.Portal2;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;

namespace EM.Tests.UI.Portal2.Portfolio
{
    public class PortfolioSortTests : BasePortal2Test
    {
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var awards = new List<IAward>()
            {
                // Stock Options
                AwardFactory.CreateISO(EquityHolder.Id),
                AwardFactory.CreateNQSO(EquityHolder.Id),
                AwardFactory.CreateCSAR(EquityHolder.Id),
                AwardFactory.CreateSSAR(EquityHolder.Id),

                // Restricted Awards
                AwardFactory.CreateRSA(EquityHolder.Id),
                AwardFactory.CreateCRSU(EquityHolder.Id),
                AwardFactory.CreateRSU(EquityHolder.Id),

                // Performance Options
                AwardFactory.CreatePNQ(EquityHolder.Id),
                AwardFactory.CreatePNQ(EquityHolder.Id),
                AwardFactory.CreatePNQ(EquityHolder.Id),

                // Performance Awards
                AwardFactory.CreatePSUM(EquityHolder.Id),
                AwardFactory.CreatePSUM(EquityHolder.Id),
                AwardFactory.CreatePSUM(EquityHolder.Id),

                // Cash dividends - no sorting
            };

            foreach (var award in awards)
            {
                award.SetSharesGranted(StaticRandom.GetInt(1, 1000));
                award.SetPrice(StaticRandom.GetDecimal(1, 100));
            }

            awards = awards.Select(a => FixtureTemporaryEntities.CreateAndGetAward(a, true)).ToList();
        }

        // Stock Options
        [TestCase("StockOptions", "GrantNumber", "grantnumber")]
        [TestCase("StockOptions", "GrantDate", "grantdate")]
        [TestCase("StockOptions", "GrantType", "granttype")]
        [TestCase("StockOptions", "GrantPrice", "exerciseprice")]
        [TestCase("StockOptions", "Plan", "plan")]
        [TestCase("StockOptions", "Granted", "sharesgranted")]
        [TestCase("StockOptions", "Cancelled", "sharescancelled")]
        [TestCase("StockOptions", "Exercisable", "exercisable")]
        [TestCase("StockOptions", "Unvested", "unvested")]
        [TestCase("StockOptions", "CurrentMarketValue", "orig_currentfmv")]

        // Restricted Awards
        [TestCase("RestrictedAwards", "GrantNumber", "grantnumber")]
        [TestCase("RestrictedAwards", "GrantDate", "grantdate")]
        [TestCase("RestrictedAwards", "GrantType", "granttype")]
        //[TestCase("RestrictedAwards", "GrantPrice", "exerciseprice")] - no sorting for this column
        [TestCase("RestrictedAwards", "Plan", "plan")]
        [TestCase("RestrictedAwards", "Granted", "sharesgranted")]
        //[TestCase(""RestrictedAwards, "Cancelled", "sharescancelled")] // TODO incorrect selector?
        [TestCase("RestrictedAwards", "Exercisable", "exercisable")]
        [TestCase("RestrictedAwards", "Unvested", "unvested")]
        [TestCase("RestrictedAwards", "CurrentMarketValue", "orig_currentfmv")]

        // Performance Options
        [TestCase("PerformanceOptions", "GrantNumber", "grantnumber")]
        [TestCase("PerformanceOptions", "GrantType", "granttype")]
        [TestCase("PerformanceOptions", "GrantDate", "grantdate")]
        [TestCase("PerformanceOptions", "SharesGranted", "sharesgranted")]
        [TestCase("PerformanceOptions", "Unvested", "unvested")]
        [TestCase("PerformanceOptions", "Exercised", "exercised")]
        [TestCase("PerformanceOptions", "Exercisable", "exercisable")]
        [TestCase("PerformanceOptions", "Exerciseprice", "exerciseprice")]

        // Performance Awards
        [TestCase("PerformanceAwards", "GrantNumber", "grantnumber")]
        [TestCase("PerformanceAwards", "GrantType", "granttype")]
        [TestCase("PerformanceAwards", "GrantDate", "grantdate")]
        [TestCase("PerformanceAwards", "SharesGranted", "sharesgranted")]
        //[TestCase("PerformanceAwards", "EarnableShares", "earnableShares")] - no sorting for this column
        [TestCase("PerformanceAwards", "Exercised", "exercised")]
        //[TestCase("PerformanceAwards", "SharesCancelled", "sharescancelled")] // TODO column missing, prepare data?
        public void Sort(string tableName, string propertyName, string sortHeader)
        {
            var page = Page.Portfolio.Load();
            var table = (ITable<object>)page.GetType().GetProperty(tableName).GetValue(page);
            var header = table.Headers.Single(x => x.SortHeader == sortHeader);

            header.SortAscending();
            Assert.That(header.IsSortedAscending);
            Assert.That(table.Records, Is.Ordered.By(propertyName).Ascending);

            header.SortDescending();
            Assert.That(header.IsSortedDescending);
            Assert.That(table.Records, Is.Ordered.By(propertyName).Descending);
        }
    }
}
