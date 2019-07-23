using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.OldPortal;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    public class CustomerServiceRep : BaseDiabloTest
    {
        [Test]
        [Priority(1)]
        public void CanSearchParticipantWithNoFirstLastNameInCsrRole_TC28806()
        {
            var role = LoginRole.CustomerServiceRep;
            Assume.That(ApiClient.GetRoles().Select(x => x.Name), Does.Contain(role.GetDescription()), "Missing role: " + role);

            var name = GetNextName();

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.OwnerName = name;
            equityHolder.FirstName = "";
            equityHolder.LastName = "";
            equityHolder.MiddleName = "";
            equityHolder.NickName = "";
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            LoginPage.Reload();
            LoginPage.EnterUsername(Username);
            LoginPage.EnterPassword(Password);
            var signInProfile = LoginPage.Login();
            signInProfile.SelectRole(role);
            signInProfile.SelectCompany(CompanyName);
            signInProfile.SelectProxyCompany(CompanyName);
            signInProfile.EnterProxyEquityholders(name, equityHolder.EquityHolderCode);
            signInProfile.ContinueToPortal().OldPortal();
            var accountText = new PortalNavBar(Driver).HeaderMenuText;
            Assert.That(accountText, Does.Contain(CompanyName));
        }
    }
}
