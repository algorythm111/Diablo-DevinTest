using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.UserAccounts
{
    public class UserAccountsListActions : ActionsMenu<UserAccountsListActions>
    {
        public UserAccountsListActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool UnlockAccountsDisplayed => IsDisplayedByText(ActionOptions.UnlockAccounts);
        public bool LockAccountsDisplayed => IsDisplayedByText(ActionOptions.LockAccounts);
        public bool ResetPasswordsDisplayed => IsDisplayedByText(ActionOptions.ResetPasswords);
        public bool RevertSsoToStandardLoginDisplayed => IsDisplayedByText(ActionOptions.RevertSsoToStandardLogin);
        public bool SendNotificationDisplayed => IsDisplayedByText(ActionOptions.SendNotification);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);


        public bool UnlockAccountsEnabled => IsEnabled(ActionOptions.UnlockAccounts);
        public bool LockAccountsEnabled => IsEnabled(ActionOptions.LockAccounts);
        public bool ResetPasswordsEnabled => IsEnabled(ActionOptions.ResetPasswords);
        public bool RevertSsoToStandardLoginEnabled => IsEnabled(ActionOptions.RevertSsoToStandardLogin);
        public bool SendNotificationEnabled => IsEnabled(ActionOptions.SendNotification);
        public bool ExportSelectedEnabled => IsEnabled(ActionOptions.ExportSelected);

        /// <summary>
        /// Click on Actions option 'Unlock account'
        /// </summary>
        public UserAccountsList UnlockAccount()
        {
            ClickOnAction(ActionOptions.UnlockAccounts);
            return new UserAccountsList(driver).Load();
        }

        /// <summary>
        /// Click on Actions option 'Lock account'
        /// </summary>
        public UserAccountsList LockAccount()
        {
            ClickOnAction(ActionOptions.LockAccounts);
            return new UserAccountsList(driver).Load();
        }

        public UserAccountsList ResetPasswords()
        {
            ClickOnAction(ActionOptions.ResetPasswords);
            return new UserAccountsList(driver).Load();
        }

        public UserAccountsList RevealPasswords()
        {
            ClickOnAction(ActionOptions.RevealPasswords);
            return new UserAccountsList(driver).Load();
        }

        /// <summary>
        /// Click on Actions option 'Revert SSO to standard login'
        /// </summary>
        public UserAccountsList RevertSsoToStandardLogin()
        {
            ClickOnAction(ActionOptions.RevertSsoToStandardLogin);
            return new UserAccountsList(driver).Load();
        }

        /// <summary>
        /// Click on Actions option 'Send notifications'. 
        /// As result - Send notifications dialog displayed
        /// </summary>
        public SendNotificationModal ClickSendNotification()
        {
            ClickOnAction(ActionOptions.SendNotification);
            return new SendNotificationModal(driver).Load();
        }

        /// <summary>
        /// Click on Actions option 'Export selected'
        /// </summary>
        private void ClickExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            DiabloHelper.WaitForUniversalSpinner(driver, 2, 60);
        }

        public string ExportSelected()
        {
            return WebDriverDownloader.GetInstance(driver).InvokeDownload(() => ClickExportSelected());
        }
    }
}
