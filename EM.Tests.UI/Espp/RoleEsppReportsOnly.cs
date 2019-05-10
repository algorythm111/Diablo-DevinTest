using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class RoleEsppReportsOnly : BaseDiabloTempCompanyTest
    {
        public RoleEsppReportsOnly() :
            base(LoginRole.ESPPReportsOnly, true)
        { }

        [Test]
        public void RoleESPPReportsOnlyDashboard_TC36878()
        {
            DashboardPage.Load();
        }
    }
}
