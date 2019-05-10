using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using NUnit.Framework;

namespace EM.Tests.UI.Portal2.Header
{
    public class CsrTests : BasePortal2Test
    {
        private static readonly LoginRole role = LoginRole.CustomerServiceRep;
        private static readonly string loginId = EnvironmentManager.Instance.MultipleRolesRW.Name;
        private static readonly string password = EnvironmentManager.Instance.MultipleRolesRW.Password;

        private Pages page;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            page = new Pages(Driver, loginId, password, EquityHolder.EquityHolderCode, (int)role, CompanyId, CompanyId, EquityHolder.Id);
        }

        [Test]
        public void ChangeRole()
        {
            page.Dashboard.Load();
            Assert.That(page.Dashboard.NavBar.ChangeRoleDisplayed);
            var signInProfilePage = page.Dashboard.NavBar.ChangeRole();

            Assert.That(signInProfilePage.SelectedRoleAsEnum, Is.EqualTo(role));
            Assert.That(signInProfilePage.SelectedCompanyId, Is.EqualTo(CompanyId));
            Assert.That(signInProfilePage.SelectedProxyCompanyId, Is.EqualTo(CompanyId));

            signInProfilePage.EnterProxyEquityholders(EquityHolder.EquityHolderCode, EquityHolder.EquityHolderCode);
            signInProfilePage.ContinueToPortal();
        }

        [Test]
        public void ChangeParticipant()
        {
            page.Dashboard.Load();
            Assert.That(page.Dashboard.NavBar.ChangeParticipantDisplayed);
            var signInProfilePage = page.Dashboard.NavBar.ChangeParticipant();

            Assert.That(signInProfilePage.SelectedRoleAsEnum, Is.EqualTo(role));
            Assert.That(signInProfilePage.SelectedCompanyId, Is.EqualTo(CompanyId));
            Assert.That(signInProfilePage.SelectedProxyCompanyId, Is.EqualTo(CompanyId));

            signInProfilePage.EnterProxyEquityholders(EquityHolder.EquityHolderCode, EquityHolder.EquityHolderCode);
            signInProfilePage.ContinueToPortal();
        }
    }
}
