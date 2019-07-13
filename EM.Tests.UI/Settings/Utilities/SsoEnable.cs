using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Users;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.UserAccounts;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using static EM.BusinessLogic.Users.Enums.UserAccountsYesNo;

namespace EM.Tests.UI.Settings.Utilities
{
    [Priority(2)]
    public class SsoEnable : BaseDiabloTest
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
            var filter = new Dictionary<string, List<string>>();
            filter.Add("equityholderCode", new List<string>() { equityHolderCode });
            var accounts = ApiClient.GetUserAccountDetails(filter);
            var users = accounts.Select(a => new SimpleUserAccount()
            {
                Id = a.Id,
                AccountDisabled = a.AccountDisabled,
                PasswordMustChange = a.PasswordMustChange,
                SSOEnabled = Yes
            }).ToList();
            ApiClient.UpdateUserAccounts(users).CheckSuccess();
        }

        [Test]
        public void RevertSSOToStandardForSingleUser_TC18096()
        {
            UserAccountsList.Load().FilterByParticipantId(equityHolder1.EquityHolderCode);
            var values = UserAccountsList.Grid.GetColumn(UserAccountsPageColumns.SsoEnabled);
            Assert.True(values.Count(v => v.Equals("Yes")) == 1);

            UserAccountsList.SelectAllRows();
            UserAccountsListActions.RevertSsoToStandardLogin();
            Assert.That(UserAccountsList.Grid.GetColumn(UserAccountsPageColumns.SsoEnabled), Is.All.EqualTo("No"));
        }

        [Test]
        public void RevertSSOToStandardForMoreThanOneUser_TC18097()
        {
            UserAccountsList.Load().FilterByParticipantId(baseName);
            var values = UserAccountsList.Grid.GetColumn(UserAccountsPageColumns.SsoEnabled);
            Assert.True(values.Count(v => v.Equals("Yes")) > 1);

            UserAccountsList.SelectAllRows();
            UserAccountsListActions.RevertSsoToStandardLogin();
            Assert.That(UserAccountsList.Grid.GetColumn(UserAccountsPageColumns.SsoEnabled), Is.All.EqualTo("No"));
        }
    }
}
