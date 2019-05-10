using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Roles
{
    //TODO remove tests for this role since it's dead?
    public class SAForUserManagement : BaseDiabloTempCompanyTest
    {
        public SAForUserManagement() :
            base(LoginRole.SAForUserManagement, true)
        { }

        [Test]
        public void RoleSAForUserManagementDashboard()
        {
            LoginPage.Load();
            var singInProfile = LoginPage.Login(Username, Password);
            singInProfile.SelectRole(Role);
            singInProfile.ContinueToDashboard();
        }
    }
}
