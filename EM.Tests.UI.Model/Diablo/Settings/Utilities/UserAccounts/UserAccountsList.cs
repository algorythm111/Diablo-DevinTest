using EM.BusinessLogic.Users.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.UserAccounts
{
    /// <summary>
    /// Settings > Utilities > User Accounts tab
    /// </summary>
    public class UserAccountsList : BaseEmPage<UserAccountsList>
    {
        private const string PATH = "/em/Settings/Utilities/Index";
        private const string FRAGMENT = "/UserAccounts";
        private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(5);

        public static class Column
        {
            public static readonly string AccountDisabled = "ACCOUNT DISABLED";
            public static readonly string EquityHolderCode = "EQUITYHOLDER CODE";
            public static readonly string LastLogin = "LAST LOGIN";
            public static readonly string LoginId = "LOGINID";
            public static readonly string Name = "NAME";
            public static readonly string Password = "PASSWORD";
            public static readonly string PasswordMustChange = "PASSWORD MUST CHANGE";
            public static readonly string Role = "ROLE";
            public static readonly string SecurityLevel = "SECURITY LEVEL";
            public static readonly string SsoEnabled = "SSO ENABLED";
            public static readonly string Status = "STATUS";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;
        public UserAccountsListActions Actions { get; }

        public UiGrid Grid { get; }

        public UserAccountsList(IWebDriver driver)
            : this(driver, null) { }

        public UserAccountsList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, Timeout)
        {
            this.parentPage = parentPage;

            Grid = new UiGrid(driver, gridContainer);
            Grid.FilterTimeout = Timeout;
            Actions = new UserAccountsListActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = $"[{GetType().Name}] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        public UserAccountsList FilterByName(string value)
        {
            Grid.FilterReset(Column.Name, value);
            return this;
        }

        public UserAccountsList FilterByParticipantId(string value)
        {
            Grid.FilterReset(Column.EquityHolderCode, value);
            return this;
        }

        public UserAccountsList FilterByStatus(UserAccountStatus value)
        {
            Grid.FilterReset(Column.Status, value.GetDescription());
            return this;
        }

        /// <summary>
        /// Click on 'Select all' chackbox in grid
        /// </summary>
        public void SelectAllRows()
        {
            Grid.SelectAll();
        }
    }
}
