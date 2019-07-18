using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;

namespace EM.Tests.UI.Roles
{
    public class Section16Admin : BaseDiabloTest
    {
        [Priority(100)]
        [TestCase(true)]
        [TestCase(false)]
        [Category(TestCategory.Bvt)]
        public void RoleSection16AdminLogin(bool useNewUx)
        {
            var role = LoginRole.Section16Admin;

            var companyRoleEntry = Db.Database.BS__EMS_COMPANY_ROLES.Single(x => x.ROLEID == (int)role && x.COMPANYID == CompanyId);
            companyRoleEntry.USENEWUX = useNewUx ? "Y" : "N";
            Db.Database.SaveChanges();

            LoginPage.Load();
            LoginPage.EnterUsername(Username);
            LoginPage.EnterPassword(Password);
            var profile = LoginPage.Login();
            profile.SelectRole(role);
            profile.SelectCompany(CompanyName);

            if (useNewUx)
            {
                profile.ContinueToDashboard();
            }
            else
            {
                profile.ContinueToLegacy();
            }
        }

        [Test]
        public void RoleSection16AdminHelpInNavBar_TC42757()
        {
            var role = LoginRole.Section16Admin;

            var companyRoleEntry = Db.Database.BS__EMS_COMPANY_ROLES.Single(x => x.ROLEID == (int)role && x.COMPANYID == CompanyId);
            companyRoleEntry.USENEWUX = "N";
            Db.Database.SaveChanges();

            LoginPage.Load();
            LoginPage.EnterUsername(Username);
            LoginPage.EnterPassword(Password);
            var profile = LoginPage.Login();
            profile.SelectRole(role);
            profile.SelectCompany(CompanyName);
            var legacyHome = profile.ContinueToLegacy();

            Assert.That(legacyHome.NavBar.Items, Does.Contain("Help"));
        }
    }
}
