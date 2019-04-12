using EM.BusinessLogic.Home;
using EM.BusinessLogic.Home.Enums;
using EM.Entities.Helpers;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Components.Configuration;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Data;
using System.Linq;

namespace EM.Tests.UI.Misc.TemporaryCompany
{
    public class TemporaryCompanyRoles : BaseDiabloTempCompanyTest
    {
        private int MultiRoleUserId;
        private string MultiRoleUserName;
        private const string MultiRoleUserPassword = "Password11";

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            MultiRoleUserName = StaticRandom.GetString();
            MultiRoleUserId = Db.CreateUser(MultiRoleUserName, MultiRoleUserPassword);

            AddCompanyRoleUser(LoginRole.StockOptionAdmin, MultiRoleUserId);
            AddCompanyRoleUser(LoginRole.ESPPPlanAdmin, MultiRoleUserId);
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            Db.UserManagementRepository.DeleteUser(MultiRoleUserId);
        }

        [TestCase(WidgetEnum.Alt)]
        [TestCase(WidgetEnum.Amt)]
        [TestCase(WidgetEnum.Mile)]
        [TestCase(WidgetEnum.Nws)]
        [Priority(2)]
        public void DashboardWidgetMessages_TC32862(WidgetEnum widgetType)
        {
            var messageTitle = GetNextName();
            var messageText = GetNextName();
            var role = LoginRole.ESPPPlanAdmin;

            var user = EnvironmentManager.Instance.TestingEnvironment.Users[TestingEnvironmentUserId.MultipleRolesRW];
            var userId = Db.Database.BS__EMS_USERS.Single(x => x.LOGINID == EnvironmentManager.Instance.MultipleRolesRW.Name.ToUpper()).USERID;
            AddCompanyRoleUser(role, userId);

            var dashboardMessage = SiteFactory.CreateDashboardMessage((int)role, widgetType, messageText, messageTitle);
            dashboardMessage.Id = Db.CreateDashboardMessage(dashboardMessage);
            TestTemporaryEntities.QueueDisposal(() => Db.DeleteDashboardMessage(dashboardMessage.Id));

            // Run UI test
            SecuredPage.ChangeCredentials(user.Name, user.Password, role, CompanyName, LoginType);
            LoginPage.Reload();
            DashboardPage.Load();

            switch (widgetType)
            {
                case WidgetEnum.Alt:
                    Assert.That(DashboardPage.WidgetAlertsMessages, Does.Contain(messageText));
                    break;
                case WidgetEnum.Nws:
                    Assert.That(DashboardPage.WidgetNewsMessages, Does.Contain(messageText));
                    break;
                case WidgetEnum.Amt:
                    Assert.That(DashboardPage.WidgetAnnouncementMessages, Does.Contain(messageText));
                    break;
                case WidgetEnum.Mile:
                    Assume.That(DashboardPage.WidgetMilestonesMessages, Does.Contain(messageText),
                        "Bug 35136:Custom messages don't appear on the milestone widget");
                    break;
            }
        }

        [TestCase(null, null, ExpectedResult = false)]
        [TestCase("BAML", "Boomi", ExpectedResult = false)]
        [TestCase("BAML", "UDBI", ExpectedResult = false)]
        [TestCase("Fidelity Investments Corporate Account", "BDBI", ExpectedResult = false)]
        [TestCase("Morgan Stanley", "BDBI", ExpectedResult = false)]
        [TestCase("Morgan Stanley", "UDBI", ExpectedResult = false)]
        [TestCase("Schwab", "UDBI", ExpectedResult = false)]
        [TestCase("TD Ameritrade", "BDBI", ExpectedResult = false)]
        [TestCase("UBS", "BDBI", ExpectedResult = true)]
        [Priority(2)]
        public bool BrokerJurisdictionDisplayed_TC24302(string brokerCompanyName, string connectorInterfaceCode)
        {
            using (var dbContextTransaction = Db.Database.Database.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                var existingCompanyConnectors = Db.Database.EMS_CONNECTOR_COMPANY.Where(x => x.COMPANYID == CompanyId);
                Db.Database.EMS_CONNECTOR_COMPANY.RemoveRange(existingCompanyConnectors);
                dbContextTransaction.Commit();
            }

            if (brokerCompanyName != null)
            {
                Db.AddBrokerConnector(CompanyId, brokerCompanyName, connectorInterfaceCode);
            }

            // Run UI test
            SecuredPage.ChangeCredentials(Username, Password, Role, CompanyName, LoginType);
            LoginPage.Reload();
            NewTaxItem.Load();
            return NewTaxItem.BrokerJurisdictionDisplayed;
        }

        [TestCase(LoginRole.DeveloperOperations)]
        [TestCase(LoginRole.EmTestDrive)]
        [TestCase(LoginRole.ESPPAccountingAnonymous)]
        [TestCase(LoginRole.ESPPPlanAdmin)]
        [TestCase(LoginRole.ESPPPlanAdminAS)]
        [TestCase(LoginRole.ESPPReportsOnly)]
        [TestCase(LoginRole.HrWithExercises)]
        [TestCase(LoginRole.Section16Admin)]
        [TestCase(LoginRole.SoaPptRo)]
        [TestCase(LoginRole.SoaTransactionsRo)]
        [TestCase(LoginRole.StockOptionAdmin)]
        [Priority(2)]
        public void LogInToDiabloAsRole_TC36753(LoginRole role)
        {
            AddCompanyRoleUser(role, MultiRoleUserId);

            // Run UI test
            SecuredPage.ChangeCredentials(MultiRoleUserName, MultiRoleUserPassword, role, CompanyName, SecuredPage.LoginType.MultiRoleSingleCompany);
            LoginPage.Reload();
            DashboardPage.Load();
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.Unstable)]
        public void TC37597()
        {
            AddCompanyRoleUser(LoginRole.ESPPIntegrator, MultiRoleUserId);
            SecuredPage.ChangeCredentials(MultiRoleUserName, MultiRoleUserPassword, LoginRole.ESPPIntegrator, " ", SecuredPage.LoginType.MultiRoleNoCompany);
            LoginPage.Reload();
            DashboardPage.Load();
        }
    }
}
