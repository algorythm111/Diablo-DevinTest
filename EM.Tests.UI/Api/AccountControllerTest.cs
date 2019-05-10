using EM.BusinessLogic.Users;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Collections.Generic;
using EM.Tests.Core.Configuration;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.Smoke)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class AccountControllerTest : BaseWebDriverTest
    {
        public AccountControllerTest()
            : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        [Test]
        public void Api_AccountController_GetRoles()
        {
            var roles = ApiClient.GetRoles();
            Assert.That(roles, Has.Count.GreaterThan(0));
            Assert.That(roles, Is.TypeOf<List<Role>>());
        }

        [Test]
        public void Api_AccountController_GetCompanyNames()
        {
            var names = ApiClient.GetCompanyNames();
            Assert.That(names, Has.Count.GreaterThan(0));
            Assert.That(names.Values, Is.All.Not.Null.And.All.Not.Empty);
        }
    }
}
