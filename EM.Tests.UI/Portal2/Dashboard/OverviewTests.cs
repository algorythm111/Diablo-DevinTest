using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core.Factory;

namespace EM.Tests.UI.Portal2.Dashboard
{
    public class OverviewTests : BasePortal2Test
    {
        private List<IAward> awards;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var company = ApiClient.GetCompany(CompanyId);
            company.ParticipantPortalConfiguration.DashboardSettings.ShowChartWidget = true;
            ApiClient.UpdateCompany(company);

            awards = new List<IAward>()
            {
                AwardFactory.CreateISO(EquityHolder.Id),
                AwardFactory.CreateRSA(EquityHolder.Id),
                AwardFactory.CreatePSUM(EquityHolder.Id),
            };

            awards = awards.Select(a => FixtureTemporaryEntities.CreateAndGetAward(a, true)).ToList();
        }

        [Test]
        public void ChartColors()
        {
            Page.Dashboard.Load();
            Assert.That(Page.Dashboard.Data.Select(x => x.Color), Is.Unique);
        }

        [Test]
        public void ChartCount()
        {
            Page.Dashboard.Load();
            Assert.That(Page.Dashboard.Data, Has.Exactly(awards.Count()).Items);
        }

        [TestCase("Item", "shareTypeDisplayVal")]
        [TestCase("Share", "shareCount")]
        [TestCase("EstimatedValue", "shareValue")]
        // [TestCase("ModeledValue", "modeledValue")] //TODO
        public void ChartSort(string propertyName, string sortHeader)
        {
            Page.Dashboard.Load();
            var header = Page.Dashboard.Table.Headers.Single(x => x.SortHeader == sortHeader);

            header.SortAscending();
            Assert.That(header.IsSortedAscending);
            Assert.That(Page.Dashboard.Data, Is.Ordered.By(propertyName).Ascending);

            header.SortDescending();
            Assert.That(header.IsSortedDescending);
            Assert.That(Page.Dashboard.Data, Is.Ordered.By(propertyName).Descending);
        }

        // [Test] // TODO fix
        public void ChartTooltips()
        {
            Page.Dashboard.Load();
            var data = Page.Dashboard.Data.ToList();
            var slice = Page.Dashboard.Slices.ToList();

            data.OrderBy(x => x.Color);
            slice.OrderBy(x => x.Fill);

            var zip = data.Zip(slice, (a, b) => new { a, b });

            foreach (var v in zip)
            {
                var tooltip = v.b.Hover();
                Assert.That(tooltip.Color, Is.EqualTo(v.a.Color));
                Assert.That(tooltip.Key, Is.EqualTo(v.a.Item));
                Assert.That(tooltip.Value, Is.EqualTo(v.a.ShareAsString));
            }
        }
    }
}
