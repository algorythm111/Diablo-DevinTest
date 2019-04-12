using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Details
{
    public class SecurityTransactionDetailsActions : ActionsMenu<SecurityTransactionDetailsActions>
    {
        public SecurityTransactionDetailsActions(IWebDriver driver) 
            : base(driver)
        {
        }

        public bool SaveDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool SaveAndExitDisplayed => IsDisplayedByText(ActionOptions.SaveANDExit);
        public bool ExitWithoutSavingDisplayed => IsDisplayedByText(ActionOptions.ExitWithoutSaving);

        public void Save()
        {
            ClickOnAction(ActionOptions.Save);
            throw new NotImplementedException();
        }

        public SecurityTransactionsList SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveANDExit);
            var securityTransactionsListPage = new SecurityTransactionsList(driver).Load();
            new Alert(driver).ExpectingSucccess().Load();
            return securityTransactionsListPage;
        }

        public void ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            throw new NotImplementedException();
        }
    }
}
