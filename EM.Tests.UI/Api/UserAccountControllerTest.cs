using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Users;
using EM.BusinessLogic.Users.Enums;
using EM.Entities.Results;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.Smoke)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class UserAccountControllerTest : BaseEmTest
    {
        private string equityHolderCode;

        public UserAccountControllerTest() : base(EnvironmentManager.Instance.CompanyId) { }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            if (EnvironmentManager.Instance.IsBaml)
                equityHolderCode = FixtureEntityBin.EquityHolder.BusinessObject.EquityHolderCode;
            else
                equityHolderCode = TestData.EquityHolderCode.Lskywalker;
        }

        [Test]
        public void Api_UserAccountController_GetUserAccountDetails()
        {
            var userAccounts = ApiClient.GetUserAccountDetails();
            Assert.That(userAccounts.Select(x => x.Id), Is.All.GreaterThan(0));
        }

        [Test]
        public void Api_UserAccountController_UpdateUserAccount()
        {
            var filter = new Dictionary<string, List<string>> { { "equityholderCode", new List<string> { equityHolderCode } } };
            var accounts = ApiClient.GetUserAccountDetails(filter);
            Assert.That(accounts, Has.Exactly(1).Items);
            var account = accounts.Single();

            var oldSSOEnabled = accounts.Single().SSOEnabled;
            var newSSOEnabled = oldSSOEnabled == UserAccountsYesNo.No ? UserAccountsYesNo.Yes : UserAccountsYesNo.No;
            var changedAccount = new SimpleUserAccount
            {
                Id = account.Id,
                AccountDisabled = account.AccountDisabled,
                PasswordMustChange = account.PasswordMustChange,
                SSOEnabled = newSSOEnabled
            };
            ApiClient.UpdateUserAccount(changedAccount).CheckSuccess();

            accounts = ApiClient.GetUserAccountDetails(filter);
            Assert.That(accounts, Has.Exactly(1).Items);
            Assert.That(accounts.Single().SSOEnabled, Is.EqualTo(newSSOEnabled));

            changedAccount.SSOEnabled = oldSSOEnabled;
            ApiClient.UpdateUserAccount(changedAccount).CheckSuccess();

            accounts = ApiClient.GetUserAccountDetails(filter);
            Assert.That(accounts, Has.Exactly(1).Items);
            Assert.That(accounts.Single().SSOEnabled, Is.EqualTo(oldSSOEnabled));
        }

        [Test]
        public void Api_UserAccountController_ChangeUserPassword()
        {
            // Create a temporary equity holder.
            string lastName = StaticRandom.GetString();
            EquityHolder equityHolder = new EquityHolder()
            {
                FirstName = "TestApiClient",
                LastName = lastName,
                EquityHolderCode = "TestApiClient_" + lastName,
                AsOfDate = new DateTime(2001, 1, 1)
            };
            equityHolder.EquityHolderCompanyInfo.HireDate = new DateTime(2001, 1, 1);
            SaveEquityHolderResult creationResult = ApiClient.CreateEquityHolder(equityHolder);
            creationResult.CheckSuccess();
            var id = creationResult.CreatedEquityHolderId;

            // Retrieve equity holder's account info.
            var filter = new Dictionary<string, List<string>> { { "equityholderCode", new List<string> { equityHolder.EquityHolderCode } } };
            var accounts = ApiClient.GetUserAccountDetails(filter);
            var account = accounts.Single();

            // Change password.
            string newPassword = "Aa0-" + StaticRandom.GetString();
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, newPassword);

            // Log in using equity holder's ID and new password.
            var webApiClient = WebApiClient.LoginToPortal(account.LoginId, newPassword);
            webApiClient.Dispose();

            // Delete the temporary equity holder.
            ApiClient.DeleteEquityHolder(id).CheckSuccess();
        }
    }
}
