using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppMisc : BaseDiabloTest
    {
        public EsppMisc()
            : base(LoginRole.ESPPPlanAdmin, true)
        {
        }

        [Test]
        [Priority(2)]
        public void EsppSearchBoxToShowEsppReports_TC33677()
        {
            DashboardPage.Load();
            var matches = DashboardPage.NavBar.SearchBox.EnterText("espp");
            Assert.That(matches, Has.Count.AtLeast(26));
        }

        [TestCase("espp dispositions", "ESPP Dispositions Information Statement")]
        [TestCase("contribution", "EquityHolder Contributions", "Contributions Refunded", "Estimated Contributions")]
        [Priority(2)]
        public void EsppSearchBoxToShowReports_TC33677(string searchText, params string[] expectedResults)
        {
            DashboardPage.Load();
            var matches = DashboardPage.NavBar.SearchBox.EnterText(searchText);
            Assert.That(matches.Select(x => x.Text), Is.EquivalentTo(expectedResults));
        }
    }
}
