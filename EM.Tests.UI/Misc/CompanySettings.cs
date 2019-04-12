using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Participants;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;

namespace EM.Tests.UI.Misc
{
    public class CompanySettings : BaseDiabloTempCompanyTest
    {
        [Test]
        [Priority(2)]
        public void CompanySessionTimeout_TC33607()
        {
            decimal timeoutInMinutes = 1;
            int timeoutInMillis = (int)timeoutInMinutes * 60 * 1000;

            Db.SetWebSiteTimeout(CompanyId, timeoutInMinutes);
            ParticipantsList.Load();
            System.Threading.Thread.Sleep(timeoutInMillis);
            var sessionTimeoutPage = NavBar.ClickDashboardExpectingTimeout();
            sessionTimeoutPage.Login();

            Db.SetWebSiteTimeout(CompanyId, 45);
            ParticipantsList.Load();
            System.Threading.Thread.Sleep(timeoutInMillis);
            NavBar.OpenDashboard();
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.BamlAndNonBaml)]
        public void LoginLinkOnSessionTimeoutPage_TC37263()
        {
            int timeoutInMinutes = 1;
            int timeoutInMillis = (int)TimeSpan.FromMinutes(timeoutInMinutes).TotalMilliseconds;
            bool isBaml = EnvironmentManager.Instance.TestingEnvironment.TestingDataSource == "baml";

            Db.SetWebSiteTimeout(CompanyId, timeoutInMinutes);
            ParticipantsList.Load();
            System.Threading.Thread.Sleep(timeoutInMillis + 30000);

            var sessionTimeoutPage = NavBar.ClickDashboardExpectingTimeout();
            Assert.That(sessionTimeoutPage.LoginDisplayed, Is.EqualTo(!isBaml));
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.BamlAndNonBaml)]
        public void LoginLinkOnSsoSessionTimeoutPage_TC37263()
        {
            bool isBaml = EnvironmentManager.Instance.TestingEnvironment.TestingDataSource == "baml";

            var provider = isBaml ? "http://bol.ml.com/certent" : "QASSOISSUERFEDID";
            var loginId = GetNextName();
            var federationId = GetNextName();

            int timeoutInMinutes = 1;
            int timeoutInMillis = (int)TimeSpan.FromMinutes(timeoutInMinutes).TotalMilliseconds;
            Db.SetWebSiteTimeout(CompanyId, timeoutInMinutes);

            var userId = Db.CreateUser(loginId, "Password11@");
            Db.Database.BS__EMS_USERS.Single(u => u.USERID == userId).SSOENABLED = "Y";
            Db.Database.SaveChanges();
            TestTemporaryEntities.QueueDisposal(() => Db.UserManagementRepository.DeleteUser(userId));

            var providerId = (int)Db.Database.EMS_SSO_PROVIDERS.Single(p => p.UNIQUENAMEIDENTIFIER == provider).COMPANYID;
            Db.AddSsoCompanyRelation(providerId, CompanyId);
            Db.AddUserFederationMap(providerId, federationId, loginId);
            Db.AddCompanyRoleUser(CompanyId, (int)LoginRole.StockOptionAdmin, userId);

            SsoHelper.LogInThroughSso(Driver, provider, federationId, true, false);
            new DashboardPage(Driver).Load();
            NavBar.Participants();

            System.Threading.Thread.Sleep(timeoutInMillis + 30000);

            var sessionTimeoutPage = NavBar.ClickDashboardExpectingTimeout();
            Assert.That(sessionTimeoutPage.LoginDisplayed, Is.False);
        }

        [TestCase(LoginRole.StockOptionAdmin, false)]
        [TestCase(LoginRole.StockOptionAdmin, true)]
        [TestCase(LoginRole.ESPPPlanAdmin, false)]
        [TestCase(LoginRole.ESPPPlanAdmin, true)]
        [TestCase(LoginRole.EmTestDrive, false)]
        [TestCase(LoginRole.EmTestDrive, true)]
        public void NavBarClassicExperienceLinkVisibleSetAtRoleLevel_TC35590(LoginRole loginRole, bool enableClassicUx)
        {
            AddCompanyRoleUser(loginRole, UserId);

            Db.Database.BS__EMS_COMPANY_ROLES
                .Single(x => x.COMPANYID == CompanyId && x.ROLEID == (int)loginRole)
                .ENABLECLASSICUX = enableClassicUx ? "Y" : "N";
            Db.Database.SaveChanges();

            SecuredPage.ChangeCredentials(Username, Password, loginRole, CompanyName, LoginType);
            LoginPage.Load();
            DashboardPage.Load();
            Assert.That(NavBar.ExpandUser().GoToLegacyDisplayed, Is.EqualTo(enableClassicUx));
        }
    }
}
