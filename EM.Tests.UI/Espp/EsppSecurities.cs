using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Securities;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppSecurities : BaseDiabloTest
    {
        public EsppSecurities()
            : base(LoginRole.ESPPPlanAdmin, true) { }

        [Test]
        [Priority(2)]
        public void EsppSecurityListNewSecurityActionRemoved_TC34834()
        {
            DashboardPage.Load();
            DashboardPage.NavBar.Securities();

            Assert.Multiple(() =>
            {
                Assert.That(Driver.FindElementsBySubText("export selected"), Is.Not.Empty);
                Assert.That(Driver.FindElementsBySubText("new security"), Is.Empty);
            });
        }

        [Test]
        [Priority(100)]
        public void EsppSecurityListFilter()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);
            security = ApiClient.GetSecurity(security.Id);

            var filter = new Dictionary<string, string[]>()
            {
                { SecuritiesList.Column.SecurityName, new [] { security.SecurityName } },
            };

            DashboardPage.Load();
            SecuritiesList.Reload();
            SecuritiesList.Grid.FilterReset(filter);
            Assert.That(SecuritiesList.Grid.Count, Is.EqualTo(1));
            var row = SecuritiesList.Grid.GetRow(0);
            Assert.That(row[SecuritiesList.Column.IdNumber], Is.EqualTo(security.SequenceNumber.ToString()));
            Assert.That(row[SecuritiesList.Column.SecurityName], Is.EqualTo(security.SecurityName));
            Assert.That(row[SecuritiesList.Column.TickerSymbol], Is.EqualTo(security.TickerSymbol));
            Assert.That(DiabloHelper.ParseDate(row[SecuritiesList.Column.DateCreated]), Is.EqualTo(security.DateCreated));
        }

        [Test]
        [Priority(2)]
        public void EsppSecurityOpen_TC34055_TC34761()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock, GetNextName());
            security.MarketPrices = SecurityFactory.CreateRandomMarketPrices(DateTime.Today.AddDays(-7), DateTime.Today);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var filter = new Dictionary<string, string[]>()
            {
                { SecuritiesList.Column.SecurityName, new [] { security.SecurityName } },
            };

            SecuritiesList.Reload();
            SecuritiesList.Grid.FilterReset(filter);
            Assert.That(SecuritiesList.Grid.Count, Is.EqualTo(1));
            var prices = SecuritiesList.OpenExpectingPrices(0);
            Assert.Throws<NoSuchElementException>(() => prices.AddNew());
            Assert.That(prices.Grid.Count, Is.EqualTo(security.MarketPrices.Count));

            for (int i = 0; i < prices.Grid.Count; i++)
            {
                var row = prices.Grid.GetRow(i);
                var date = DiabloHelper.ParseDate(row[SecurityDetailPrices.Column.Date]);
                var marketPrice = security.MarketPrices.Single(x => x.PriceDate == date);
                Assert.That(decimal.Parse(row[SecurityDetailPrices.Column.HighPrice]), Is.EqualTo(marketPrice.HighPrice));
                Assert.That(decimal.Parse(row[SecurityDetailPrices.Column.LowPrice]), Is.EqualTo(marketPrice.LowPrice));
                Assert.That(decimal.Parse(row[SecurityDetailPrices.Column.AveragePrice]), Is.EqualTo(marketPrice.AveragePrice));
                Assert.That(decimal.Parse(row[SecurityDetailPrices.Column.ClosePrice]), Is.EqualTo(marketPrice.ClosePrice));
                Assert.That(decimal.Parse(row[SecurityDetailPrices.Column.SpecialPrice]), Is.EqualTo(marketPrice.SpecialPrice));
            }
        }

        [Test]
        [Priority(2)]
        public void EsppSecurityFilterPrices_TC34761()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock, GetNextName());
            security.MarketPrices = SecurityFactory.CreateRandomMarketPrices(DateTime.Today.AddMonths(-1), DateTime.Today);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var securityDetailPrices = new SecurityDetailPrices(Driver, security.Id, SecuredPage);
            securityDetailPrices.Load();

            var marketPrice = security.MarketPrices.First();

            var filter = new Dictionary<string, string[]>()
            {
                {SecurityDetailPrices.Column.Date, new [] { DiabloHelper.Date(marketPrice.PriceDate.AddDays(-1)), DiabloHelper.Date(marketPrice.PriceDate.AddDays(1)) } },
                {SecurityDetailPrices.Column.HighPrice, new [] { marketPrice.HighPrice.ToString() } },
                {SecurityDetailPrices.Column.LowPrice, new [] { marketPrice.LowPrice.ToString() } },
                {SecurityDetailPrices.Column.ClosePrice, new [] { marketPrice.ClosePrice.ToString() } },
                {SecurityDetailPrices.Column.SpecialPrice, new [] { marketPrice.SpecialPrice.ToString() } },
            };

            securityDetailPrices.Grid.FilterReset(filter);
            Assert.That(securityDetailPrices.Grid, Has.Count.EqualTo(1));
        }
    }
}
