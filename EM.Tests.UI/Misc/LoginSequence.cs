using EM.BusinessLogic.Users;
using EM.BusinessLogic.Users.Enums;
using EM.Entities.Companies;
using EM.Entities.Users;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Enums;
using EM.Utilities.Extensions;
using static EM.Tests.UI.Model.Diablo.Login.SecuredPage;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class LoginSequence : BaseDiabloTest
    {
        private const string UserPassword = "Password11";

        [Test]
        [Priority(2)]
        public void LoginSingleRoleSingleCompany_TC35535()
        {
            var loginId = GetNextName();
            var userId = CreateUser(Db, loginId, UserPassword, new[] { LoginRole.ESPPPlanAdmin }, new[] { EnvironmentManager.Instance.CompanyId });
            TestTemporaryEntities.QueueDisposal(() => Db.UserManagementRepository.DeleteUser(userId));

            var loginPage = new LoginPage(Driver);
            loginPage.Load();
            loginPage.EnterUsername(loginId);
            loginPage.EnterPassword(UserPassword);
            loginPage.LoginToDashboard();
        }

        [Test]
        [Priority(2)]
        public void LoginSingleRoleMultipleCompanies()
        {
            var loginId = GetNextName();
            var roleIds = new[] { LoginRole.StockOptionAdmin };
            var companyIds = new[] { EnvironmentManager.Instance.CompanyId, EnvironmentManager.Instance.Company2Id };
            var userId = CreateUser(Db, loginId, UserPassword, roleIds, companyIds);
            TestTemporaryEntities.QueueDisposal(() => Db.UserManagementRepository.DeleteUser(userId));

            var loginPage = new LoginPage(Driver);
            loginPage.Load();
            loginPage.EnterUsername(loginId);
            loginPage.EnterPassword(UserPassword);

            var signInPage = LoginPage.Login();
            Assert.That(signInPage.SelectedRoleAsEnum, Is.EqualTo(roleIds.Single()));
            signInPage.SelectCompany(EnvironmentManager.Instance.Company);
            signInPage.ContinueToDashboard();
        }

        [Test]
        [Priority(2)]
        public void LoginMultipleRolesSingleCompany()
        {
            var loginId = GetNextName();
            var roleIds = new[] { LoginRole.StockOptionAdmin, LoginRole.ESPPPlanAdmin };
            var companyIds = new[] { EnvironmentManager.Instance.CompanyId };
            var userId = CreateUser(Db, loginId, UserPassword, roleIds, companyIds);
            TestTemporaryEntities.QueueDisposal(() => Db.UserManagementRepository.DeleteUser(userId));

            var loginPage = new LoginPage(Driver);
            loginPage.Load();
            loginPage.EnterUsername(loginId);
            loginPage.EnterPassword(UserPassword);

            var signInPage = LoginPage.Login();
            signInPage.SelectRoleExpectingDashboard(LoginRole.StockOptionAdmin);
        }

        [Test]
        [Priority(2)]
        public void LoginMultipleRolesMultipleCompanies_TC32135()
        {
            var loginId = GetNextName();
            var roleIds = new[] { LoginRole.StockOptionAdmin, LoginRole.ESPPPlanAdmin };
            var companyIds = new[] { EnvironmentManager.Instance.CompanyId, EnvironmentManager.Instance.Company2Id };
            var userId = CreateUser(Db, loginId, UserPassword, roleIds, companyIds);
            TestTemporaryEntities.QueueDisposal(() => Db.UserManagementRepository.DeleteUser(userId));

            var loginPage = new LoginPage(Driver);
            loginPage.Load();
            loginPage.EnterUsername(loginId);
            loginPage.EnterPassword(UserPassword);

            var signInPage = LoginPage.Login();
            signInPage.SelectRole(LoginRole.StockOptionAdmin);
            signInPage.SelectCompany(EnvironmentManager.Instance.Company);
            signInPage.ContinueToDashboard();
        }

        [TestCase("O'")]
        [TestCase("O''")]
        [TestCase("'")]
        [TestCase("O'X")]
        [Priority(2)]
        public void LoginWithUsernameContainingApostrophe(string loginIdPrefix)
        {
            var loginId = loginIdPrefix + GetNextName();
            var userId = CreateUser(Db, loginId, UserPassword, new[] { LoginRole.StockOptionAdmin }, new[] { EnvironmentManager.Instance.CompanyId });
            TestTemporaryEntities.QueueDisposal(() => Db.UserManagementRepository.DeleteUser(userId));

            var loginPage = new LoginPage(Driver);
            loginPage.Load();
            loginPage.EnterUsername(loginId);
            loginPage.EnterPassword(UserPassword);
            loginPage.LoginToDashboard();
        }

        [Test]
        [Priority(2)]
        public void EsppPlanAdminAsRoleShouldBeDisabled_TC46531()
        {
            var roles = new[] { LoginRole.StockOptionAdmin, LoginRole.ESPPPlanAdmin, LoginRole.ESPPPlanAdminAS };
            var expectedRolesInDropdown = new[] { LoginRole.StockOptionAdmin, LoginRole.ESPPPlanAdmin };

            var loginId = GetNextName();
            var userId = CreateUser(Db, loginId, UserPassword, roles, new[] { EnvironmentManager.Instance.CompanyId });
            TestTemporaryEntities.QueueDisposal(() => Db.UserManagementRepository.DeleteUser(userId));

            var loginPage = new LoginPage(Driver).Load();
            var signInPage = loginPage.Login(loginId, UserPassword);

            Assert.That(signInPage.Roles, Is.EquivalentTo(expectedRolesInDropdown.Select(r => r.GetDescription())));
        }

        private static int CreateUser(DbSetup db, string loginId, string password, LoginRole[] roleIds, int[] companyIds)
        {
            int userId = db.CreateUser(loginId, password);

            foreach (var roleId in roleIds)
            {
                db.Database.BS__EMS_USER_ROLES.Add(new BS__EMS_USER_ROLE
                {
                    USERID = userId,
                    ROLEID = (int)roleId
                });
            }
            db.Database.SaveChanges();

            foreach (var roleId in roleIds)
            {
                foreach (var companyId in companyIds)
                {
                    db.Database.BS__EMS_COMPANY_ROLE_USERS.Add(new BS__EMS_COMPANY_ROLE_USER
                    {
                        USERID = userId,
                        ROLEID = (int)roleId,
                        COMPANYID = companyId,
                        SECURITYLEVEL = (int)LegacySecurityLevel.ReadWrite,
                    });
                }
            }
            db.Database.SaveChanges();

            return userId;
        }
    }
}
