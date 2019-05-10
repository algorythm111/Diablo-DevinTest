using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;

namespace EM.Tests.UI.Roles
{
    public class SecurityAdmin : BaseDiabloTest
    {
        [Test]
        [Priority(1)]
        [Category(TestCategory.Bvt)]
        // Bug 32190:UX - Login Error Security Admin role only -- must not enable new UI
        public void RoleSecurityAdminLoginAsSingleRoleSingleCompany_TC28568()
        {
            // Per the test case, the user should have single role and single company
            var user = EnvironmentManager.Instance.SecurityAdmin;

            LoginPage.Load();
            LoginPage.EnterUsername(user.Name);
            LoginPage.EnterPassword(user.Password);
            LoginPage.LoginExpectingLegacy();
        }
    }
}
