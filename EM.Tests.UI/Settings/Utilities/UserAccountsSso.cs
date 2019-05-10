using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Users;
using EM.BusinessLogic.Users.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.UserAccounts;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Utilities
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class UserAccountsSso : BaseDiabloTest
    {
        EquityHolder equityHolder1;
        EquityHolder equityHolder2;
        EquityHolder equityHolder3;
        string baseName;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder1 = CreateEquityHolder(StaticRandom.GetString());

            baseName = StaticRandom.GetString();
            equityHolder2 = CreateEquityHolder(baseName + "-2");
            equityHolder3 = CreateEquityHolder(baseName + "-3");

            EnableSso(equityHolder1.EquityHolderCode);
            EnableSso(equityHolder2.EquityHolderCode);
            EnableSso(equityHolder3.EquityHolderCode);
        }

        EquityHolder CreateEquityHolder(string code)
        {
            var eHolder = new EquityHolder();
            eHolder.FirstName = "bot";
            eHolder.LastName = code;
            eHolder.AsOfDate = new DateTime(2001, 1, 1);
            eHolder.EquityHolderCode = eHolder.FirstName + eHolder.LastName;
            eHolder.EquityHolderCompanyInfo.HireDate = new DateTime(2001, 1, 1);
            eHolder.CompanyId = CompanyId;
            eHolder.EmailAddress = code + "@example.com";

            eHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(eHolder);
            return eHolder;
        }

        void EnableSso(string equityHolderCode)
        {
            var filter = new Dictionary<string, List<string>>
            {
                { "equityholderCode", new List<string>() { equityHolderCode } }
            };
            var accounts = ApiClient.GetUserAccountDetails(filter);
            var users = accounts.Select(a => new SimpleUserAccount()
            {
                Id = a.Id,
                AccountDisabled = a.AccountDisabled,
                PasswordMustChange = a.PasswordMustChange,
                SSOEnabled = UserAccountsYesNo.Yes
            }).ToList();
            ApiClient.UpdateUserAccounts(users).CheckSuccess();
        }

        [Priority(2)]
        [Test]
        public void RevertSSOToStandardForSingleUser_TC18096()
        {
            UserAccountsList.Load().FilterByParticipantId(equityHolder1.EquityHolderCode);
            var values = UserAccountsList.Grid.GetColumn(UserAccountsList.Column.SsoEnabled);
            Assert.True(values.Count(v => v.Equals("Yes")) == 1);

            UserAccountsList.SelectAllRows();
            UserAccountsListActions.RevertSsoToStandardLogin();
            Assert.That(UserAccountsList.Grid.GetColumn(UserAccountsList.Column.SsoEnabled), Is.All.EqualTo("No"));
        }

        [Priority(2)]
        [Test]
        public void RevertSSOToStandardForMoreThanOneUser_TC18097()
        {
            UserAccountsList.Load().FilterByParticipantId(baseName);
            var values = UserAccountsList.Grid.GetColumn(UserAccountsList.Column.SsoEnabled);
            Assert.True(values.Count(v => v.Equals("Yes")) > 1);

            UserAccountsList.SelectAllRows();
            UserAccountsListActions.RevertSsoToStandardLogin();
            Assert.That(UserAccountsList.Grid.GetColumn(UserAccountsList.Column.SsoEnabled), Is.All.EqualTo("No"));
        }
    }
}
