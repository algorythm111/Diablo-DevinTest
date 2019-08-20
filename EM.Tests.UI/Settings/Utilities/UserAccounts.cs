using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.UserAccounts;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.IO;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Utilities
{
    public class UserAccounts : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        public void UserAccountsLockUnlockForMultipleUsers_TC18091_TC18093()
        {
            string equityHolderNamePrefix = GetNextName();

            EquityHolder holder1 = EquityHolderFactory.CreateEquityHolder(CompanyId);
            holder1.EquityHolderCode = equityHolderNamePrefix + "_1";
            TestTemporaryEntities.CreateEquityHolder(holder1);

            EquityHolder holder2 = EquityHolderFactory.CreateEquityHolder(CompanyId);
            holder2.EquityHolderCode = equityHolderNamePrefix + "_2";
            TestTemporaryEntities.CreateEquityHolder(holder2);

            UserAccountsList.Reload();
            UserAccountsList.Grid.FilterBy(UserAccountsList.Column.EquityHolderCode, equityHolderNamePrefix);
            UserAccountsList.Grid.SelectAllWhere(UserAccountsList.Column.EquityHolderCode, equityHolderNamePrefix);
            UserAccountsList.Actions.LockAccount();
            var column1 = UserAccountsList.Grid.GetColumn(UserAccountsList.Column.AccountDisabled);
            Assert.That(column1, Has.Exactly(2).Items);
            Assert.That(column1, Is.All.EqualTo("Yes"));

            UserAccountsList.Reload();
            UserAccountsList.Grid.FilterBy(UserAccountsList.Column.EquityHolderCode, equityHolderNamePrefix);
            UserAccountsList.Grid.SelectAllWhere(UserAccountsList.Column.EquityHolderCode, equityHolderNamePrefix);
            UserAccountsList.Actions.UnlockAccount();
            var column2 = UserAccountsList.Grid.GetColumn(UserAccountsList.Column.AccountDisabled);
            Assert.That(column2, Has.Exactly(2).Items);
            Assert.That(column2, Is.All.EqualTo("No"));
        }

        [Test]
        [Priority(2)]
        public void InitialActionsMenuValidationTest_TC18101()
        {
            UserAccountsList.Reload();
            UserAccountsList.Actions.Load();
            Assert.True(UserAccountsListActions.SendNotificationEnabled);
            Assert.False(UserAccountsListActions.ExportSelectedEnabled);
            Assert.False(UserAccountsListActions.UnlockAccountsEnabled);
            Assert.False(UserAccountsListActions.LockAccountsEnabled);
            Assert.False(UserAccountsListActions.ResetPasswordsEnabled);
            Assert.False(UserAccountsListActions.RevertSsoToStandardLoginEnabled);
        }

        [Test]
        [Priority(2)]
        public void ActionsMenuUponUserSelectedValidationTest_TC18102()
        {
            UserAccountsList.Reload();
            UserAccountsList.Grid.FilterBy(UserAccountsList.Column.EquityHolderCode, TestData.EquityHolderCode.Lskywalker);
            UserAccountsList.Grid.SelectAll();
            UserAccountsListActions.Load();
            Assert.True(UserAccountsListActions.UnlockAccountsEnabled);
            Assert.True(UserAccountsListActions.LockAccountsEnabled);
            Assert.True(UserAccountsListActions.RevertSsoToStandardLoginEnabled);
            Assert.True(UserAccountsListActions.SendNotificationEnabled);
            Assert.True(UserAccountsListActions.ExportSelectedEnabled);
        }

        [Test]
        [Priority(2)]
        public void UserAccountsUnlockAccountTest_TC18090_TC18092()
        {
            UserAccountsList.Reload();
            UserAccountsList.Grid.FilterBy(UserAccountsList.Column.EquityHolderCode, TestData.EquityHolderCode.Lskywalker);
            UserAccountsList.Grid.SelectAll();
            UserAccountsList.Actions.LockAccount();
            Assert.That(UserAccountsList.Grid.GetRow(0)[UserAccountsList.Column.AccountDisabled], Is.EqualTo("Yes"));

            UserAccountsList.Reload().Grid.SelectAll();
            UserAccountsListActions.UnlockAccount();
            Assert.That(UserAccountsList.Grid.GetRow(0)[UserAccountsList.Column.AccountDisabled], Is.EqualTo("No"));
        }

        [Test]
        [Priority(2)]
        public void UserAccountsResetPasswordForSingleUser_TC18094()
        {
            EquityHolder holder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            TestTemporaryEntities.CreateEquityHolder(holder);

            UserAccountsList.Reload();
            UserAccountsList.Grid.FilterBy(UserAccountsList.Column.EquityHolderCode, holder.EquityHolderCode);
            UserAccountsList.Grid.SelectAll();
            UserAccountsListActions.RevealPasswords();
            var originalPassword = UserAccountsList.Grid.GetRow(0)[UserAccountsList.Column.Password];
            UserAccountsListActions.ResetPasswords();

            UserAccountsList.Grid.FilterBy(UserAccountsList.Column.EquityHolderCode, holder.EquityHolderCode);
            UserAccountsList.Grid.SelectAll();
            UserAccountsListActions.RevealPasswords();
            var newPassword = UserAccountsList.Grid.GetRow(0)[UserAccountsList.Column.Password];
            Assert.That(newPassword, Is.Not.EqualTo(originalPassword));
            Assert.That(UserAccountsList.Grid.GetRow(0)[UserAccountsList.Column.PasswordMustChange], Is.EqualTo("Yes"));
        }

        [Test]
        [Priority(2)]
        public void UserAccountsResetPasswordForMoreThanOneUser_TC18095()
        {
            string equityHolderNamePrefix = GetNextName();

            EquityHolder holder1 = EquityHolderFactory.CreateEquityHolder(CompanyId);
            holder1.EquityHolderCode = equityHolderNamePrefix + "_1";
            TestTemporaryEntities.CreateEquityHolder(holder1);
            EquityHolder holder2 = EquityHolderFactory.CreateEquityHolder(CompanyId);
            holder2.EquityHolderCode = equityHolderNamePrefix + "_2";
            TestTemporaryEntities.CreateEquityHolder(holder2);

            UserAccountsList.Reload();
            UserAccountsList.Grid.FilterBy(UserAccountsList.Column.EquityHolderCode, equityHolderNamePrefix);
            var numUsers = UserAccountsList.Grid.SelectAllWhere(UserAccountsList.Column.EquityHolderCode, equityHolderNamePrefix);
            Assert.That(numUsers, Is.EqualTo(2));
            UserAccountsListActions.RevealPasswords();
            var originalPassword1 = UserAccountsList.Grid.GetRow(0)[UserAccountsList.Column.Password];
            var originalPassword2 = UserAccountsList.Grid.GetRow(1)[UserAccountsList.Column.Password];
            UserAccountsListActions.ResetPasswords();

            UserAccountsList.Grid.FilterBy(UserAccountsList.Column.EquityHolderCode, equityHolderNamePrefix);
            numUsers = UserAccountsList.Grid.SelectAllWhere(UserAccountsList.Column.EquityHolderCode, equityHolderNamePrefix);
            Assert.That(numUsers, Is.EqualTo(2));
            UserAccountsListActions.RevealPasswords();
            var newPassword1 = UserAccountsList.Grid.GetRow(0)[UserAccountsList.Column.Password];
            var newPassword2 = UserAccountsList.Grid.GetRow(1)[UserAccountsList.Column.Password];
            Assert.That(newPassword1, Is.Not.EqualTo(originalPassword1));
            Assert.That(newPassword2, Is.Not.EqualTo(originalPassword2));
            Assert.That(newPassword1, Does.Not.Contain("**"));
            Assert.That(newPassword2, Does.Not.Contain("**"));
            Assert.That(UserAccountsList.Grid.GetRow(0)[UserAccountsList.Column.PasswordMustChange], Is.EqualTo("Yes"));
            Assert.That(UserAccountsList.Grid.GetRow(1)[UserAccountsList.Column.PasswordMustChange], Is.EqualTo("Yes"));
        }

        [ExcludeBrowser(Browser.Firefox)]
        [Test]
        [Priority(2)]
        public void UserAccountsExportCsv_TC18100_TC22234()
        {
            UserAccountsList.Load().Grid.SelectAll();
            var file = UserAccountsListActions.ExportSelected();
            Assert.That(Path.GetFileName(file), Is.EqualTo("download.csv"));

            var csv = DiabloHelper.CsvToDataTable(file);
            Assert.That(csv.Rows, Is.Not.Empty);
            Assert.That(csv.Columns.Count, Is.EqualTo(11));
        }

        [Test]
        [Priority(1)]
        public void UserAccountsPasswordReveal_TC32063()
        {
            var newPassword = "Password!12#";

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);

            UserAccountsList.Reload();
            UserAccountsList.Grid.FilterReset(UserAccountsList.Column.EquityHolderCode, equityHolder.EquityHolderCode);
            var selected1 = UserAccountsList.Grid.SelectAllWhereEquals(UserAccountsList.Column.EquityHolderCode, equityHolder.EquityHolderCode);
            Assert.That(selected1, Is.EqualTo(1));

            UserAccountsListActions.RevealPasswords();
            var row = UserAccountsList.Grid.GetRow(0);
            Assert.That(row[UserAccountsList.Column.EquityHolderCode], Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(row[UserAccountsList.Column.Password], Is.EqualTo(account.Password).And.Not.Match(@"^\*+$"));

            ApiClient.ChangeUserPassword(account.LoginId, account.Password, newPassword).CheckSuccess();

            UserAccountsList.Reload();
            UserAccountsList.Grid.FilterReset(UserAccountsList.Column.EquityHolderCode, equityHolder.EquityHolderCode);
            var selected2 = UserAccountsList.Grid.SelectAllWhereEquals(UserAccountsList.Column.EquityHolderCode, equityHolder.EquityHolderCode);
            Assert.That(selected2, Is.EqualTo(1));

            UserAccountsListActions.RevealPasswords();
            var row2 = UserAccountsList.Grid.GetRow(0);
            Assert.That(row2[UserAccountsList.Column.EquityHolderCode], Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(row2[UserAccountsList.Column.Password], Does.Match(@"^\*+$"));
        }

        [Priority(2)]
        [Test]
        public void ResetAndChangePassword_TC44917()
        {
            var newPassword = "Password1234";

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            UserAccountsList.Reload();
            UserAccountsList.Grid.FilterBy(UserAccountsList.Column.EquityHolderCode, equityHolder.EquityHolderCode);
            UserAccountsList.Grid.SelectAll();
            UserAccountsListActions.ResetPasswords();
            UserAccountsList.Grid.SelectAll();
            UserAccountsListActions.RevealPasswords();
            var loginId = UserAccountsList.Grid.GetRow(0)[UserAccountsList.Column.LoginId];
            var oldPassword = UserAccountsList.Grid.GetRow(0)[UserAccountsList.Column.Password];
            Assert.That(UserAccountsList.Grid.GetRow(0)[UserAccountsList.Column.PasswordMustChange], Is.EqualTo("Yes"));

            LoginPage.Load();
            var box = LoginPage.LoginExpectingChangePassword(loginId, oldPassword);
            var login = box.ChangePassword(loginId, oldPassword, newPassword);

            login.LoginToPortal(loginId, newPassword);
        }
    }
}
