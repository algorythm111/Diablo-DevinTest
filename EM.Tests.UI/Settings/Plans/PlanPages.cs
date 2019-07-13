using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System.Linq;

namespace EM.Tests.UI.Settings.Plans
{
    public class PlanPages : BaseDiabloTest
    {
        [Test]
        [Priority(1)]
        public void NewPlanTaxPaymentSettingsDoesNotContainCrsuRelease_TC27249()
        {
            var page = new PlanDetailsTransactions(Driver, output, SecuredPage).Load();
            var configs = page.TaxPaymentConfigs;
            var crsuConfigs = configs.Where(c => c.Label == AwardType.CRSU.GetDescription());
            Assert.That(crsuConfigs, Is.Not.Empty);
            // Assert.All(crsuConfigs, c => Assert.DoesNotContain("release", c.Name, StringComparison.OrdinalIgnoreCase));
            Assert.That(crsuConfigs.Select(x => x.Name), Is.All.Not.Contain("release").IgnoreCase);
        }
    }
}
