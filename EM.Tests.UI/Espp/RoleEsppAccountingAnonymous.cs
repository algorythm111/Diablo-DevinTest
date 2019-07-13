using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class RoleEsppAccountingAnonymous : BaseDiabloTempCompanyTest
    {
        public RoleEsppAccountingAnonymous() :
            base(LoginRole.ESPPAccountingAnonymous, true)
        { }

        [Test]
        public void RoleESPPAccountingAnonymousDashboard_TC36878()
        {
            DashboardPage.Load();
        }
    }
}
