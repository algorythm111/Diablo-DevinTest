using EM.Tests.Core;
using EM.Tests.UI.Flows;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class CreateGrant4y25 : BaseDiabloTest
    {
        GrantManager creator;

        [TearDown]
        public void TearDown()
        {
            creator?.Delete();
        }

        [Category(TestCategory.Bvt)]
        [Priority(2)]
        [Test]
        public void ISODefaultsEmployee_TC15864()
        {
            var type = "ISO";

            creator = new GrantManager(Driver, SecuredPage)
            {
                VestingTemplate = TestData.VestingTemplateName.FourYear25,
                Plan = TestData.PlanName.AwardPlan,
                EquityHolderCode = TestData.EquityHolderCode.Lskywalker,
            };
            creator.Create(type);
            creator.FilterGrant();
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1));
        }

        [Priority(2)]
        [TestCase(15866, "NQSO")]
        [TestCase(15867, "CSAR")]
        [TestCase(15868, "SSAR")]
        [TestCase(15870, "RSP")]
        [TestCase(15872, "CRSU")]
        [TestCase(15873, "PSS")]
        [TestCase(15875, "CPSU")]
        [TestCase(15876, "PNQ")]
        public void Defaults4y25(int TC, string type)
        {
            var vestTemplate = type == "PNQ" ? TestData.VestingTemplateName.Cliff5Years : TestData.VestingTemplateName.FourYear25;
            creator = new GrantManager(Driver, SecuredPage) { VestingTemplate = vestTemplate, EquityHolderCode = TestData.EquityHolderCode.Lskywalker, };
            creator.Create(type);
            creator.FilterGrant();
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1));
        }
    }
}
