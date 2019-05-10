using EM.BusinessLogic.Users;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;

namespace EM.Tests.UI.Portal
{
    [Priority(2)]
    [Category(TestCategory.NonTdaPortal)]
    public class LoginId : BaseDiabloTest
    {
        UserAccount account;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
            account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
        }

        [Test]
        public void ModifiedLoginIdWithUpperCaseIsAbleToLogin_TC28336()
        {
            var value = account.LoginId.ToUpper();
            TestMethod(value);
        }

        [Test]
        public void ModifiedLoginIdWithLowerCaseIsAbleToLogin_TC28336()
        {
            var value = account.LoginId.ToLower();
            TestMethod(value);
        }

        [Test]
        public void ModifiedLoginIdWithMixedCaseIsAbleToLogin_TC28336()
        {
            var value = DiabloHelper.CULTURE.TextInfo.ToTitleCase(account.LoginId.ToLower());
            TestMethod(value);
        }

        void TestMethod(string newLoginId)
        {
            UpdateLoginId(account.Id, newLoginId);
            LoginPage.Load().LoginExpectingChangePassword(newLoginId, account.Password);
        }

        void UpdateLoginId(int userId, string newLoginId)
        {
            Db.Database.BS__EMS_USERS.Single(x => x.USERID.Equals(userId)).LOGINID = newLoginId;
            Db.Database.SaveChanges();
        }
    }
}