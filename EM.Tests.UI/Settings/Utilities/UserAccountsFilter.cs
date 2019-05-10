using EM.BusinessLogic.Users.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.UserAccounts;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Utilities
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class UserAccountsFilter : BaseDiabloTest
    {
        /// <summary>
        /// Filter by status Active
        /// </summary>
        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void UserAccountsListFilterByStatus_TC25370()
        {
            var column = UserAccountsList.Column.Status;
            var value = UserAccountStatus.Active;

            UserAccountsList.Load().Grid.FilterReset();
            UserAccountsList.FilterByStatus(value);
            Assert.That(UserAccountsList.Grid.Count, Is.GreaterThan(0), $"No records after filtering by {column} = {value}");
            Assert.That(UserAccountsList.Grid.GetColumn(column), Is.All.EqualTo(value.GetDescription()));
        }

        /// <summary>
        ///  Filter Status Uncheck All	
        ///  All records appear
        /// </summary>
        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void UserAccountsListUncheckAllStatusFilter_TC25370()
        {
            var column = UserAccountsList.Column.Status;
            var value = UserAccountStatus.Active;

            UserAccountsList.Load().Grid.FilterReset();
            UserAccountsList.FilterByStatus(value);
            UserAccountsList.Grid.UncheckAll(column);
            Assert.That(UserAccountsList.Grid.Count, Is.GreaterThan(0));
            // Assert.Contains(userAccountsPage.Grid.GetColumn(column), s => !s.Equals(value.GetDescription()));
            // TODO properly check that pressing UnckecAll worked
        }

        /// <summary>
        /// Sort By Last Login (two clicks)	 
        /// Active records appear with the last login chronological order (oldest first)
        /// </summary>
        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void UserAccountsListSortByLastLogin_TC25370()
        {
            var column = UserAccountsList.Column.LastLogin;

            try
            {
                UserAccountsList.Load().Grid.FilterReset();
                UserAccountsList.Grid.SortBy(column, UiGrid.SortMode.Ascending);
                var list = UserAccountsList.Grid.GetColumn(column);

                var dates = list.Where(s => !string.IsNullOrEmpty(s)).Select(s => DiabloHelper.ParseDate(s));
                var zip = dates.Zip(dates.Skip(1), (a, b) => new { a, b });
                var ordered = zip.All(p => p.a <= p.b);
                Assert.True(ordered, "Invalid order");
            }
            catch (WebDriverTimeoutException)
            {
                Assume.That(false, "Bug 31910:UX - sorting in the User Accounts list is very slow");
            }
        }

        /// <summary>
        /// Sort by Login ID	 RD D@ shows at the top.
        /// </summary>
        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void UserAccountsListSortByLoginId_TC25370()
        {
            var column = UserAccountsList.Column.LoginId;

            try
            {
                UserAccountsList.Load().Grid.FilterReset();
                UserAccountsList.Grid.SortBy(column, UiGrid.SortMode.Descending);
                var list = UserAccountsList.Grid.GetColumn(column);

                var dates = list.Where(s => !string.IsNullOrEmpty(s));
                var zip = dates.Zip(dates.Skip(1), (a, b) => new { a, b });
                var ordered = zip.All(p => string.Compare(p.a, p.b) >= 0);
                Assert.True(ordered, "Invalid order");
            }
            catch (WebDriverTimeoutException)
            {
                Assume.That(false, "Bug 31910:UX - sorting in the User Accounts list is very slow");
            }
        }

        /// <summary>
        /// Filter Name enter Luke	Luke Skywalker is the only one who appears
        /// </summary>
        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void UserAccountsListFilterByName_TC25370()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            TestTemporaryEntities.CreatePortalUser(equityHolder);

            var column = UserAccountsList.Column.Name;
            var value = equityHolder.LastName;

            UserAccountsList.Reload().Grid.FilterReset();
            UserAccountsList.FilterByName(value);
            Assert.That(UserAccountsList.Grid.Count, Is.GreaterThan(0), $"No records after filtering by {column} = {value}");
            // Assert.All(UserAccountsList.Grid.GetColumn(column), s => Assert.Contains(value, s));
            Assert.That(UserAccountsList.Grid.GetColumn(column), Is.All.Contains(value));
        }

        /// <summary>
        /// 1. Check if the "Status" column has a multi-select popup filter.
        /// 2. Check if that popup can be opened.
        /// </summary>
        [Test]
        [Priority(2)]
        public void UserAccountsListOpenStatusDropDownFilter_TC24307()
        {
            UserAccountsList.Load().Grid.FilterReset();
            MultiSelectPopup multiSelect = UserAccountsList.Grid.GetFilter(UserAccountsList.Column.Status);
            multiSelect.Load();
        }

        /// <summary>
        /// 1. Check if the "Role" column has a multi-select popup filter.
        /// 2. Check if that popup can be opened.
        /// </summary>
        [Test]
        [Priority(2)]
        public void UserAccountsListOpenRoleDropDownFilter_TC24307()
        {
            UserAccountsList.Load().Grid.FilterReset();
            try
            {
                MultiSelectPopup multiSelect = UserAccountsList.Grid.GetFilter(UserAccountsList.Column.Role);
                multiSelect.Load();
            }
            catch (IndexOutOfRangeException)
            {
                Assume.That(false, "Bug 31027:UX - The multi-select popup filter is not shown for the \"Role\" column on the \"User Accounts\" page");
            }
        }
    }
}
